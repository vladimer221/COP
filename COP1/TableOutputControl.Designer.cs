using System.Windows.Forms;

namespace COP1
{
    partial class TableOutputControl
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridView;  // Это поле остается только в Designer.cs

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
            this.dataGridView = new System.Windows.Forms.DataGridView();  // Инициализация компонента DataGridView
            this.SuspendLayout();

            // dataGridView
            this.dataGridView.Location = new System.Drawing.Point(10, 10);  // Позиция DataGridView
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.Size = new System.Drawing.Size(240, 150);  // Размер DataGridView
            this.dataGridView.TabIndex = 0;

            // TableOutputControl
            this.Controls.Add(this.dataGridView);  // Добавляем DataGridView в UserControl
            this.Name = "TableOutputControl";
            this.Size = new System.Drawing.Size(260, 180);  // Размер UserControl
            this.ResumeLayout(false);
        }
    }
}
