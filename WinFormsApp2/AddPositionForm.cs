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
    public partial class AddPositionForm : Form
    {
        private int _empId;

        public AddPositionForm(int empId)
        {
            InitializeComponent();
            _empId = empId;
        }

        private void AddPositionForm_Load(object sender, EventArgs e)
        {
            // Отделы
            cbDepartment.DisplayMember = "Name";
            cbDepartment.ValueMember = "Id";
            cbDepartment.DataSource = Db.GetTable("SELECT Id, Name FROM Department ORDER BY Name");

            // Должности
            cbPosition.DisplayMember = "Name";
            cbPosition.ValueMember = "Id";
            cbPosition.DataSource = Db.GetTable("SELECT Id, Name FROM Position ORDER BY Name");

            // Тип (основная / совместительство)
            cbType.Items.Clear();
            cbType.Items.Add("Main");
            cbType.Items.Add("PartTime");
            cbType.SelectedIndex = 0;

            dtpStart.Value = DateTime.Today;

            // Чтобы EndDate мог быть NULL:
            dtpEnd.Value = DateTime.Today;
            dtpEnd.Checked = false; // если пользователь не поставил галочку -> NULL
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbDepartment.SelectedValue == null || cbPosition.SelectedValue == null)
            {
                MessageBox.Show("Выберите отдел и должность!");
                return;
            }

            int depId = Convert.ToInt32(cbDepartment.SelectedValue);
            int posId = Convert.ToInt32(cbPosition.SelectedValue);
            string type = cbType.SelectedItem.ToString();

            DateTime start = dtpStart.Value.Date;

            object endValue = DBNull.Value;
            if (dtpEnd.Checked)
            {
                DateTime end = dtpEnd.Value.Date;
                if (end < start)
                {
                    MessageBox.Show("Дата окончания не может быть меньше даты начала!");
                    return;
                }
                endValue = end;
            }

            string sql = @"
                INSERT INTO EmployeePosition(EmployeeId, DepartmentId, PositionId, EmploymentType, StartDate, EndDate)
                VALUES(@e, @d, @p, @t, @s, @en)";

            try
            {
                Db.Execute(sql,
                    new NpgsqlParameter("@e", _empId),
                    new NpgsqlParameter("@d", depId),
                    new NpgsqlParameter("@p", posId),
                    new NpgsqlParameter("@t", type),
                    new NpgsqlParameter("@s", start),
                    new NpgsqlParameter("@en", endValue)
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления назначения:\n" + ex.Message);
            }
        }
    }
}
