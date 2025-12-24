namespace LoanBookApp
{
    partial class ViewLoansForm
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
            dgvLoans = new DataGridView();
            lblCustomerName = new Label();
            dgvInstallments = new DataGridView();
            btnAddNewLoan = new Button();
            pnlViewLoanMain = new Panel();
            pnlLoanButton = new Panel();
            pnlCustomerName = new Panel();
            pnlInstallment = new Panel();
            pnlLoan = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstallments).BeginInit();
            pnlViewLoanMain.SuspendLayout();
            pnlLoanButton.SuspendLayout();
            pnlCustomerName.SuspendLayout();
            pnlInstallment.SuspendLayout();
            pnlLoan.SuspendLayout();
            SuspendLayout();
            // 
            // dgvLoans
            // 
            dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoans.Location = new Point(11, 11);
            dgvLoans.Margin = new Padding(3, 2, 3, 2);
            dgvLoans.Name = "dgvLoans";
            dgvLoans.RowHeadersWidth = 51;
            dgvLoans.Size = new Size(692, 110);
            dgvLoans.TabIndex = 0;
            dgvLoans.CellClick += dgvLoans_CellClick;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(11, 14);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(94, 15);
            lblCustomerName.TabIndex = 1;
            lblCustomerName.Text = "Customer Name";
            // 
            // dgvInstallments
            // 
            dgvInstallments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstallments.Location = new Point(11, 17);
            dgvInstallments.Margin = new Padding(3, 2, 3, 2);
            dgvInstallments.Name = "dgvInstallments";
            dgvInstallments.RowHeadersWidth = 51;
            dgvInstallments.Size = new Size(692, 104);
            dgvInstallments.TabIndex = 2;
            dgvInstallments.CellBeginEdit += dgvInstallments_CellBeginEdit;
            dgvInstallments.CellContentClick += dgvInstallments_CellContentClick;
            dgvInstallments.CellFormatting += dgvInstallments_CellFormatting;
            // 
            // btnAddNewLoan
            // 
            btnAddNewLoan.Location = new Point(31, 11);
            btnAddNewLoan.Margin = new Padding(3, 2, 3, 2);
            btnAddNewLoan.Name = "btnAddNewLoan";
            btnAddNewLoan.Size = new Size(139, 22);
            btnAddNewLoan.TabIndex = 3;
            btnAddNewLoan.Text = "Add New Loan";
            btnAddNewLoan.UseVisualStyleBackColor = true;
            btnAddNewLoan.Click += btnAddNewLoan_Click;
            // 
            // pnlViewLoanMain
            // 
            pnlViewLoanMain.Controls.Add(pnlLoanButton);
            pnlViewLoanMain.Controls.Add(pnlCustomerName);
            pnlViewLoanMain.Controls.Add(pnlInstallment);
            pnlViewLoanMain.Controls.Add(pnlLoan);
            pnlViewLoanMain.Location = new Point(40, 20);
            pnlViewLoanMain.Margin = new Padding(3, 2, 3, 2);
            pnlViewLoanMain.Name = "pnlViewLoanMain";
            pnlViewLoanMain.Size = new Size(832, 489);
            pnlViewLoanMain.TabIndex = 4;
            // 
            // pnlLoanButton
            // 
            pnlLoanButton.Controls.Add(btnAddNewLoan);
            pnlLoanButton.Location = new Point(559, 27);
            pnlLoanButton.Margin = new Padding(3, 2, 3, 2);
            pnlLoanButton.Name = "pnlLoanButton";
            pnlLoanButton.Size = new Size(219, 42);
            pnlLoanButton.TabIndex = 7;
            // 
            // pnlCustomerName
            // 
            pnlCustomerName.Controls.Add(lblCustomerName);
            pnlCustomerName.Location = new Point(58, 27);
            pnlCustomerName.Margin = new Padding(3, 2, 3, 2);
            pnlCustomerName.Name = "pnlCustomerName";
            pnlCustomerName.Size = new Size(219, 42);
            pnlCustomerName.TabIndex = 6;
            // 
            // pnlInstallment
            // 
            pnlInstallment.Controls.Add(dgvInstallments);
            pnlInstallment.Location = new Point(58, 269);
            pnlInstallment.Margin = new Padding(3, 2, 3, 2);
            pnlInstallment.Name = "pnlInstallment";
            pnlInstallment.Size = new Size(720, 137);
            pnlInstallment.TabIndex = 5;
            // 
            // pnlLoan
            // 
            pnlLoan.Controls.Add(dgvLoans);
            pnlLoan.Location = new Point(58, 105);
            pnlLoan.Margin = new Padding(3, 2, 3, 2);
            pnlLoan.Name = "pnlLoan";
            pnlLoan.Size = new Size(720, 134);
            pnlLoan.TabIndex = 4;
            // 
            // ViewLoansForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(883, 518);
            Controls.Add(pnlViewLoanMain);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ViewLoansForm";
            Text = "ViewLoansForm";
            WindowState = FormWindowState.Maximized;
            Load += ViewLoansForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstallments).EndInit();
            pnlViewLoanMain.ResumeLayout(false);
            pnlLoanButton.ResumeLayout(false);
            pnlCustomerName.ResumeLayout(false);
            pnlCustomerName.PerformLayout();
            pnlInstallment.ResumeLayout(false);
            pnlLoan.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvLoans;
        private Label lblCustomerName;
        private DataGridView dgvInstallments;
        private Button btnAddNewLoan;
        private Panel pnlViewLoanMain;
        private Panel pnlInstallment;
        private Panel pnlLoan;
        private Panel pnlLoanButton;
        private Panel pnlCustomerName;
        private Label label1;
    }
}