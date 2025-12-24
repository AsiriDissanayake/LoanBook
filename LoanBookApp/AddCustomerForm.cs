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
    public partial class AddCustomerForm : Form
    {
        public AddCustomerForm()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var db = new DatabaseHelper();
                int id = db.AddCustomer(
                    txtCustomerName.Text,
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtNIC.Text,
                    txtAddress.Text,
                    txtArea.Text,
                    txtPhone1.Text,
                    txtPhone2.Text,
                    txtEmail.Text
                );
                MessageBox.Show($"Customer added successfully! ID = {id}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCustomerForm_Load(object sender, EventArgs e)
        {
            this.Text = "Add Customer";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(230, 250, 240);
            this.MinimumSize = new Size(900, 800);

            panelAddCustomer.Dock = DockStyle.Fill;
            panelAddCustomer.AutoScroll = true;
            panelAddCustomer.Padding = new Padding(0);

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

            // COLUMN SETUP
            tableLayoutPanel.ColumnStyles.Clear();
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));

            // ROW SETUP
            tableLayoutPanel.RowStyles.Clear();
            for (int i = 0; i < tableLayoutPanel.RowCount; i++)
            {
                tableLayoutPanel.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 55f));
            }

            // STYLES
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
            }

            // BUTTON STYLE (ONCE)
            var style = new FormStyle();
            style.StyleButton(btnSave, Color.DarkOliveGreen, 12, 55);

            // BUILD HIERARCHY
            pnlCenter.Controls.Add(tableLayoutPanel);
            panelAddCustomer.Controls.Clear();
            panelAddCustomer.Controls.Add(pnlCenter);

        }
    }
}
