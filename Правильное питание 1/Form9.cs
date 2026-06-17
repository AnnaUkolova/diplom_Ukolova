using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Правильное_питание_1
{
    public partial class Form9 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Правильное питание;Integrated Security=True";
       
        public Form9()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label4.Text;
            frm.Show();
            this.Hide();
            using (SqlConnection con = new SqlConnection(SQL))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Ингридиенты, Инструкция, Фото FROM Рецепты WHERE Название = @Название";

                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Название", label4.Text);

                        using (SqlDataReader Read = com.ExecuteReader())
                        {
                            if (Read.Read())
                            {
                                frm.richTextBox1.Text = Read["Ингридиенты"].ToString();
                                frm.richTextBox2.Text = Read["Инструкция"].ToString();
                                byte[] imageData = (byte[])Read["Фото"];
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    frm.pictureBox1.Image = Image.FromStream(ms);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label5.Text;
            frm.Show();
            this.Hide();
            using (SqlConnection con = new SqlConnection(SQL))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Ингридиенты, Инструкция, Фото FROM Рецепты WHERE Название = @Название";

                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Название", label5.Text);

                        using (SqlDataReader Read = com.ExecuteReader())
                        {
                            if (Read.Read())
                            {
                                frm.richTextBox1.Text = Read["Ингридиенты"].ToString();
                                frm.richTextBox2.Text = Read["Инструкция"].ToString();
                                byte[] imageData = (byte[])Read["Фото"];
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    frm.pictureBox1.Image = Image.FromStream(ms);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label6.Text;
            frm.Show();
            this.Hide();
            using (SqlConnection con = new SqlConnection(SQL))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Ингридиенты, Инструкция, Фото FROM Рецепты WHERE Название = @Название";

                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Название", label6.Text);

                        using (SqlDataReader Read = com.ExecuteReader())
                        {
                            if (Read.Read())
                            {
                                frm.richTextBox1.Text = Read["Ингридиенты"].ToString();
                                frm.richTextBox2.Text = Read["Инструкция"].ToString();
                                byte[] imageData = (byte[])Read["Фото"];
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    frm.pictureBox1.Image = Image.FromStream(ms);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label7.Text;
            frm.Show();
            this.Hide();
            using (SqlConnection con = new SqlConnection(SQL))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Ингридиенты, Инструкция, Фото FROM Рецепты WHERE Название = @Название";

                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Название", label7.Text);

                        using (SqlDataReader Read = com.ExecuteReader())
                        {
                            if (Read.Read())
                            {
                                frm.richTextBox1.Text = Read["Ингридиенты"].ToString();
                                frm.richTextBox2.Text = Read["Инструкция"].ToString();
                                byte[] imageData = (byte[])Read["Фото"];
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    frm.pictureBox1.Image = Image.FromStream(ms);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                }
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.Show();
            this.Hide();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
