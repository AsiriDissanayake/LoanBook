namespace LoanBookApp
{
    partial class AddLoanForm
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
            Label lblCustomerId;
            Label lblLoanAmount;
            Label lblStartDate;
            Label lblInstallments;
            Label lblInstallmentAmount;
            Label lblType;
            Label label1;
            txtLoanAmount = new TextBox();
            dtpStartDate = new DateTimePicker();
            txtInstallments = new TextBox();
            txtInstallmentAmount = new TextBox();
            btnSave = new Button();
            cmbCustomer = new ComboBox();
            cmbLoanType = new ComboBox();
            txtInterest = new TextBox();
            tableLayoutPanel = new TableLayoutPanel();
            panelAddLoan = new Panel();
            lblCustomerId = new Label();
            lblLoanAmount = new Label();
            lblStartDate = new Label();
            lblInstallments = new Label();
            lblInstallmentAmount = new Label();
            lblType = new Label();
            label1 = new Label();
            tableLayoutPanel.SuspendLayout();
            panelAddLoan.SuspendLayout();
            SuspendLayout();
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(3, 0);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(59, 15);
            lblCustomerId.TabIndex = 0;
            lblCustomerId.Text = "Customer";
            // 
            // lblLoanAmount
            // 
            lblLoanAmount.AutoSize = true;
            lblLoanAmount.Location = new Point(3, 76);
            lblLoanAmount.Name = "lblLoanAmount";
            lblLoanAmount.Size = new Size(80, 15);
            lblLoanAmount.TabIndex = 2;
            lblLoanAmount.Text = "Loan Amount";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(3, 120);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(58, 15);
            lblStartDate.TabIndex = 2;
            lblStartDate.Text = "Start Date";
            // 
            // lblInstallments
            // 
            lblInstallments.AutoSize = true;
            lblInstallments.Location = new Point(3, 165);
            lblInstallments.Name = "lblInstallments";
            lblInstallments.Size = new Size(107, 15);
            lblInstallments.TabIndex = 5;
            lblInstallments.Text = "No. of Installments";
            // 
            // lblInstallmentAmount
            // 
            lblInstallmentAmount.AutoSize = true;
            lblInstallmentAmount.Location = new Point(3, 248);
            lblInstallmentAmount.Name = "lblInstallmentAmount";
            lblInstallmentAmount.Size = new Size(113, 15);
            lblInstallmentAmount.TabIndex = 7;
            lblInstallmentAmount.Text = "Installment Amount";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(3, 40);
            lblType.Name = "lblType";
            lblType.Size = new Size(61, 15);
            lblType.TabIndex = 9;
            lblType.Text = "Loan Type";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 203);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 14;
            label1.Text = "Interest Rate";
            // 
            // txtLoanAmount
            // 
            txtLoanAmount.Location = new Point(213, 78);
            txtLoanAmount.Margin = new Padding(3, 2, 3, 2);
            txtLoanAmount.Name = "txtLoanAmount";
            txtLoanAmount.Size = new Size(175, 23);
            txtLoanAmount.TabIndex = 3;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(213, 122);
            dtpStartDate.Margin = new Padding(3, 2, 3, 2);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(175, 23);
            dtpStartDate.TabIndex = 4;
            // 
            // txtInstallments
            // 
            txtInstallments.Location = new Point(213, 167);
            txtInstallments.Margin = new Padding(3, 2, 3, 2);
            txtInstallments.Name = "txtInstallments";
            txtInstallments.Size = new Size(175, 23);
            txtInstallments.TabIndex = 6;
            // 
            // txtInstallmentAmount
            // 
            txtInstallmentAmount.Location = new Point(213, 250);
            txtInstallmentAmount.Margin = new Padding(3, 2, 3, 2);
            txtInstallmentAmount.Name = "txtInstallmentAmount";
            txtInstallmentAmount.ReadOnly = true;
            txtInstallmentAmount.Size = new Size(175, 23);
            txtInstallmentAmount.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.Location = new Point(213, 296);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(82, 25);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save Loan";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cmbCustomer
            // 
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(213, 2);
            cmbCustomer.Margin = new Padding(3, 2, 3, 2);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(175, 23);
            cmbCustomer.TabIndex = 12;
            // 
            // cmbLoanType
            // 
            cmbLoanType.FormattingEnabled = true;
            cmbLoanType.Location = new Point(213, 42);
            cmbLoanType.Margin = new Padding(3, 2, 3, 2);
            cmbLoanType.Name = "cmbLoanType";
            cmbLoanType.Size = new Size(175, 23);
            cmbLoanType.TabIndex = 13;
            // 
            // txtInterest
            // 
            txtInterest.Location = new Point(213, 205);
            txtInterest.Margin = new Padding(3, 2, 3, 2);
            txtInterest.Name = "txtInterest";
            txtInterest.Size = new Size(175, 23);
            txtInterest.TabIndex = 15;
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 2;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.Controls.Add(btnSave, 1, 7);
            tableLayoutPanel.Controls.Add(txtInterest, 1, 5);
            tableLayoutPanel.Controls.Add(txtInstallmentAmount, 1, 6);
            tableLayoutPanel.Controls.Add(cmbCustomer, 1, 0);
            tableLayoutPanel.Controls.Add(lblInstallmentAmount, 0, 6);
            tableLayoutPanel.Controls.Add(label1, 0, 5);
            tableLayoutPanel.Controls.Add(lblType, 0, 1);
            tableLayoutPanel.Controls.Add(cmbLoanType, 1, 1);
            tableLayoutPanel.Controls.Add(lblLoanAmount, 0, 2);
            tableLayoutPanel.Controls.Add(txtLoanAmount, 1, 2);
            tableLayoutPanel.Controls.Add(txtInstallments, 1, 4);
            tableLayoutPanel.Controls.Add(lblStartDate, 0, 3);
            tableLayoutPanel.Controls.Add(lblInstallments, 0, 4);
            tableLayoutPanel.Controls.Add(dtpStartDate, 1, 3);
            tableLayoutPanel.Controls.Add(lblCustomerId, 0, 0);
            tableLayoutPanel.Location = new Point(37, 23);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 8;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel.Size = new Size(420, 344);
            tableLayoutPanel.TabIndex = 16;
            // 
            // panelAddLoan
            // 
            panelAddLoan.Controls.Add(tableLayoutPanel);
            panelAddLoan.Location = new Point(105, 28);
            panelAddLoan.Name = "panelAddLoan";
            panelAddLoan.Size = new Size(526, 418);
            panelAddLoan.TabIndex = 17;
            // 
            // AddLoanForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1057, 564);
            Controls.Add(panelAddLoan);
            Margin = new Padding(3, 2, 3, 2);
            Name = "AddLoanForm";
            Text = "AddLoanForm";
            WindowState = FormWindowState.Maximized;
            Load += AddLoanForm_Load;
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            panelAddLoan.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtLoanAmount;
        private DateTimePicker dtpStartDate;
        private TextBox txtInstallments;
        private TextBox txtInstallmentAmount;
        private Button btnSave;
        private ComboBox cmbCustomer;
        private ComboBox cmbLoanType;
        private TextBox txtInterest;
        private TableLayoutPanel tableLayoutPanel;
        private Panel panelAddLoan;
    }
}