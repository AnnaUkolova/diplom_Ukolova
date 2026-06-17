using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Правильное_питание_1
{
    public partial class Form5 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Правильное питание;Integrated Security=True";

        // Название рецепта
        public string RecipeName;

        // Проверка администратора
        public bool IsAdmin = false;
        public Form5()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.Show();
            this.Hide();
        }

     

        private void Form5_Load(object sender, EventArgs e)
        {
            // Если админ
           
            if (IsAdmin == true)
            {
                richTextBox1.ReadOnly = false;
                richTextBox2.ReadOnly = false;

                buttonSave.Visible = true;
            }
            else
            {
                // Если обычный пользователь
                richTextBox1.ReadOnly = true;
                richTextBox2.ReadOnly = true;

                buttonSave.Visible = false;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(SQL))
            {
                try
                {
                    con.Open();

                    string query = @"UPDATE Рецепты
                                     SET Ингридиенты = @Ингридиенты,
                                         Инструкция = @Инструкция
                                     WHERE Название = @Название";

                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Ингридиенты", richTextBox1.Text);

                        com.Parameters.AddWithValue("@Инструкция", richTextBox2.Text);

                        com.Parameters.AddWithValue("@Название", RecipeName);

                        com.ExecuteNonQuery();
                    }

                    MessageBox.Show("Изменения сохранены");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}
