using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace COP1
{
    public partial class Form1 : Form
    {
        private ComboBoxControl comboBoxControl;
        private DateInputControl dateInputControl;
        private TableOutputControl tableOutputControl;
        private Button saveButton;  // Кнопка "Сохранить"

        public Form1()
        {
            InitializeComponent();

            // Инициализация контролов
            comboBoxControl = new ComboBoxControl();
            dateInputControl = new DateInputControl();
            tableOutputControl = new TableOutputControl();
            saveButton = new Button();  // Инициализация кнопки "Сохранить"

            // Настройка кнопки
            saveButton.Text = "Сохранить";
            saveButton.Location = new Point(10, 200);  // Позиция кнопки
            saveButton.Click += saveButton_Click;  // Обработчик события

            // Добавление контролов на форму
            comboBoxControl.Location = new Point(10, 10);
            dateInputControl.Location = new Point(10, 60);
            tableOutputControl.Location = new Point(10, 110);

            this.Controls.Add(comboBoxControl);
            this.Controls.Add(dateInputControl);
            this.Controls.Add(tableOutputControl);
            this.Controls.Add(saveButton);  // Добавляем кнопку на форму
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Заполнение ComboBoxControl
            comboBoxControl.SetItems(new string[] { "Item 1", "Item 2", "Item 3" });

            // Установка значения для DateInputControl
            dateInputControl.SelectedDate = DateTime.Now;

            // Заполнение TableOutputControl данными
            tableOutputControl.SetTableData(new List<object[]>
            {
                new object[] { "Row1", "Value1" },
                new object[] { "Row2", "Value2" }
            });
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            // Логика сохранения данных
            string selectedComboBoxValue = comboBoxControl.SelectedValue;
            DateTime? selectedDate = dateInputControl.SelectedDate;

            // Выводим в консоль (можно передать в файл или базу данных)
            MessageBox.Show($"Сохранено:\nComboBox: {selectedComboBoxValue}\nДата: {selectedDate?.ToString("dd.MM.yyyy") ?? "Не выбрана"}");
        }
    }
}
