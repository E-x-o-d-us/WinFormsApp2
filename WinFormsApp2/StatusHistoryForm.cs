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
    public partial class StatusHistoryForm : Form
    {
        public StatusHistoryForm()
        {
            InitializeComponent();
        }

        private void StatusHistoryForm_Load(object sender, EventArgs e)
        {
            cbEmployee.DisplayMember = "Name";
            cbEmployee.ValueMember = "Id";
            cbEmployee.DataSource = Db.GetTable("SELECT Id, LastName || ' ' || FirstName AS Name FROM Employee ORDER BY Id");

            LoadHistory();
        }

        private void LoadHistory()
        {
            if (cbEmployee.SelectedValue == null) return;
            int empId = Convert.ToInt32(cbEmployee.SelectedValue);

            string sql = @"
                SELECT h.Id, s.Name AS Status, h.DateFrom, h.DateTo, h.Comment
                FROM EmployeeStatusHistory h
                JOIN Status s ON s.Id = h.StatusId
                WHERE h.EmployeeId=@id
                ORDER BY h.DateFrom DESC";

            dgvHistory.DataSource = Db.GetTable(sql, new NpgsqlParameter("@id", empId));
        }

        private void cbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnAddStatus_Click(object sender, EventArgs e)
        {
            int empId = Convert.ToInt32(cbEmployee.SelectedValue);
            var f = new AddStatusForm(empId);
            if (f.ShowDialog() == DialogResult.OK)
                LoadHistory();
        }

        private void btnDeleteStatus_Click(object sender, EventArgs e)
        {
            if (dgvHistory.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }

            int id = Convert.ToInt32(dgvHistory.CurrentRow.Cells["Id"].Value);

            Db.Execute("DELETE FROM EmployeeStatusHistory WHERE Id=@id",
                new NpgsqlParameter("@id", id));

            LoadHistory();
        }
    }
}
