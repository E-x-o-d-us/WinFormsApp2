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
    public partial class AddStatusForm : Form
    {
        private int _empId;

        public AddStatusForm(int empId)
        {
            InitializeComponent();
            _empId = empId;
        }

        private void AddStatusForm_Load(object sender, EventArgs e)
        {
            cbStatus.DisplayMember = "Name";
            cbStatus.ValueMember = "Id";
            cbStatus.DataSource = Db.GetTable("SELECT Id, Name FROM Status ORDER BY Id");

            dtpFrom.Value = DateTime.Today;
            dtpTo.Checked = false; // DateTo может быть NULL
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int statusId = Convert.ToInt32(cbStatus.SelectedValue);
            DateTime from = dtpFrom.Value.Date;

            object toValue = DBNull.Value;
            if (dtpTo.Checked)
                toValue = dtpTo.Value.Date;

            string sql = @"
                INSERT INTO EmployeeStatusHistory(EmployeeId, StatusId, DateFrom, DateTo, Comment)
                VALUES(@e,@s,@f,@t,@c)";

            try
            {
                Db.Execute(sql,
                    new NpgsqlParameter("@e", _empId),
                    new NpgsqlParameter("@s", statusId),
                    new NpgsqlParameter("@f", from),
                    new NpgsqlParameter("@t", toValue),
                    new NpgsqlParameter("@c", (object)txtComment.Text.Trim() ?? DBNull.Value)
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления статуса:\n" + ex.Message);
            }
        }
    }
}
