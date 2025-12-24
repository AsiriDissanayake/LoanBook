namespace LoanBookApp
{
    partial class ViewCustomersForm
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
            dgvCustomers = new DataGridView();
            txtSearch = new TextBox();
            pnlViewCustomer = new Panel();
            pnlContent = new Panel();
            pnlSearch = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            pnlViewCustomer.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlSearch.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(3, 14);
            dgvCustomers.Margin = new Padding(3, 2, 3, 2);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.Size = new Size(962, 78);
            dgvCustomers.TabIndex = 0;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = SystemColors.Control;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(13, 15);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(720, 29);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pnlViewCustomer
            // 
            pnlViewCustomer.Controls.Add(pnlContent);
            pnlViewCustomer.Controls.Add(pnlSearch);
            pnlViewCustomer.Location = new Point(26, 16);
            pnlViewCustomer.Margin = new Padding(3, 2, 3, 2);
            pnlViewCustomer.Name = "pnlViewCustomer";
            pnlViewCustomer.Size = new Size(1004, 393);
            pnlViewCustomer.TabIndex = 3;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(dgvCustomers);
            pnlContent.Location = new Point(13, 142);
            pnlContent.Margin = new Padding(3, 2, 3, 2);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(973, 132);
            pnlContent.TabIndex = 5;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(13, 15);
            pnlSearch.Margin = new Padding(3, 2, 3, 2);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(973, 94);
            pnlSearch.TabIndex = 4;
            // 
            // ViewCustomersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1038, 431);
            Controls.Add(pnlViewCustomer);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ViewCustomersForm";
            Text = "ViewCustomersForm";
            WindowState = FormWindowState.Maximized;
            Load += ViewCustomersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            pnlViewCustomer.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtSearch;
        private Button btnSearch;
        private Panel panelLoanDetails;
        private Panel pnlViewCustomer;
        private Panel pnlSearch;
        private Panel pnlContent;
    }
}