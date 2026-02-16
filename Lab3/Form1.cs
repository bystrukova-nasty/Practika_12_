using System;
using System.Windows.Forms;

namespace Lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Пустой метод, но он должен быть, если дизайнер на него ссылается
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверка ввода для x
            if (!double.TryParse(textBox1.Text, out double x))
            {
                MessageBox.Show("Неверный формат числа x!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка ввода для y
            if (!double.TryParse(textBox2.Text, out double y))
            {
                MessageBox.Show("Неверный формат числа y!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Вычисление выражения: 2 * (5 * x + 6 * y) / 5
            double result = 2 * (5 * x + 6 * y) / 5;

            // Вывод результата
            label4.Text = result.ToString("F2"); // F2 — два знака после запятой
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
