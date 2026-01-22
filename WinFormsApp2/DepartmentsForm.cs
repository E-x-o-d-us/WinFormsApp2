using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WinFormsApp2
{
    public partial class DepartmentsForm : Form
    {
        public DepartmentsForm()
        {
            InitializeComponent();
        }

        private void DepartmentsForm_Load(object sender, EventArgs e)
        {
            LoadDepartments();
        }

        private void LoadDepartments()
        {
            dgvDepartments.DataSource = Db.GetTable(
                "SELECT Id, Name, Address FROM Department ORDER BY Id"
            );
        }

        private int? GetSelectedId()
        {
            if (dgvDepartments.CurrentRow == null) return null;
            return Convert.ToInt32(dgvDepartments.CurrentRow.Cells["Id"].Value);
        }

        private void dgvDepartments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDepartments.CurrentRow == null) return;

            txtName.Text = dgvDepartments.CurrentRow.Cells["Name"].Value?.ToString();
            txtAddress.Text = dgvDepartments.CurrentRow.Cells["Address"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Название отдела обязательно!");
                return;
            }

            string sql = "INSERT INTO Department(Name, Address) VALUES(@n, @a)";
            Db.Execute(sql,
                new NpgsqlParameter("@n", txtName.Text.Trim()),
                new NpgsqlParameter("@a", (object)txtAddress.Text.Trim() ?? DBNull.Value)
            );

            LoadDepartments();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId();
            if (id == null)
            {
                MessageBox.Show("Выберите отдел!");
                return;
            }

            string sql = "UPDATE Department SET Name=@n, Address=@a WHERE Id=@id";
            Db.Execute(sql,
                new NpgsqlParameter("@n", txtName.Text.Trim()),
                new NpgsqlParameter("@a", (object)txtAddress.Text.Trim() ?? DBNull.Value),
                new NpgsqlParameter("@id", id.Value)
            );

            LoadDepartments();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId();
            if (id == null)
            {
                MessageBox.Show("Выберите отдел!");
                return;
            }

            if (MessageBox.Show("Удалить отдел?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                Db.Execute("DELETE FROM Department WHERE Id=@id", new NpgsqlParameter("@id", id.Value));
                LoadDepartments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления (возможно отдел используется в назначениях):\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDepartments();
        }
    }
}
