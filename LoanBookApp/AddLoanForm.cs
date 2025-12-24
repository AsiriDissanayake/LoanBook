using LoanBookApp.Helpers;
using MicroFinanceApp.Data;
using Microsoft.Data.SqlClient;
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
    public partial class AddLoanForm : Form
    {
        private readonly DatabaseHelper _db;
        private readonly int _customerId;
        private readonly string _customerName = string.Empty;
        public AddLoanForm(int customerId = -1, string customerName = "")
        {
            InitializeComponent();
            _db = new DatabaseHelper();
            _customerId = customerId;
            _customerName = customerName;

            this.WindowState = FormWindowState.Maximized;

            LoadCustomers();
            GetLoanTypes();

            txtLoanAmount.TextChanged += CalculateInstallmentAmount;
            txtInstallments.TextChanged += CalculateInstallmentAmount;
            txtInterest.TextChanged += CalculateInstallmentAmount;
        }

        private void LoadCustomers()
        {
            try
            {

                cmbCustomer.DataSource = _db.GetAllCustomers();
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "CustomerId";

                cmbCustomer.SelectedIndex = cmbCustomer.FindStringExact(_customerName);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        private void GetLoanTypes()
        {
            cmbLoanType.Items.Clear();
            cmbLoanType.Items.Add("Daily");
            cmbLoanType.Items.Add("Weekly");
            cmbLoanType.Items.Add("Monthly");
            cmbLoanType.SelectedIndex = 0;
        }

        private void CalculateInstallmentAmount(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtLoanAmount.Text, out decimal loanAmount) &&
                decimal.TryParse(txtInterest.Text, out decimal interestRate) &&
                int.TryParse(txtInstallments.Text, out int numInstallments) &&
                numInstallments > 0)
            {
                var loanType = cmbLoanType.SelectedItem?.ToString();
                int NoOfMonths = 0;

                if (loanType == "Daily")
                {
                    NoOfMonths = numInstallments / 30;
                }
                else if (loanType == "Weekly")
                {
                    NoOfMonths = numInstallments / 4;
                }
                else if (loanType == "Monthly")
                {
                    NoOfMonths = numInstallments;
                }

                decimal totalWithInterest = loanAmount + (loanAmount * interestRate * NoOfMonths / 100);
                decimal installment = Math.Round(totalWithInterest / numInstallments, 2);
                txtInstallmentAmount.Text = installment.ToString("0.00");
            }
            else
            {
                txtInstallmentAmount.Clear();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
                var loanType = cmbLoanType.SelectedItem?.ToString();

                if (!decimal.TryParse(txtLoanAmount.Text, out decimal loanAmount))
                {
                    MessageBox.Show("Invalid loan amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtInstallments.Text, out int numberOfInstallments))
                {
                    MessageBox.Show("Invalid installment count.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtInstallmentAmount.Text, out decimal installmentAmount))
                {
                    MessageBox.Show("Invalid installment amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtInterest.Text, out decimal interestRate))
                {
                    MessageBox.Show("Invalid interest rate.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(loanType))
                {
                    MessageBox.Show("Please select a loan type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime startDate = dtpStartDate.Value;

                int loanId = _db.AddLoanWithInstallments(customerId, loanAmount, startDate, numberOfInstallments, installmentAmount, interestRate, loanType);

                MessageBox.Show($"Loan added successfully! Loan ID = {loanId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddLoanForm_Load(object sender, EventArgs e)
        {
            this.Text = "Add Loan";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(230, 250, 240);
            this.MinimumSize = new Size(900, 600);

            // ROOT PANEL
            panelAddLoan.Dock = DockStyle.Fill;
            panelAddLoan.AutoScroll = true;
            panelAddLoan.Padding = new Padding(0);

            // CENTER WRAPPER
            var pnlCenter = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(200, 80, 200, 80)
            };

            // TABLE
            tableLayoutPanel.Dock = DockStyle.Top;
            tableLayoutPanel.AutoSize = true;
            tableLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel.Padding = new Padding(40);

            // ROWS (ABSOLUTE HEIGHT = FORMS)
            tableLayoutPanel.RowStyles.Clear();
            for (int i = 0; i < tableLayoutPanel.RowCount; i++)
            {
                tableLayoutPanel.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 55f));
            }

            // COLUMNS
            tableLayoutPanel.ColumnStyles.Clear();
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));

            var style = new FormStyle();

            // CONTROL STYLES
            foreach (Control c in tableLayoutPanel.Controls)
            {
                if (c is TextBox tb)
                {
                    tb.Dock = DockStyle.Fill;
                    tb.Font = new Font("Segoe UI", 11F);
                }
                else if (c is Label lbl)
                {
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleLeft;
                    lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    lbl.ForeColor = Color.DimGray;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Dock = DockStyle.Fill;
                    style.StyleCombo(cmb);
                }
                else if (c is DateTimePicker picker)
                {
                    picker.Dock = DockStyle.Fill;
                    style.StyleDateTimePicker(picker);
                }
            }

            // BUTTON STYLE (ONCE ONLY)
            style.StyleButton(btnSave, Color.DarkOliveGreen, 12, 55);

            // BUILD HIERARCHY
            pnlCenter.Controls.Add(tableLayoutPanel);
            panelAddLoan.Controls.Clear();
            panelAddLoan.Controls.Add(pnlCenter);

        }
    }
    
}
