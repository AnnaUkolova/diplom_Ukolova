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
    public partial class Form2 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Правильное питание;Integrated Security=True";
        //public static bool IsAdmin = false;
        //public static string UserRole = "";
        //public static string UserEmail = "";
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            string password = textBox2.Text;
            string role;  

            if (password == "admin123")
            {
                role = "Администратор";
                Form1.IsAdmin = true;
            }
            else
            {
                role = "Пользователь";
                Form1.IsAdmin = false;
            }

            Form1.UserRole = role;
            Form1.UserEmail = email;


            using (SqlConnection con = new SqlConnection(SQL))
            {
                con.Open();
                SqlCommand com = new SqlCommand("Авторизация", con);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Почта", email);
                com.Parameters.AddWithValue("@Пароль", password);
                com.Parameters.AddWithValue("@Роль", role);
                SqlParameter isAuthenticatedParam = new SqlParameter("@IsAuthenticated", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                com.Parameters.Add(isAuthenticatedParam);
                com.ExecuteNonQuery();
                bool isAuthenticated = (bool)isAuthenticatedParam.Value;

                if (isAuthenticated)

                {

                    MessageBox.Show("Успешная авторизация!");
                    this.Hide();
                    Form3 form = new Form3();
                    form.Show();
                }
                else
                {
                    MessageBox.Show("Неверная почта или пароль!");

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();
                }
            }


        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }

       
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

       
    }
}

