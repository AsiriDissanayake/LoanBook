namespace LoanBookApp
{
    partial class ViewReports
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
            pnlReport = new Panel();
            pnlData = new Panel();
            dgvReport = new DataGridView();
            pnlFilter = new Panel();
            btnExcel = new Button();
            lblFilter = new Label();
            cmbFilter = new ComboBox();
            btnLoadReport = new Button();
            lblFromDate = new Label();
            dateEnd = new DateTimePicker();
            lblToDate = new Label();
            dateStart = new DateTimePicker();
            pnlReport.SuspendLayout();
            pnlData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            pnlFilter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlReport
            // 
            pnlReport.Controls.Add(pnlData);
            pnlReport.Controls.Add(pnlFilter);
            pnlReport.Location = new Point(24, 35);
            pnlReport.Name = "pnlReport";
            pnlReport.Size = new Size(782, 465);
            pnlReport.TabIndex = 0;
            // 
            // pnlData
            // 
            pnlData.Controls.Add(dgvReport);
            pnlData.Location = new Point(31, 236);
            pnlData.Name = "pnlData";
            pnlData.Size = new Size(721, 174);
            pnlData.TabIndex = 9;
            // 
            // dgvReport
            // 
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(27, 19);
            dgvReport.Name = "dgvReport";
            dgvReport.RowHeadersWidth = 51;
            dgvReport.Size = new Size(656, 136);
            dgvReport.TabIndex = 7;
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(btnExcel);
            pnlFilter.Controls.Add(lblFilter);
            pnlFilter.Controls.Add(cmbFilter);
            pnlFilter.Controls.Add(btnLoadReport);
            pnlFilter.Controls.Add(lblFromDate);
            pnlFilter.Controls.Add(dateEnd);
            pnlFilter.Controls.Add(lblToDate);
            pnlFilter.Controls.Add(dateStart);
            pnlFilter.Location = new Point(31, 31);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(721, 199);
            pnlFilter.TabIndex = 8;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(586, 18);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(111, 88);
            btnExcel.TabIndex = 7;
            btnExcel.Text = "Download Excel File";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(16, 26);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(73, 20);
            lblFilter.TabIndex = 5;
            lblFilter.Text = "Filter By  :";
            // 
            // cmbFilter
            // 
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Location = new Point(139, 18);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(361, 28);
            cmbFilter.TabIndex = 0;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // btnLoadReport
            // 
            btnLoadReport.Location = new Point(16, 154);
            btnLoadReport.Name = "btnLoadReport";
            btnLoadReport.Size = new Size(163, 29);
            btnLoadReport.TabIndex = 6;
            btnLoadReport.Text = "View Report";
            btnLoadReport.UseVisualStyleBackColor = true;
            btnLoadReport.Click += btnLoadReport_Click;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Location = new Point(16, 68);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(74, 20);
            lblFromDate.TabIndex = 3;
            lblFromDate.Text = "From       :";
            // 
            // dateEnd
            // 
            dateEnd.Location = new Point(139, 106);
            dateEnd.Name = "dateEnd";
            dateEnd.Size = new Size(250, 27);
            dateEnd.TabIndex = 2;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Location = new Point(16, 111);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(72, 20);
            lblToDate.TabIndex = 4;
            lblToDate.Text = "To           :";
            // 
            // dateStart
            // 
            dateStart.Location = new Point(139, 63);
            dateStart.Name = "dateStart";
            dateStart.Size = new Size(250, 27);
            dateStart.TabIndex = 1;
            // 
            // ViewReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1046, 499);
            Controls.Add(pnlReport);
            Name = "ViewReports";
            Text = "ViewReports";
            Load += ViewReports_Load;
            pnlReport.ResumeLayout(false);
            pnlData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlReport;
        private ComboBox cmbFilter;
        private DateTimePicker dateStart;
        private DateTimePicker dateEnd;
        private Label lblFilter;
        private Label lblToDate;
        private Label lblFromDate;
        private DataGridView dgvReport;
        private Button btnLoadReport;
        private Panel pnlData;
        private Panel pnlFilter;
        private Button btnExcel;
    }
}