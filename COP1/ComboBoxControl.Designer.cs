namespace COP1
{
    partial class ComboBoxControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBox;  // Это поле остается только в Designer.cs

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
            this.comboBox = new System.Windows.Forms.ComboBox();  // Инициализация компонента ComboBox
            this.SuspendLayout();

            // comboBox
            this.comboBox.FormattingEnabled = true;
            this.comboBox.Location = new System.Drawing.Point(10, 10);  // Позиция ComboBox
            this.comboBox.Name = "comboBox";
            this.comboBox.Size = new System.Drawing.Size(121, 21);  // Размер ComboBox
            this.comboBox.TabIndex = 0;

            // ComboBoxControl
            this.Controls.Add(this.comboBox);  // Добавляем ComboBox в UserControl
            this.Name = "ComboBoxControl";
            this.Size = new System.Drawing.Size(150, 40);  // Размер UserControl
            this.ResumeLayout(false);
        }
    }
}
