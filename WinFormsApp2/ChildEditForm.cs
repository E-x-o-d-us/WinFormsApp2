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
    public partial class ChildEditForm : Form
    {
        public ChildEditForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Фамилия и имя обязательны!");
                return;
            }

            string sql = @"INSERT INTO Child(LastName, FirstName, MiddleName, BirthDate)
                           VALUES(@ln, @fn, @mn, @bd)";

            Db.Execute(sql,
                new NpgsqlParameter("@ln", txtLastName.Text.Trim()),
                new NpgsqlParameter("@fn", txtFirstName.Text.Trim()),
                new NpgsqlParameter("@mn", (object)txtMiddleName.Text.Trim() ?? DBNull.Value),
                new NpgsqlParameter("@bd", dtpBirthDate.Value.Date)
            );

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
