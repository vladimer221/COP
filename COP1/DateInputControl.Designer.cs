namespace COP1
{
    partial class DateInputControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DateTimePicker dateTimePicker;  // Это поле остается только в Designer.cs

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dateTimePicker = new System.Windows.Forms.DateTimePicker();  // Инициализация компонента DateTimePicker
            this.SuspendLayout();

            // dateTimePicker
            this.dateTimePicker.Location = new System.Drawing.Point(10, 10);  // Позиция на форме
            this.dateTimePicker.Name = "dateTimePicker";
            this.dateTimePicker.Size = new System.Drawing.Size(200, 20);  // Размер
            this.dateTimePicker.TabIndex = 0;

            // DateInputControl
            this.Controls.Add(this.dateTimePicker);  // Добавляем DateTimePicker в UserControl
            this.Name = "DateInputControl";
            this.Size = new System.Drawing.Size(220, 40);  // Размер UserControl
            this.ResumeLayout(false);
        }
    }
}
