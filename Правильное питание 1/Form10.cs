using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Правильное_питание_1
{
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double height;
            double weight;
            int age;

            if (!double.TryParse(textBox1.Text, out height))
            {
                MessageBox.Show("Введите корректный рост.");
                return;
            }

            if (!double.TryParse(textBox2.Text, out weight))
            {
                MessageBox.Show("Введите корректный вес.");
                return;
            }

            if (!int.TryParse(textBox3.Text, out age))
            {
                MessageBox.Show("Введите корректный возраст.");
                return;
            }

            height /= 100;

            double bmi = weight / (height * height);

            label5.Text = bmi.ToString("0.00");

            string category;
            string advice;

            if (bmi < 18.5)
            {
                label7.Text = "Недостаточный вес";
                label12.Text =
                    "• Увеличьте калорийность питания.\n" +
                    "• Добавьте больше белка.\n" +
                    "• При необходимости обратитесь к врачу.";
            }
            else if (bmi < 25)
            {
                label7.Text = "Нормальный вес";
                label12.Text =
                    "• Поддерживайте текущий вес.\n" +
                    "• Соблюдайте сбалансированное питание.\n" +
                    "• Регулярно занимайтесь спортом.";
            }
            else if (bmi < 30)
            {
                label7.Text = "Избыточный вес";
                label12.Text =
                    "• Уменьшите калорийность рациона.\n" +
                    "• Увеличьте физическую активность.\n" +
                    "• Контролируйте размер порций.";
            }
            else
            {
                label7.Text = "Ожирение";
                label12.Text =
                    "• Обратитесь к специалисту.\n" +
                    "• Скорректируйте рацион.\n" +
                    "• Постепенно увеличивайте физическую активность.";
            }
            double calories;

            if (radioButton1.Checked)
            {
                calories = 10 * weight + 6.25 * (height * 100) - 5 * age + 5;
            }
            else
            {
                calories = 10 * weight + 6.25 * (height * 100) - 5 * age - 161;
            }

            label10.Text = calories.ToString("0") + " ккал";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            label5.Text = "0";
            label7.Text = "Нет данных";
            label10.Text = "0";
            label12.Text = "Нет";

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.Show();
            this.Hide();
        }
    }
}
