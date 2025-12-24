namespace LoanBookApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAddCustomer = new Button();
            btnAddLoan = new Button();
            lblTitle = new Label();
            btnViewCustomer = new Button();
            pictureBoxLogo = new PictureBox();
            pnlMain = new Panel();
            tblMain = new TableLayoutPanel();
            pnlImage = new Panel();
            pnlButtons = new Panel();
            btnReports = new Button();
            pnlHeader = new Panel();
            btnDaily = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            pnlMain.SuspendLayout();
            tblMain.SuspendLayout();
            pnlImage.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.BackColor = SystemColors.Control;
            btnAddCustomer.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddCustomer.Location = new Point(3, 52);
            btnAddCustomer.Margin = new Padding(3, 2, 3, 2);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(186, 45);
            btnAddCustomer.TabIndex = 0;
            btnAddCustomer.Text = "Add Customer";
            btnAddCustomer.UseVisualStyleBackColor = false;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // btnAddLoan
            // 
            btnAddLoan.BackColor = SystemColors.Control;
            btnAddLoan.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddLoan.Location = new Point(3, 102);
            btnAddLoan.Margin = new Padding(3, 2, 3, 2);
            btnAddLoan.Name = "btnAddLoan";
            btnAddLoan.Size = new Size(186, 41);
            btnAddLoan.TabIndex = 1;
            btnAddLoan.Text = "Add Loan";
            btnAddLoan.UseVisualStyleBackColor = false;
            btnAddLoan.Click += btnAddLoan_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tempus Sans ITC", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(146, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(531, 35);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "LoanBook MicroFinance Management System";
            // 
            // btnViewCustomer
            // 
            btnViewCustomer.BackColor = SystemColors.Control;
            btnViewCustomer.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnViewCustomer.Location = new Point(3, -2);
            btnViewCustomer.Margin = new Padding(3, 2, 3, 2);
            btnViewCustomer.Name = "btnViewCustomer";
            btnViewCustomer.Size = new Size(186, 50);
            btnViewCustomer.TabIndex = 3;
            btnViewCustomer.Text = "View Customers";
            btnViewCustomer.UseVisualStyleBackColor = false;
            btnViewCustomer.Click += btnViewCustomer_Click;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Location = new Point(32, 26);
            pictureBoxLogo.Margin = new Padding(3, 2, 3, 2);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(211, 182);
            pictureBoxLogo.TabIndex = 4;
            pictureBoxLogo.TabStop = false;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(tblMain);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Location = new Point(29, 32);
            pnlMain.Margin = new Padding(3, 2, 3, 2);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(954, 397);
            pnlMain.TabIndex = 5;
            // 
            // tblMain
            // 
            tblMain.ColumnCount = 2;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblMain.Controls.Add(pnlImage, 0, 0);
            tblMain.Controls.Add(pnlButtons, 1, 0);
            tblMain.Location = new Point(33, 131);
            tblMain.Margin = new Padding(3, 2, 3, 2);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 1;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblMain.Size = new Size(886, 263);
            tblMain.TabIndex = 1;
            // 
            // pnlImage
            // 
            pnlImage.Controls.Add(pictureBoxLogo);
            pnlImage.Location = new Point(3, 2);
            pnlImage.Margin = new Padding(3, 2, 3, 2);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(290, 242);
            pnlImage.TabIndex = 1;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnDaily);
            pnlButtons.Controls.Add(btnReports);
            pnlButtons.Controls.Add(btnAddLoan);
            pnlButtons.Controls.Add(btnViewCustomer);
            pnlButtons.Controls.Add(btnAddCustomer);
            pnlButtons.Location = new Point(446, 2);
            pnlButtons.Margin = new Padding(3, 2, 3, 2);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(407, 242);
            pnlButtons.TabIndex = 2;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(0, 201);
            btnReports.Margin = new Padding(3, 2, 3, 2);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(186, 39);
            btnReports.TabIndex = 4;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(33, 32);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(886, 63);
            pnlHeader.TabIndex = 0;
            // 
            // btnDaily
            // 
            btnDaily.Location = new Point(3, 148);
            btnDaily.Name = "btnDaily";
            btnDaily.Size = new Size(183, 48);
            btnDaily.TabIndex = 5;
            btnDaily.Text = "Daily Update";
            btnDaily.UseVisualStyleBackColor = true;
            btnDaily.Click += btnDaily_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 634);
            Controls.Add(pnlMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "Add Loan";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            Resize += MainForm_Resize;
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            pnlMain.ResumeLayout(false);
            tblMain.ResumeLayout(false);
            pnlImage.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddCustomer;
        private Button btnAddLoan;
        private Label lblTitle;
        private Button btnViewCustomer;
        private PictureBox pictureBoxLogo;
        private Panel pnlMain;
        private Panel pnlHeader;
        private Panel pnlButtons;
        private Panel pnlImage;
        private TableLayoutPanel tblMain;
        private Button btnReports;
        private Button btnDaily;
    }
}