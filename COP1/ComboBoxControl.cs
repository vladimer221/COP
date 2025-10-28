using System;
using System.Windows.Forms;

namespace COP1
{
    public partial class ComboBoxControl : UserControl
    {
        public ComboBoxControl()
        {
            InitializeComponent();  // Вызов метода из Designer.cs для инициализации компонентов
        }

        // Публичное свойство для установки и получения выбранного значения
        public string SelectedValue
        {
            get
            {
                return comboBox.SelectedItem?.ToString() ?? string.Empty;
            }
            set
            {
                if (comboBox.Items.Contains(value))
                {
                    comboBox.SelectedItem = value;
                }
            }
        }

        // Публичное свойство для установки и получения элементов
        public void SetItems(string[] items)
        {
            comboBox.Items.Clear();
            comboBox.Items.AddRange(items);
        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Можно обновлять другие элементы управления или использовать выбранное значение
            MessageBox.Show("Вы выбрали: " + SelectedValue);
        }
    }
}
