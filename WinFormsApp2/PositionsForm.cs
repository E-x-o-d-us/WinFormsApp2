using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WinFormsApp2
{
    public partial class PositionsForm : Form
    {
        public PositionsForm()
        {
            InitializeComponent();
        }

        private void PositionsForm_Load(object sender, EventArgs e)
        {
            LoadPositions();
        }

        private void LoadPositions()
        {
            dgvPositions.DataSource = Db.GetTable(
                "SELECT Id, Name, Salary, Description FROM Position ORDER BY Id"
            );
        }

        private int? GetSelectedId()
        {
            if (dgvPositions.CurrentRow == null) return null;
            return Convert.ToInt32(dgvPositions.CurrentRow.Cells["Id"].Value);
        }

        private void dgvPositions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPositions.CurrentRow == null) return;

            txtName.Text = dgvPositions.CurrentRow.Cells["Name"].Value?.ToString();
            txtSalary.Text = dgvPositions.CurrentRow.Cells["Salary"].Value?.ToString();
            txtDescription.Text = dgvPositions.CurrentRow.Cells["Description"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Название должности обязательно!");
                return;
            }

            decimal? salary = null;
            if (!string.IsNullOrWhiteSpace(txtSalary.Text))
            {
                if (!decimal.TryParse(txtSalary.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
                {
                    MessageBox.Show("Зарплата должна быть числом!");
                    return;
                }
                salary = val;
            }

            string sql = "INSERT INTO Position(Name, Salary, Description) VALUES(@n, @s, @d)";
            Db.Execute(sql,
                new NpgsqlParameter("@n", txtName.Text.Trim()),
                new NpgsqlParameter("@s", (object)salary ?? DBNull.Value),
                new NpgsqlParameter("@d", (object)txtDescription.Text.Trim() ?? DBNull.Value)
            );

            LoadPositions();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId();
            if (id == null)
            {
                MessageBox.Show("Выберите должность!");
                return;
            }

            decimal? salary = null;
            if (!string.IsNullOrWhiteSpace(txtSalary.Text))
            {
                if (!decimal.TryParse(txtSalary.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
                {
                    MessageBox.Show("Зарплата должна быть числом!");
                    return;
                }
                salary = val;
            }

            string sql = "UPDATE Position SET Name=@n, Salary=@s, Description=@d WHERE Id=@id";
            Db.Execute(sql,
                new NpgsqlParameter("@n", txtName.Text.Trim()),
                new NpgsqlParameter("@s", (object)salary ?? DBNull.Value),
                new NpgsqlParameter("@d", (object)txtDescription.Text.Trim() ?? DBNull.Value),
                new NpgsqlParameter("@id", id.Value)
            );

            LoadPositions();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId();
            if (id == null)
            {
                MessageBox.Show("Выберите должность!");
                return;
            }

            if (MessageBox.Show("Удалить должность?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                Db.Execute("DELETE FROM Position WHERE Id=@id", new NpgsqlParameter("@id", id.Value));
                LoadPositions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления (возможно должность используется в назначениях):\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPositions();
        }
    }
}
