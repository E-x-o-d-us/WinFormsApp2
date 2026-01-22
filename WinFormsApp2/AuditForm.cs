using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class AuditForm : Form
    {
        public AuditForm()
        {
            InitializeComponent();
        }

        private void AuditForm_Load(object sender, EventArgs e)
        {
            LoadAudit();
        }

        private void LoadAudit()
        {
            string sql = @"
                SELECT Id, TableName, Operation, RecordId, ChangedAt, ChangedBy
                FROM AuditLog
                ORDER BY ChangedAt DESC";

            dgvAudit.DataSource = Db.GetTable(sql);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAudit();
        }
    }
}
