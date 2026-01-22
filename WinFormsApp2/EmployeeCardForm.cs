using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class EmployeeCardForm : Form
    {
        public EmployeeCardForm()
        {
            InitializeComponent();
        }

        private void EmployeeCardForm_Load(object sender, EventArgs e)
        {
            cbEmployee.DisplayMember = "Name";
            cbEmployee.ValueMember = "Id";
            cbEmployee.DataSource = Db.GetTable(
                "SELECT Id, LastName || ' ' || FirstName AS Name FROM Employee ORDER BY Id"
            );

            LoadAll();
        }

        private int GetEmployeeId()
        {
            return Convert.ToInt32(cbEmployee.SelectedValue);
        }

        private void cbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAll();
        }

        private void LoadAll()
        {
            if (cbEmployee.SelectedValue == null) return;

            LoadPhoto();
            LoadChildren();
            LoadAwards();
            LoadStatuses();
            LoadPositions();
            LoadExperience();
        }

        private void LoadPhoto()
        {
            int empId = GetEmployeeId();

            string sql = "SELECT Photo FROM Employee WHERE Id=@id";
            var dt = Db.GetTable(sql, new NpgsqlParameter("@id", empId));

            picPhoto.Image = null;

            if (dt.Rows.Count > 0 && dt.Rows[0]["Photo"] != DBNull.Value)
            {
                byte[] bytes = (byte[])dt.Rows[0]["Photo"];
                using var ms = new MemoryStream(bytes);
                picPhoto.Image = Image.FromStream(ms);
            }
        }

        private void LoadChildren()
        {
            int empId = GetEmployeeId();

            string sql = @"
                SELECT c.Id, c.LastName, c.FirstName, c.MiddleName, c.BirthDate
                FROM EmployeeChildLink l
                JOIN Child c ON c.Id = l.ChildId
                WHERE l.EmployeeId = @id
                ORDER BY c.LastName";

            dgvChildren.DataSource = Db.GetTable(sql, new NpgsqlParameter("@id", empId));
        }

        private void LoadAwards()
        {
            int empId = GetEmployeeId();

            string sql = @"
                SELECT Id, AwardName, Reason, AwardDate
                FROM EmployeeAward
                WHERE EmployeeId = @id
                ORDER BY AwardDate DESC";

            dgvAwards.DataSource = Db.GetTable(sql, new NpgsqlParameter("@id", empId));
        }

        private void LoadStatuses()
        {
            int empId = GetEmployeeId();

            string sql = @"
                SELECT h.Id, s.Name AS Status, h.DateFrom, h.DateTo, h.Comment
                FROM EmployeeStatusHistory h
                JOIN Status s ON s.Id = h.StatusId
                WHERE h.EmployeeId = @id
                ORDER BY h.DateFrom DESC";

            dgvStatuses.DataSource = Db.GetTable(sql, new NpgsqlParameter("@id", empId));
        }

        private void LoadPositions()
        {
            int empId = GetEmployeeId();

            string sql = @"
                SELECT ep.Id, d.Name AS Department, p.Name AS Position,
                       ep.EmploymentType, ep.StartDate, ep.EndDate
                FROM EmployeePosition ep
                JOIN Department d ON d.Id = ep.DepartmentId
                JOIN Position p ON p.Id = ep.PositionId
                WHERE ep.EmployeeId = @id
                ORDER BY ep.StartDate DESC";

            dgvPositions.DataSource = Db.GetTable(sql, new NpgsqlParameter("@id", empId));
        }

        private void LoadExperience()
        {
            int empId = GetEmployeeId();

            string sql = @"
                SELECT Id, CompanyName, PositionName, DateFrom, DateTo
                FROM EmployeeExperience
                WHERE EmployeeId = @id
                ORDER BY DateFrom DESC";

            dgvExperience.DataSource = Db.GetTable(sql, new NpgsqlParameter("@id", empId));
        }

        private void btnLoadPhoto_Click(object sender, EventArgs e)
        {
            int empId = GetEmployeeId();

            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] bytes = File.ReadAllBytes(ofd.FileName);

                Db.Execute("UPDATE Employee SET Photo=@p WHERE Id=@id",
                    new NpgsqlParameter("@p", bytes),
                    new NpgsqlParameter("@id", empId));

                LoadPhoto();
                MessageBox.Show("Фото обновлено!");
            }
        }
    }
}
