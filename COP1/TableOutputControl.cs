using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace COP1
{
    public partial class TableOutputControl : UserControl
    {
        public TableOutputControl()
        {
            InitializeComponent();  // Вызов метода из Designer.cs для инициализации компонентов
        }

        public void SetTableData(List<object[]> data)
        {
            dataGridView.Rows.Clear();  // Очищаем таблицу перед добавлением новых данных

            foreach (var row in data)
            {
                dataGridView.Rows.Add(row);  // Добавляем строку в DataGridView
            }
        }
    }
}
