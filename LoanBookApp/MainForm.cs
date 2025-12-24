using LoanBookApp.Helpers;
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            AddCustomerForm customerForm = new AddCustomerForm();
            customerForm.ShowDialog(); // open as modal dialog
        }

        private void btnAddLoan_Click(object sender, EventArgs e)
        {
            AddLoanForm loanForm = new AddLoanForm();
            loanForm.ShowDialog(); // open as modal dialog
        }

        private void btnViewCustomer_Click(object sender, EventArgs e)
        {
            ViewCustomersForm customerViewForm = new ViewCustomersForm();
            customerViewForm.ShowDialog();
        }
        private void btnReports_Click(object sender, EventArgs e)
        {
            ViewReports reportForm = new ViewReports();
            reportForm.ShowDialog();
        }
        private void btnDaily_Click(object sender, EventArgs e)
        {
            DailyUpdate dailyUpdate = new DailyUpdate();
            dailyUpdate.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            // Main container
            pnlMain.Dock = DockStyle.Fill;

            // Header section
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 160;

            lblTitle.AutoSize = false;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Font = new Font("Tempus Sans ITC", 40, FontStyle.Regular);

            tblMain.Dock = DockStyle.Fill;
            tblMain.ColumnCount = 2;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

            pnlImage.Dock = DockStyle.Fill;
            pictureBoxLogo.Dock = DockStyle.Fill;
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;

            pnlButtons.Dock = DockStyle.Fill;
            pnlButtons.AutoScroll = true;

            var style = new FormStyle();

            style.StyleButton(btnViewCustomer, Color.DarkGreen, 15, 45);
            style.StyleButton(btnAddCustomer, Color.Green, 15, 45);
            style.StyleButton(btnAddLoan, Color.DarkOliveGreen, 15, 45);
            style.StyleButton(btnReports, Color.YellowGreen, 15, 45);
            style.StyleButton(btnDaily, Color.Green, 15, 45);

            SetupButtonsLayout();

            string imagePath = Path.Combine(Application.StartupPath, "Resources", "Loan book.png");

            if (File.Exists(imagePath))
            {
                pictureBoxLogo.Image = Image.FromFile(imagePath);
                pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                MessageBox.Show("Logo image not found at " + imagePath);
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            ResizeHeaderFont();
        }

        private void ResizeHeaderFont()
        {
            int newSize = this.Width / 25;
            if (newSize < 18) newSize = 18;
            if (newSize > 45) newSize = 40;

            lblTitle.Font = new Font("Tempus Sans ITC", newSize, FontStyle.Regular);
        }

        private void SetupButtonsLayout()
        {
            pnlButtons.Controls.Clear();

            var tblButtons = new TableLayoutPanel();
            tblButtons.Dock = DockStyle.Fill;
            tblButtons.ColumnCount = 1;
            tblButtons.RowCount = 5;
            tblButtons.Padding = new Padding(60);
            tblButtons.AutoSize = false;

            for (int i = 0; i < 5; i++)
            {
                tblButtons.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 25f));
            }

            btnViewCustomer.Dock = DockStyle.Fill;
            btnAddCustomer.Dock = DockStyle.Fill;
            btnAddLoan.Dock = DockStyle.Fill;
            btnDaily.Dock = DockStyle.Fill;
            btnReports.Dock = DockStyle.Fill;

            btnViewCustomer.Height = 60;
            btnAddCustomer.Height = 60;
            btnAddLoan.Height = 60;
            btnDaily.Height = 60;
            btnReports.Height = 60;

            tblButtons.Controls.Add(btnViewCustomer, 0, 0);
            tblButtons.Controls.Add(btnAddCustomer, 0, 1);
            tblButtons.Controls.Add(btnAddLoan, 0, 2);
            tblButtons.Controls.Add(btnDaily, 0, 3);
            tblButtons.Controls.Add(btnReports, 0, 4);

            pnlButtons.Controls.Add(tblButtons);
        }
    }
}
