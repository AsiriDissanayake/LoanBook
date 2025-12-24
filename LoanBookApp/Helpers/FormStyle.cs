using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanBookApp.Helpers
{
    public class FormStyle
    {
        public void StyleButton(Button btn, Color color, float fontSize, int height)
        {
            btn.Height = height;
            btn.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 3;
            btn.Margin = new Padding(5);
        }

        public void StyleCombo(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Popup;
            comboBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            comboBox.BackColor = Color.White;
            comboBox.ForeColor = Color.Black;
            comboBox.Margin = new Padding(5);
        }
        public void StyleDateTimePicker(DateTimePicker picker)
        {
            picker.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            picker.CalendarMonthBackground = Color.White;
            picker.CalendarTitleBackColor = Color.LightGray;
            picker.CalendarTitleForeColor = Color.Black;
            picker.Margin = new Padding(5);
        }

        public void StyleLabels(Label label)
        {
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(40, 40, 40);   // Dark gray (professional)
            label.AutoSize = true;
            label.Margin = new Padding(0, 5, 0, 5);
        }

        public void StyleDataGridView(DataGridView dgv)
        {
            // Basic
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;

            // Header style (Highlight)
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkOliveGreen;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 35;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;

            // Cell style
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightGray;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Grid color
            dgv.GridColor = Color.LightGray;

            // Alternate row color
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255); // light blue shade

            // Row height
            dgv.RowTemplate.Height = 30;

            // Remove row headers
            dgv.RowHeadersVisible = false;

            // Full row select
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
}
