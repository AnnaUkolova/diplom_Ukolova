using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Правильное_питание_1
{
    public partial class Form1 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Правильное питание;Integrated Security=True";
        public static bool IsAdmin = false;
        public static string UserRole = "";
        public static string UserEmail = "";
        public Form1()
        {
            InitializeComponent();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля (Почта, Пароль, Повторите пароль).",
                                "Ошибка ввода",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(textBox1.Text)) textBox1.Focus();
                else if (string.IsNullOrWhiteSpace(textBox2.Text)) textBox2.Focus();
                else if (string.IsNullOrWhiteSpace(textBox3.Text)) textBox3.Focus();
                return;
            }
            string email = textBox1.Text.Trim();
            string password = textBox2.Text;
            string confirmpassword = textBox3.Text;
            UserEmail = email;
            string role;

            if (password == "admin123")
            {
                role = "Администратор";
                IsAdmin = true;
            }
            else
            {
                role = "Пользователь";
                IsAdmin = false;
            }

            UserRole = role;
            try
            {
                var mailAddress = new MailAddress(email);
            }
            catch (FormatException)
            {
                MessageBox.Show("Введен некорректный email-адрес. Пожалуйста, проверьте формат (например, user@example.com).",
                                "Ошибка ввода email",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (password != confirmpassword)
            {
                MessageBox.Show("Пароли не совпадают!\n" +
                               "Пожалуйста, введите пароли снова.",
                               "Ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                textBox2.Clear();
                textBox3.Clear();
                textBox2.Focus();
                return;
            }
            using (SqlConnection con = new SqlConnection(SQL))
            {
                con.Open();
                SqlCommand com = new SqlCommand("Регистрация", con);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Почта", email);
                com.Parameters.AddWithValue("@Пароль", password);
                com.Parameters.AddWithValue("@Повторите_пароль", confirmpassword);
                com.Parameters.AddWithValue("@Роль", role);

                try
                {
                    com.ExecuteNonQuery();
                    MessageBox.Show("Успешная регистрация!",
                                 "Успех",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Information);

                    this.Hide();
                    Form3 d = new Form3();
                    d.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Произошла ошибка при регистрации:\n" + ex.Message,
                                   "Ошибка регистрации",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                }
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
                textBox3.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
                textBox3.UseSystemPasswordChar = true;
            }
        }
    }

   
}
