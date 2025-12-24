using LoanBookApp.Helpers;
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
    public partial class ViewLoansForm : Form
    {
        private readonly int customerId;
        private readonly string customerName;
        private readonly DatabaseHelper _db;
        int currentLoanId = -1;
        public ViewLoansForm(int customerId, string customerName)
        {
            InitializeComponent();
            this.customerId = customerId;
            this.customerName = customerName;
            lblCustomerName.Text = this.customerName;
            _db = new DatabaseHelper();
        }

        private void btnAddNewLoan_Click(object sender, EventArgs e)
        {
            AddLoanForm loanForm = new AddLoanForm(this.customerId, this.customerName);
            loanForm.FormClosed += Child_FormClosed;
            loanForm.ShowDialog();
        }
        private void Child_FormClosed(object sender, FormClosedEventArgs e)
        {
            dgvLoans.DataSource = _db.GetLoansByCustomer(customerId);
        }

        private void ViewLoansForm_Load(object sender, EventArgs e)
        {

            var style = new FormStyle();

            this.Text = "Loans";
            this.WindowState = FormWindowState.Maximized;

            pnlViewLoanMain.Dock = DockStyle.Fill;

            var header = SetupHeaderLayout();
            var bodyLayout = SetupBodyLayout();

            pnlViewLoanMain.Controls.Add(bodyLayout);
            pnlViewLoanMain.Controls.Add(header);

        }

        private void dgvLoans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int loanId = Convert.ToInt32(dgvLoans.Rows[e.RowIndex].Cells["LoanId"].Value);
                if (dgvLoans.Columns[e.ColumnIndex].Name == "Delete")
                {
                    var result = MessageBox.Show("Are you sure you want to delete this loan?", "Confirm Delete Loan", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        dgvLoans.Rows.RemoveAt(e.RowIndex);
                        _db.DeleteLoan(loanId);        
                    }
                }
                else
                {
                    currentLoanId = loanId;
                    dgvInstallments.DataSource = _db.GetInstallmentsByLoan(loanId);
                    AutoSetDatePickerColumns(dgvInstallments);
                    dgvInstallments.EditMode = DataGridViewEditMode.EditOnEnter;

                    foreach (DataGridViewColumn col in dgvInstallments.Columns)
                    {
                        col.ReadOnly = true;
                    }

                    dgvInstallments.Columns["CollectedAmount"].ReadOnly = false;
                    dgvInstallments.Columns["CollectedBy"].ReadOnly = false;
                    dgvInstallments.Columns["CollectedDate"].ReadOnly = false;
                    dgvInstallments.Columns["IsPaid"].ReadOnly = false;
                    dgvInstallments.Columns["NotPaid"].ReadOnly = false;

                    dgvInstallments.Columns["CollectionId"].Visible = false;

                    dgvInstallments.ClearSelection();
                }

            }
        }

        private void dgvInstallments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int collectionId = Convert.ToInt32(dgvInstallments.Rows[e.RowIndex].Cells["CollectionId"].Value);
            if (dgvInstallments.Columns[e.ColumnIndex].Name == "IsPaid")
            {
                
                var collectedAmountValue = dgvInstallments.Rows[e.RowIndex].Cells["CollectedAmount"].Value;

                decimal collectedAmount = collectedAmountValue == null || collectedAmountValue == DBNull.Value || string.IsNullOrWhiteSpace(collectedAmountValue.ToString()) ? 0m : Convert.ToDecimal(collectedAmountValue);
                string collectedBy = Convert.ToString(dgvInstallments.Rows[e.RowIndex].Cells["CollectedBy"].Value) ?? string.Empty;

                var dateValue = dgvInstallments.Rows[e.RowIndex].Cells["CollectedDate"].Value;
                DateOnly collectedDate = dateValue == null || dateValue == DBNull.Value ? default : DateOnly.FromDateTime(Convert.ToDateTime(dateValue));

                if (collectedAmount <= 0)
                {
                    dgvInstallments.Rows[e.RowIndex].Cells["IsPaid"].Value = false;
                    MessageBox.Show("Enter Collected Amount first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    bool isChecked = (bool)dgvInstallments.Rows[e.RowIndex].Cells["IsPaid"].EditedFormattedValue;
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
            else if (dgvInstallments.Columns[e.ColumnIndex].Name == "NotPaid")
            {
                bool isChecked = (bool)dgvInstallments.Rows[e.RowIndex].Cells["NotPaid"].EditedFormattedValue;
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
            int loanId = currentLoanId; // you already have this from earlier
            dgvInstallments.DataSource = _db.GetInstallmentsByLoan(loanId);
            dgvLoans.DataSource = _db.GetLoansByCustomer(customerId);

            dgvInstallments.ClearSelection();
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

        private TableLayoutPanel SetupHeaderLayout()
        {
            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 100,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50f));
            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50f));

            pnlCustomerName.Dock = DockStyle.Fill;
            pnlLoanButton.Dock = DockStyle.Fill;

            header.Controls.Add(pnlCustomerName, 0, 0);
            header.Controls.Add(pnlLoanButton, 1, 0);

            pnlViewLoanMain.Controls.Add(header);

            CustomerNameStyle();
            AddLoanButtonStyle();

            return header;
        }

        private TableLayoutPanel SetupBodyLayout()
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
                new RowStyle(SizeType.Percent, 33f)); // Loans
            bodyLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 67f)); // Installments

            pnlLoan.Dock = DockStyle.Fill;
            pnlInstallment.Dock = DockStyle.Fill;

            bodyLayout.Controls.Add(pnlLoan, 0, 0);
            bodyLayout.Controls.Add(pnlInstallment, 0, 1);

            pnlViewLoanMain.Controls.Add(bodyLayout);

            // DATA GRIDS
            dgvLoans.Dock = DockStyle.Fill;
            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoans.ReadOnly = true;
            dgvLoans.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvLoans.MultiSelect = false;

            dgvInstallments.Dock = DockStyle.Fill;
            dgvInstallments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            style.StyleDataGridView(dgvLoans);
            style.StyleDataGridView(dgvInstallments);

            dgvLoans.DataSource = _db.GetLoansByCustomer(customerId);

            // DELETE BUTTON COLUMN
            if (!dgvLoans.Columns.Contains("Delete"))
            {
                var deleteColumn = new DataGridViewButtonColumn
                {
                    Name = "Delete",
                    HeaderText = "",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true,
                    Width = 60,
                    FlatStyle = FlatStyle.Standard,
                    DefaultCellStyle =
                    {
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.Red
                    }
                };

                dgvLoans.Columns.Add(deleteColumn);
            }

            dgvLoans.ClearSelection();

            return bodyLayout;
        }

        private void CustomerNameStyle()
        {
            lblCustomerName.Dock = DockStyle.Fill;
            lblCustomerName.TextAlign = ContentAlignment.MiddleCenter;
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        }

        private void AddLoanButtonStyle()
        {          
            btnAddNewLoan.Dock = DockStyle.Fill;
            btnAddNewLoan.Margin = new Padding(40);

            var style = new FormStyle();
            style.StyleButton(btnAddNewLoan, Color.ForestGreen, 13, 25);

            pnlLoanButton.Controls.Clear();
            pnlLoanButton.Controls.Add(btnAddNewLoan);
        }

        private void dgvInstallments_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvInstallments.Columns[e.ColumnIndex].Name == "CollectedAmount" ||
                dgvInstallments.Columns[e.ColumnIndex].Name == "CollectedBy" ||
                dgvInstallments.Columns[e.ColumnIndex].Name == "CollectedDate")
            {
                var cell = dgvInstallments.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (cell.Value?.ToString() == "✏️")
                    cell.Value = ""; // clear placeholder so user can type numeric value
            }
        }

        private void dgvInstallments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInstallments.Columns[e.ColumnIndex].Name == "CollectedAmount" ||
                dgvInstallments.Columns[e.ColumnIndex].Name == "CollectedBy" ||
                dgvInstallments.Columns[e.ColumnIndex].Name == "CollectedDate")
            {
                if (e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    e.Value = "✏️"; // show placeholder when empty
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
