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
    public partial class EmployeeForm : Form
    {

        private int? _id = null;
        public EmployeeForm()
        {
            InitializeComponent();
            this.Text = "Добавить сотрудника";
        }

        // Редактирование
        public EmployeeForm(int id) : this()
        {
            _id = id;
            this.Text = "Изменить сотрудника";
            LoadEmployee();
        }

        private void LoadEmployee()
        {
            string sql = "SELECT * FROM Employee WHERE Id=@id";
            DataTable dt = Db.GetTable(sql, new NpgsqlParameter("@id", _id.Value));
            if (dt.Rows.Count == 0) return;

            var r = dt.Rows[0];

            txtLastName.Text = r["LastName"].ToString();
            txtFirstName.Text = r["FirstName"].ToString();
            txtMiddleName.Text = r["MiddleName"].ToString();
            txtPhone.Text = r["Phone"].ToString();
            txtAddress.Text = r["Address"].ToString();

            if (r["BirthDate"] != DBNull.Value)
            {
                if (r["BirthDate"] is DateOnly d)
                    dtpBirthDate.Value = d.ToDateTime(TimeOnly.MinValue);
                else
                    dtpBirthDate.Value = Convert.ToDateTime(r["BirthDate"]);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Фамилия и Имя обязательны!");
                return;
            }

            if (_id == null)
            {
                // INSERT
                string sql = @"
                    INSERT INTO Employee(LastName, FirstName, MiddleName, Phone, BirthDate, Address)
                    VALUES(@ln, @fn, @mn, @ph, @bd, @ad)";

                Db.Execute(sql,
                    new NpgsqlParameter("@ln", txtLastName.Text.Trim()),
                    new NpgsqlParameter("@fn", txtFirstName.Text.Trim()),
                    new NpgsqlParameter("@mn", (object)txtMiddleName.Text.Trim() ?? DBNull.Value),
                    new NpgsqlParameter("@ph", (object)txtPhone.Text.Trim() ?? DBNull.Value),
                    new NpgsqlParameter("@bd", dtpBirthDate.Value.Date),
                    new NpgsqlParameter("@ad", (object)txtAddress.Text.Trim() ?? DBNull.Value)
                );
            }
            else
            {
                // UPDATE
                string sql = @"
                    UPDATE Employee
                    SET LastName=@ln, FirstName=@fn, MiddleName=@mn,
                        Phone=@ph, BirthDate=@bd, Address=@ad
                    WHERE Id=@id";

                Db.Execute(sql,
                    new NpgsqlParameter("@ln", txtLastName.Text.Trim()),
                    new NpgsqlParameter("@fn", txtFirstName.Text.Trim()),
                    new NpgsqlParameter("@mn", (object)txtMiddleName.Text.Trim() ?? DBNull.Value),
                    new NpgsqlParameter("@ph", (object)txtPhone.Text.Trim() ?? DBNull.Value),
                    new NpgsqlParameter("@bd", dtpBirthDate.Value.Date),
                    new NpgsqlParameter("@ad", (object)txtAddress.Text.Trim() ?? DBNull.Value),
                    new NpgsqlParameter("@id", _id.Value)
                );
            }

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
