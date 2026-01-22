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
    public partial class EmployeePositionForm : Form
    {
        private DateTime? _filterFrom = null;
        private DateTime? _filterTo = null;
        public EmployeePositionForm()
        {
            InitializeComponent();
        }

        private void EmployeePositionForm_Load(object sender, EventArgs e)
        {
            cbEmployee.DisplayMember = "Name";
            cbEmployee.ValueMember = "Id";
            cbEmployee.DataSource = Db.GetTable(
                "SELECT Id, LastName || ' ' || FirstName AS Name FROM Employee ORDER BY Id"
            );

            LoadPositions();
        }

        private void LoadPositions()
        {
            if (cbEmployee.SelectedValue == null) return;

            int employeeId = Convert.ToInt32(cbEmployee.SelectedValue);

            string sql =
            @"SELECT ep.Id,
             d.Name AS Department,
             p.Name AS Position,
             ep.EmploymentType,
             ep.StartDate,
             ep.EndDate
      FROM EmployeePosition ep
      JOIN Department d ON d.Id = ep.DepartmentId
      JOIN Position p ON p.Id = ep.PositionId
      WHERE ep.EmployeeId = @empId";

            var prms = new List<NpgsqlParameter>
    {
        new NpgsqlParameter("@empId", employeeId)
    };

            // если фильтр включён
            if (_filterFrom.HasValue && _filterTo.HasValue)
            {
                sql += @" AND ep.StartDate <= @to
                  AND (ep.EndDate IS NULL OR ep.EndDate >= @from)";
                prms.Add(new NpgsqlParameter("@from", _filterFrom.Value.Date));
                prms.Add(new NpgsqlParameter("@to", _filterTo.Value.Date));
            }

            sql += " ORDER BY ep.StartDate DESC";

            dgvPositions.DataSource = Db.GetTable(sql, prms.ToArray());
        }

        private int? GetSelectedPositionId()
        {
            if (dgvPositions.CurrentRow == null) return null;
            return Convert.ToInt32(dgvPositions.CurrentRow.Cells["Id"].Value);
        }

        private void cbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPositions();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPositions();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbEmployee.SelectedValue == null) return;

            int empId = Convert.ToInt32(cbEmployee.SelectedValue);

            var f = new AddPositionForm(empId);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadPositions();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            int? posId = GetSelectedPositionId();
            if (posId == null)
            {
                MessageBox.Show("Выберите назначение!");
                return;
            }

            // дата закрытия = сегодня
            string sql = @"UPDATE EmployeePosition
                           SET EndDate = CURRENT_DATE
                           WHERE Id = @id";

            Db.Execute(sql, new NpgsqlParameter("@id", posId.Value));
            LoadPositions();

            MessageBox.Show("Назначение закрыто (EndDate = сегодня).");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? posId = GetSelectedPositionId();
            if (posId == null)
            {
                MessageBox.Show("Выберите назначение!");
                return;
            }

            if (MessageBox.Show("Удалить назначение?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            Db.Execute("DELETE FROM EmployeePosition WHERE Id=@id",
                new NpgsqlParameter("@id", posId.Value));

            LoadPositions();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            if (from > to)
            {
                MessageBox.Show("Дата 'с' не может быть больше даты 'по'!");
                return;
            }

            _filterFrom = from;
            _filterTo = to;

            LoadPositions();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            _filterFrom = null;
            _filterTo = null;

            // можно выставить дефолтный период, например текущий год
            dtpFrom.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpTo.Value = new DateTime(DateTime.Now.Year, 12, 31);

            LoadPositions();
        }
    }
}
