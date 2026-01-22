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
    public partial class ChildrenForm : Form
    {
        public ChildrenForm()
        {
            InitializeComponent();
        }

        private void ChildrenForm_Load(object sender, EventArgs e)
        {
            LoadChildren();
            LoadLinks();
        }

        private void LoadChildren()
        {
            string sql = @"SELECT Id, LastName, FirstName, MiddleName, BirthDate
                           FROM Child ORDER BY Id";
            dgvChildren.DataSource = Db.GetTable(sql);
        }

        private void LoadLinks()
        {
            string sql = @"
                SELECT l.EmployeeId, e.LastName || ' ' || e.FirstName AS Employee,
                       l.ChildId, c.LastName || ' ' || c.FirstName AS Child
                FROM EmployeeChildLink l
                JOIN Employee e ON e.Id = l.EmployeeId
                JOIN Child c ON c.Id = l.ChildId
                ORDER BY l.EmployeeId, l.ChildId";

            dgvLinks.DataSource = Db.GetTable(sql);
        }

        private int? GetSelectedChildId()
        {
            if (dgvChildren.CurrentRow == null) return null;
            return Convert.ToInt32(dgvChildren.CurrentRow.Cells["Id"].Value);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadLinks();
        }

        private void btnAddChild_Click(object sender, EventArgs e)
        {
            var f = new ChildEditForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadChildren();
            }
        }

        private void btnDeleteChild_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedChildId();
            if (id == null)
            {
                MessageBox.Show("Выберите ребёнка!");
                return;
            }

            if (MessageBox.Show("Удалить ребёнка?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            Db.Execute("DELETE FROM Child WHERE Id=@id", new NpgsqlParameter("@id", id.Value));
            LoadChildren();
            LoadLinks();
        }

        private void btnLink_Click(object sender, EventArgs e)
        {
            var f = new LinkChildForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadLinks();
            }
        }

        private void btnUnlink_Click(object sender, EventArgs e)
        {
            if (dgvLinks.CurrentRow == null)
            {
                MessageBox.Show("Выберите связь в таблице связей!");
                return;
            }

            int empId = Convert.ToInt32(dgvLinks.CurrentRow.Cells["EmployeeId"].Value);
            int childId = Convert.ToInt32(dgvLinks.CurrentRow.Cells["ChildId"].Value);

            Db.Execute("DELETE FROM EmployeeChildLink WHERE EmployeeId=@e AND ChildId=@c",
                new NpgsqlParameter("@e", empId),
                new NpgsqlParameter("@c", childId));

            LoadLinks();
        }
    }
}
