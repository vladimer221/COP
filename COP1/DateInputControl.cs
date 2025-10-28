using System;
using System.Windows.Forms;

namespace COP1
{
    public partial class DateInputControl : UserControl
    {
        public DateInputControl()
        {
            InitializeComponent();  // Вызов метода из Designer.cs для инициализации компонентов
        }

        public DateTime? SelectedDate
        {
            get
            {
                return dateTimePicker.Checked ? dateTimePicker.Value : (DateTime?)null;
            }
            set
            {
                if (value.HasValue)
                {
                    dateTimePicker.Checked = true;
                    dateTimePicker.Value = value.Value;
                }
                else
                {
                    dateTimePicker.Checked = false;
                }
            }
        }
    }
}
