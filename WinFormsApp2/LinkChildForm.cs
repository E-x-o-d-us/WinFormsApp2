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
    public partial class LinkChildForm : Form
    {
        public LinkChildForm()
        {
            InitializeComponent();
        }

        private void LinkChildForm_Load(object sender, EventArgs e)
        {
            cbEmployee.DisplayMember = "Name";
            cbEmployee.ValueMember = "Id";
            cbEmployee.DataSource = Db.GetTable("SELECT Id, LastName || ' ' || FirstName AS Name FROM Employee ORDER BY Id");

            cbChild.DisplayMember = "Name";
            cbChild.ValueMember = "Id";
            cbChild.DataSource = Db.GetTable("SELECT Id, LastName || ' ' || FirstName AS Name FROM Child ORDER BY Id");
        }

        private void btnLink_Click(object sender, EventArgs e)
        {
            int empId = Convert.ToInt32(cbEmployee.SelectedValue);
            int childId = Convert.ToInt32(cbChild.SelectedValue);

            try
            {
                Db.Execute("INSERT INTO EmployeeChildLink(EmployeeId, ChildId) VALUES(@e,@c)",
                    new NpgsqlParameter("@e", empId),
                    new NpgsqlParameter("@c", childId));

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка привязки (возможно связь уже существует):\n" + ex.Message);
            }
        }
    }
}
