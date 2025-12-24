using LoanBookApp.Helpers;
using LoanBookApp.Models;
using MicroFinanceApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoanBookApp
{
    public partial class DailyUpdate : Form
    {
        private readonly DatabaseHelper _db;
        private DataTable loanDetails;
        private DateOnly _dueDate = DateOnly.FromDateTime(DateTime.Now);
        public DailyUpdate()
        {
            InitializeComponent();
            _db = new DatabaseHelper();
        }

        private void DailyUpdate_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Daily Update loan installments";

            pnlDailyUpdate.Dock = DockStyle.Fill;

            loanDetails = _db.GetDailyLoanDetails(_dueDate);
            dgvDailyUpdate.DataSource = loanDetails;

            AutoSetDatePickerColumns(dgvDailyUpdate);
            dgvDailyUpdate.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvDailyUpdate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col in dgvDailyUpdate.Columns)
            {
                col.ReadOnly = true;
            }

            dgvDailyUpdate.Columns["CollectedAmount"].ReadOnly = false;
            dgvDailyUpdate.Columns["CollectedBy"].ReadOnly = false;
            dgvDailyUpdate.Columns["CollectedDate"].ReadOnly = false;
            dgvDailyUpdate.Columns["IsPaid"].ReadOnly = false;
            dgvDailyUpdate.Columns["NotPaid"].ReadOnly = false;

            dgvDailyUpdate.Columns["CollectionId"].Visible = false;

            SetupLayout();

            dgvDailyUpdate.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim(); // get search text

            if (string.IsNullOrEmpty(keyword))
            {
                dgvDailyUpdate.DataSource = loanDetails; // show all
                return;
            }

            DataView dv = loanDetails.DefaultView;

            dv.RowFilter =
                $"CustomerName LIKE '%{keyword}%' OR CONVERT(LoanId, 'System.String') LIKE '%{keyword}%'";

            dgvDailyUpdate.DataSource = dv;
        }

        private void dateDue_ValueChanged(object sender, EventArgs e)
        {
            DateTime selectedDate = dateDue.Value;
            loanDetails = _db.GetDailyLoanDetails(DateOnly.FromDateTime(selectedDate));
            dgvDailyUpdate.DataSource = loanDetails;
            _dueDate = DateOnly.FromDateTime(selectedDate);
        }

        private void dgvDailyUpdate_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvDailyUpdate.Columns[e.ColumnIndex].Name == "CollectedAmount" ||
               dgvDailyUpdate.Columns[e.ColumnIndex].Name == "CollectedBy" ||
               dgvDailyUpdate.Columns[e.ColumnIndex].Name == "CollectedDate")
            {
                var cell = dgvDailyUpdate.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (cell.Value?.ToString() == "✏️")
                    cell.Value = ""; // clear placeholder so user can type numeric value
            }
        }

        private void dgvDailyUpdate_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (dgvDailyUpdate.Columns[e.ColumnIndex].Name == "CollectedAmount" ||
                dgvDailyUpdate.Columns[e.ColumnIndex].Name == "CollectedBy" ||
                dgvDailyUpdate.Columns[e.ColumnIndex].Name == "CollectedDate")
            {
                if (e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    e.Value = "✏️"; // show placeholder when empty
                    e.FormattingApplied = true;
                }
            }
        }

        private void AutoSetDatePickerColumns(DataGridView grid)
        {
            var columns = new DataGridViewColumn[grid.Columns.Count];
            grid.Columns.CopyTo(columns, 0);

            foreach (var col in columns)
            {
                if (col.ValueType == typeof(DateTime) || col.ValueType == typeof(DateTime?))
                {
                    ReplaceWithDatePickerColumn(grid, col);
                }
            }
        }
        private void ReplaceWithDatePickerColumn(DataGridView grid, DataGridViewColumn oldCol)
        {
            int index = oldCol.Index;
            string name = oldCol.Name;
            string header = oldCol.HeaderText;
            string prop = oldCol.DataPropertyName;

            // Remove old column
            grid.Columns.Remove(oldCol);

            // Add calendar column
            var calCol = new DataGridViewCalendarColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = prop
            };

            grid.Columns.Insert(index, calCol);
        }

        private void SetupLayout()
        {
            var style = new FormStyle();
            var bodyLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };

            bodyLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 10f));
            bodyLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 90f));

            pnlTop.Dock = DockStyle.Fill;
            pnlBottom.Dock = DockStyle.Fill;

            bodyLayout.Controls.Add(pnlTop, 0, 0);
            bodyLayout.Controls.Add(pnlBottom, 0, 1);

            pnlDailyUpdate.Controls.Add(bodyLayout);
            dgvDailyUpdate.Dock = DockStyle.Fill;


            var topPanelLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };

            topPanelLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 75f));
            topPanelLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25f));

            pnlSearch.Dock = DockStyle.Fill;
            pnlDate.Dock = DockStyle.Fill;

            topPanelLayout.Controls.Add(pnlSearch, 0, 0);
            topPanelLayout.Controls.Add(pnlDate, 1, 0);

            pnlTop.Controls.Add(topPanelLayout);

            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Height = 85;
            pnlSearch.Padding = new Padding(20);
            txtSearch.Dock = DockStyle.Fill;   // DOCK ONLY
            txtSearch.Margin = new Padding(0, 0, 10, 0);
            AddSearchBoxStyles();

            pnlDate.Dock = DockStyle.Top;
            pnlDate.Height = 85;
            pnlDate.Padding = new Padding(20);
            dateDue.Dock = DockStyle.Fill;   // DOCK ONLY
            dateDue.Margin = new Padding(0, 0, 10, 0);
            style.StyleDateTimePicker(dateDue);

            style.StyleDataGridView(dgvDailyUpdate);
        }

        private void AddSearchBoxStyles()
        {
            txtSearch.BorderStyle = BorderStyle.Fixed3D;
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Font = new Font("Segoe UI", 13);
            txtSearch.Padding = new Padding(25, 0, 0, 0);

            txtSearch.PlaceholderText = "Search by Customer Name or Loan Id";
        }

        private void dgvDailyUpdate_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int collectionId = Convert.ToInt32(dgvDailyUpdate.Rows[e.RowIndex].Cells["CollectionId"].Value);
            if (dgvDailyUpdate.Columns[e.ColumnIndex].Name == "IsPaid")
            {

                var collectedAmountValue = dgvDailyUpdate.Rows[e.RowIndex].Cells["CollectedAmount"].Value;

                decimal collectedAmount = collectedAmountValue == null || collectedAmountValue == DBNull.Value || string.IsNullOrWhiteSpace(collectedAmountValue.ToString()) ? 0m : Convert.ToDecimal(collectedAmountValue);
                string collectedBy = Convert.ToString(dgvDailyUpdate.Rows[e.RowIndex].Cells["CollectedBy"].Value) ?? string.Empty;

                var dateValue = dgvDailyUpdate.Rows[e.RowIndex].Cells["CollectedDate"].Value;
                DateOnly collectedDate = dateValue == null || dateValue == DBNull.Value ? default : DateOnly.FromDateTime(Convert.ToDateTime(dateValue));

                if (collectedAmount <= 0)
                {
                    dgvDailyUpdate.Rows[e.RowIndex].Cells["IsPaid"].Value = false;
                    MessageBox.Show("Enter Collected Amount first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    bool isChecked = (bool)dgvDailyUpdate.Rows[e.RowIndex].Cells["IsPaid"].EditedFormattedValue;
                    if (isChecked)
                    {
                        _db.MarkInstallmentAsPaid(collectionId, collectedAmount, collectedBy, collectedDate);
                    }
                    else
                    {
                        _db.MarkInstallmentAsUnpaid(collectionId);
                    }
                    MessageBox.Show("Successfully updated the installment.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (dgvDailyUpdate.Columns[e.ColumnIndex].Name == "NotPaid")
            {
                bool isChecked = (bool)dgvDailyUpdate.Rows[e.RowIndex].Cells["NotPaid"].EditedFormattedValue;
                if (isChecked)
                {
                    _db.MarkInstallmentAsNotPaid(collectionId, true);
                }
                else
                {
                    _db.MarkInstallmentAsNotPaid(collectionId, false);
                }
                MessageBox.Show("Successfully updated the installment.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Refresh grid
            dgvDailyUpdate.DataSource = _db.GetDailyLoanDetails(_dueDate);

            dgvDailyUpdate.ClearSelection();
        }
    }
}
