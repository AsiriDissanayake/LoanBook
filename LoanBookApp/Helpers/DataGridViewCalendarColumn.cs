using System;
using System.Windows.Forms;

namespace LoanBookApp.Helpers
{
    public class DataGridViewCalendarColumn : DataGridViewColumn
    {
        public DataGridViewCalendarColumn() : base(new DataGridViewCalendarCell())
        {
        }
    }

    public class DataGridViewCalendarCell : DataGridViewTextBoxCell
    {
        public DataGridViewCalendarCell()
        {
            this.Style.Format = "yyyy-MM-dd"; // Display format
        }

        public override Type EditType => typeof(DataGridViewCalendarEditingControl);

        public override Type ValueType => typeof(DateTime);

        public override object DefaultNewRowValue => DateTime.Now;

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);

            DateTimePicker ctl = DataGridView.EditingControl as DateTimePicker;

            if (this.Value == null || this.Value == DBNull.Value)
            {
                ctl.Value = DateTime.Now;
            }
            else
            {
                DateTime dt;
                if (!DateTime.TryParse(this.Value.ToString(), out dt))
                    dt = DateTime.Now;

                ctl.Value = dt;
            }
        }
    }

    public class DataGridViewCalendarEditingControl : DateTimePicker, IDataGridViewEditingControl
    {
        DataGridView dataGridView;
        bool valueChanged = false;
        int rowIndex;

        public DataGridViewCalendarEditingControl()
        {
            this.Format = DateTimePickerFormat.Short;
        }

        public object EditingControlFormattedValue
        {
            get { return this.Value.ToShortDateString(); }
            set
            {
                if (value is string s && DateTime.TryParse(s, out var dt))
                    this.Value = dt;
            }
        }

        public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
        {
            return EditingControlFormattedValue;
        }

        public void ApplyCellStyleToEditingControl(DataGridViewCellStyle style)
        {
            this.Font = style.Font;
            this.CalendarForeColor = style.ForeColor;
            this.CalendarMonthBackground = style.BackColor;
        }

        public int EditingControlRowIndex
        {
            get { return rowIndex; }
            set { rowIndex = value; }
        }

        public bool EditingControlWantsInputKey(Keys key, bool gridWantsInputKey) => true;

        public void PrepareEditingControlForEdit(bool selectAll) { }

        public bool RepositionEditingControlOnValueChange => false;

        public DataGridView EditingControlDataGridView
        {
            get { return dataGridView; }
            set { dataGridView = value; }
        }

        public bool EditingControlValueChanged
        {
            get { return valueChanged; }
            set { valueChanged = value; }
        }

        public Cursor EditingControlCursor => base.Cursor;

        public Cursor EditingPanelCursor => base.Cursor; // Implementing the missing interface member

        protected override void OnValueChanged(EventArgs eventargs)
        {
            valueChanged = true;
            dataGridView?.NotifyCurrentCellDirty(true);
            base.OnValueChanged(eventargs);
        }
    }
}
