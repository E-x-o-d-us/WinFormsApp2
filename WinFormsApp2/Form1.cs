using Npgsql;
using System.Data;
using System;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            string sql = @"
                SELECT Id, LastName, FirstName, MiddleName, Phone, BirthDate, Address
                FROM Employee
                ORDER BY Id";

            dgvEmployees.DataSource = Db.GetTable(sql);

            dgvEmployees.Columns["Id"].HeaderText = "ID";
            dgvEmployees.Columns["LastName"].HeaderText = "Фамилия";
            dgvEmployees.Columns["FirstName"].HeaderText = "Имя";
            dgvEmployees.Columns["MiddleName"].HeaderText = "Отчество";
            dgvEmployees.Columns["Phone"].HeaderText = "Телефон";
            dgvEmployees.Columns["BirthDate"].HeaderText = "Дата рождения";
            dgvEmployees.Columns["Address"].HeaderText = "Адрес";
        }

        private int? GetSelectedEmployeeId()
        {
            if (dgvEmployees.CurrentRow == null) return null;
            return Convert.ToInt32(dgvEmployees.CurrentRow.Cells["Id"].Value);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var f = new EmployeeForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedEmployeeId();
            if (id == null)
            {
                MessageBox.Show("Выберите сотрудника!");
                return;
            }

            var f = new EmployeeForm(id.Value);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedEmployeeId();
            if (id == null)
            {
                MessageBox.Show("Выберите сотрудника!");
                return;
            }

            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            string sql = "DELETE FROM Employee WHERE Id=@id";
            Db.Execute(sql, new NpgsqlParameter("@id", id.Value));

            LoadEmployees();
        }

        private void btnPhoto_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedEmployeeId();
            if (id == null)
            {
                MessageBox.Show("Выберите сотрудника!");
                return;
            }

            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] bytes = File.ReadAllBytes(ofd.FileName);

                string sql = "UPDATE Employee SET Photo=@p WHERE Id=@id";
                Db.Execute(sql,
                    new NpgsqlParameter("@p", bytes),
                    new NpgsqlParameter("@id", id.Value));

                MessageBox.Show("Фото сохранено!");
            }
        }

        private void btnAudit_Click(object sender, EventArgs e)
        {
            var f = new AuditForm();
            f.ShowDialog();
        }
        private void btnChildren_Click(object sender, EventArgs e)
        {
            var f = new ChildrenForm();
            f.ShowDialog();
        }

        private void btnStatuses_Click(object sender, EventArgs e)
        {
            var f = new StatusHistoryForm();
            f.ShowDialog();
        }

        private void btnPositions_Click(object sender, EventArgs e)
        {
            var f = new EmployeePositionForm();
            f.ShowDialog();
        }
        private void btnDepartments_Click(object sender, EventArgs e)
        {
            new DepartmentsForm().ShowDialog();
        }

        private void btnEmployeePositions_Click(object sender, EventArgs e)
        {
            new PositionsForm().ShowDialog();
        }

        private void btnEmployeeCard_Click(object sender, EventArgs e)
        {
            new EmployeeCardForm().ShowDialog();
        }
    }
}
