namespace LoanBookApp
{
    partial class DailyUpdate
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
            pnlDailyUpdate = new Panel();
            pnlBottom = new Panel();
            dgvDailyUpdate = new DataGridView();
            pnlTop = new Panel();
            pnlSearch = new Panel();
            txtSearch = new TextBox();
            pnlDate = new Panel();
            dateDue = new DateTimePicker();
            pnlDailyUpdate.SuspendLayout();
            pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDailyUpdate).BeginInit();
            pnlTop.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlDate.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDailyUpdate
            // 
            pnlDailyUpdate.Controls.Add(pnlBottom);
            pnlDailyUpdate.Controls.Add(pnlTop);
            pnlDailyUpdate.Location = new Point(48, 46);
            pnlDailyUpdate.Name = "pnlDailyUpdate";
            pnlDailyUpdate.Size = new Size(714, 331);
            pnlDailyUpdate.TabIndex = 0;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(dgvDailyUpdate);
            pnlBottom.Location = new Point(15, 102);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(673, 213);
            pnlBottom.TabIndex = 4;
            // 
            // dgvDailyUpdate
            // 
            dgvDailyUpdate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDailyUpdate.Location = new Point(26, 21);
            dgvDailyUpdate.Name = "dgvDailyUpdate";
            dgvDailyUpdate.Size = new Size(633, 181);
            dgvDailyUpdate.TabIndex = 2;
            dgvDailyUpdate.CellBeginEdit += dgvDailyUpdate_CellBeginEdit;
            dgvDailyUpdate.CellContentClick += dgvDailyUpdate_CellContentClick;
            dgvDailyUpdate.CellFormatting += dgvDailyUpdate_CellFormatting;
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(pnlSearch);
            pnlTop.Controls.Add(pnlDate);
            pnlTop.Location = new Point(15, 15);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(673, 71);
            pnlTop.TabIndex = 3;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(12, 13);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(350, 48);
            pnlSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(14, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(274, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pnlDate
            // 
            pnlDate.Controls.Add(dateDue);
            pnlDate.Location = new Point(392, 13);
            pnlDate.Name = "pnlDate";
            pnlDate.Size = new Size(267, 48);
            pnlDate.TabIndex = 1;
            // 
            // dateDue
            // 
            dateDue.Location = new Point(20, 12);
            dateDue.Name = "dateDue";
            dateDue.Size = new Size(200, 23);
            dateDue.TabIndex = 0;
            dateDue.ValueChanged += dateDue_ValueChanged;
            // 
            // DailyUpdate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlDailyUpdate);
            Name = "DailyUpdate";
            Text = "DailyUpdate";
            Load += DailyUpdate_Load;
            pnlDailyUpdate.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDailyUpdate).EndInit();
            pnlTop.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlDate.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDailyUpdate;
        private Panel pnlDate;
        private Panel pnlSearch;
        private Panel pnlBottom;
        private DataGridView dgvDailyUpdate;
        private Panel pnlTop;
        private TextBox txtSearch;
        private DateTimePicker dateDue;
    }
}