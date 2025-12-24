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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LoanBookApp
{
    public partial class ViewCustomersForm : Form
    {
        private readonly DatabaseHelper _db;
        private DataTable customersTable;
        public ViewCustomersForm()
        {
            InitializeComponent();
            _db = new DatabaseHelper();
        }

        private void ViewCustomersForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Customers";

            pnlViewCustomer.Dock = DockStyle.Fill;

            // SEARCH PANEL
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Height = 85;
            pnlSearch.Padding = new Padding(20);

            txtSearch.Dock = DockStyle.Fill;   // DOCK ONLY
            txtSearch.Margin = new Padding(0, 0, 10, 0);

            // CONTENT PANEL
            pnlContent.Dock = DockStyle.Fill;

            // GRID
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvCustomers.MultiSelect = false;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(dgvCustomers);

            // ENSURE DOCK ORDER
            pnlViewCustomer.Controls.Clear();
            pnlViewCustomer.Controls.Add(pnlContent); // Fill first
            pnlViewCustomer.Controls.Add(pnlSearch);  // Top last

            // STYLES
            AddSearchBoxStyles();

            var style = new FormStyle();
            style.StyleDataGridView(dgvCustomers);

            // DATA
            customersTable = _db.GetAllCustomers();
            dgvCustomers.DataSource = customersTable;

            // DELETE BUTTON
            if (!dgvCustomers.Columns.Contains("Delete"))
            {
                var deleteColumn = new DataGridViewButtonColumn
                {
                    Name = "Delete",
                    HeaderText = "",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true,
                    Width = 70,
                    FlatStyle = FlatStyle.Standard,
                    DefaultCellStyle =
                    {
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.Red
                    }
                };

                dgvCustomers.Columns.Add(deleteColumn);
            }

            dgvCustomers.ClearSelection();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int customerId = Convert.ToInt32(dgvCustomers.Rows[e.RowIndex].Cells["CustomerId"].Value);
                if (dgvCustomers.Columns[e.ColumnIndex].Name == "Delete")
                {
                    var result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete Customer", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        dgvCustomers.Rows.RemoveAt(e.RowIndex); // remove from DataGridView
                        _db.DeleteCustomer(customerId);
                    }
                }
                else
                {
                    string customerName = dgvCustomers.Rows[e.RowIndex].Cells["CustomerName"].Value.ToString();

                    ViewLoansForm loanForm = new ViewLoansForm(customerId, customerName) { };
                    loanForm.ShowDialog();
                }

            }
        }

        private void AddSearchBoxStyles()
        {
            txtSearch.BorderStyle = BorderStyle.Fixed3D;
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Font = new Font("Segoe UI", 13);
            txtSearch.Padding = new Padding(25, 0, 0, 0);

            txtSearch.PlaceholderText = "Search by Name, NIC or Phone number";
        }       

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim(); // get search text

            if (string.IsNullOrEmpty(keyword))
            {
                dgvCustomers.DataSource = customersTable; // show all
                return;
            }

            // Filter rows using DataView
            DataView dv = new DataView(customersTable);
            dv.RowFilter = $"CustomerName LIKE '%{keyword}%' OR PhoneNumber1 LIKE '%{keyword}%' OR NIC LIKE '%{keyword}%'";
            dgvCustomers.DataSource = dv;
        }
    }
}
