using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Добавляем функции в ListBox при загрузке формы
            listBox1.Items.Add("sin");
            listBox1.Items.Add("cos");
            listBox1.Items.Add("tg");

            // Устанавливаем начальные значения
            textBox1.Text = "0";
            textBox2.Text = "0";

            // Выбираем первый элемент в списке
            listBox1.SelectedIndex = 0;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void CalculateResult()
        {
            // Проверяем, что есть выбранный элемент
            if (listBox1.SelectedItem == null)
                return;

            // Получаем выбранную функцию
            string function = listBox1.SelectedItem.ToString();

            // Парсим число из TextBox
            if (double.TryParse(textBox1.Text, out double num))
            {
                double result = 0;

                // Вычисляем выбранную функцию
                switch (function)
                {
                    case "sin":
                        result = Math.Sin(num * Math.PI / 180); // переводим в радианы
                        break;
                    case "cos":
                        result = Math.Cos(num * Math.PI / 180); // переводим в радианы
                        break;
                    case "tg":
                        // Проверяем, чтобы угол не был равен 90° + k*180°
                        if (Math.Cos(num * Math.PI / 180) != 0)
                            result = Math.Tan(num * Math.PI / 180);
                        else
                        {
                            textBox2.Text = "Ошибка: тангенс не определен!";
                            return;
                        }
                        break;
                }

                // Выводим результат с округлением до 6 знаков после запятой
                textBox2.Text = Math.Round(result, 6).ToString();
            }
            else
            {
                textBox2.Text = "Ошибка: введите число!";
            }
        }
    }
}
