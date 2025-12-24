using ClosedXML.Excel;
using LoanBookApp.Helpers;
using MicroFinanceApp.Data;
using Microsoft.VisualBasic;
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
    public partial class ViewReports : Form
    {
        private readonly DatabaseHelper _db;
        public ViewReports()
        {
            InitializeComponent();
            _db = new DatabaseHelper();
        }

        private void ViewReports_Load(object sender, EventArgs e)
        {
            this.Text = "Reports";
            this.WindowState = FormWindowState.Maximized;

            pnlReport.Dock = DockStyle.Fill;

            cmbFilter.Items.AddRange(new string[] { "Daily", "Weekly", "Monthly", "Yearly" });
            cmbFilter.SelectedIndex = 0;

            SetupResponsiveLayout();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filter = cmbFilter.SelectedItem.ToString();

            switch (filter)
            {
                case "Daily":
                case "Weekly":
                    dateStart.Format = DateTimePickerFormat.Short;
                    dateStart.ShowUpDown = false;
                    dateEnd.Format = DateTimePickerFormat.Short;
                    dateEnd.ShowUpDown = false;
                    break;
                case "Monthly":
                    dateStart.Format = DateTimePickerFormat.Custom;
                    dateStart.CustomFormat = "MMMM yyyy";
                    dateStart.ShowUpDown = true;
                    dateEnd.Format = DateTimePickerFormat.Custom;
                    dateEnd.CustomFormat = "MMMM yyyy";
                    dateEnd.ShowUpDown = true;
                    break;
                case "Yearly":
                    dateStart.Format = DateTimePickerFormat.Custom;
                    dateStart.CustomFormat = "yyyy";
                    dateStart.ShowUpDown = true;
                    dateEnd.Format = DateTimePickerFormat.Custom;
                    dateEnd.CustomFormat = "yyyy";
                    dateEnd.ShowUpDown = true;
                    break;
            }
        }

        private void btnLoadReport_Click(object sender, EventArgs e)
        {
            string filter = cmbFilter.SelectedItem.ToString();
            DateTime selectedStartDate = dateStart.Value;
            DateTime selectedEndDate = dateEnd.Value;

            DataTable dt = GetReportData(filter, selectedStartDate, selectedEndDate);
            dgvReport.DataSource = dt;
        }

        private DataTable GetReportData(string filter, DateTime startDate, DateTime endDate)
        {
            var dt = _db.GetReportData(filter, DateOnly.FromDateTime(startDate), DateOnly.FromDateTime(endDate));
            return dt;
        }

        private void SetupResponsiveLayout()
        {
            var style = new FormStyle();

            // FILTER PANEL
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Height = 240;
            pnlFilter.Padding = new Padding(20);
            pnlFilter.BackColor = Color.FromArgb(240, 250, 245);

            // DATA PANEL
            pnlData.Dock = DockStyle.Fill;

            // GRID
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvReport.MultiSelect = false;
            style.StyleDataGridView(dgvReport);

            // MAIN LAYOUT (4 COLUMNS)
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                Padding = new Padding(10)
            };

            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15f)); // Labels
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f)); // Inputs
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f)); // Load
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f)); // Excel

            // LABEL COLUMN
            var lblLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            lblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            lblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            lblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

            lblLayout.Controls.Add(lblFilter, 0, 0);
            lblLayout.Controls.Add(lblFromDate, 0, 1);
            lblLayout.Controls.Add(lblToDate, 0, 2);

            // INPUT COLUMN
            var inputLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

            inputLayout.Controls.Add(cmbFilter, 0, 0);
            inputLayout.Controls.Add(dateStart, 0, 1);
            inputLayout.Controls.Add(dateEnd, 0, 2);

            cmbFilter.Dock = DockStyle.Fill;
            dateStart.Dock = DockStyle.Fill;
            dateEnd.Dock = DockStyle.Fill;

            // LOAD BUTTON COLUMN
            var loadLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            loadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33f));
            loadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34f));
            loadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33f));

            loadLayout.Controls.Add(btnLoadReport, 0, 1);
            btnLoadReport.Dock = DockStyle.Fill;

            // EXCEL BUTTON COLUMN (SEPARATE)
            var excelLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            excelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33f));
            excelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34f));
            excelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33f));

            excelLayout.Controls.Add(btnExcel, 0, 1);
            btnExcel.Dock = DockStyle.Fill;

            // STYLES
            style.StyleLabels(lblFilter);
            style.StyleLabels(lblFromDate);
            style.StyleLabels(lblToDate);

            style.StyleCombo(cmbFilter);
            style.StyleDateTimePicker(dateStart);
            style.StyleDateTimePicker(dateEnd);

            style.StyleButton(btnLoadReport, Color.FromArgb(51, 179, 133), 12, 45);
            style.StyleButton(btnExcel, Color.DarkOliveGreen, 12, 90);

            // BUILD
            mainLayout.Controls.Add(lblLayout, 0, 0);
            mainLayout.Controls.Add(inputLayout, 1, 0);
            mainLayout.Controls.Add(loadLayout, 2, 0);
            mainLayout.Controls.Add(excelLayout, 3, 0);

            pnlFilter.Controls.Clear();
            pnlFilter.Controls.Add(mainLayout);

            pnlData.Controls.Clear();
            pnlData.Controls.Add(dgvReport);
        }

        //private void pnlFilter_Resize(object sender, EventArgs e)
        //{
        //    cmbFilter.Width = this.ClientSize.Width / 4;
        //    dateStart.Width = this.ClientSize.Width / 4;
        //    dateEnd.Width = this.ClientSize.Width / 4;
        //    btnLoadReport.Width = this.ClientSize.Width / 8;
        //    btnLoadReport.Left = (dateEnd.Right) - btnLoadReport.Width;
        //    btnExcel.Width = this.ClientSize.Width / 12;
        //    btnExcel.Left = this.ClientSize.Width - btnExcel.Width - 15;
        //}

        private void btnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable("Report");
            dt = _db.GetExcelReportData();

            string fileName = $"Report_{DateTime.Now:yyyy-MM-dd}.xlsx";

            // Ask user where to save
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook|*.xlsx";
                sfd.FileName = fileName;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook wb = new XLWorkbook())
                        {
                            wb.Worksheets.Add(dt, "Report");
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Excel file saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
