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
    public partial class Form4 : Form
    {
        static public string SQL = "Data Source=M15-I3W302;Initial Catalog=Правильное питание;Integrated Security=True";
        public Form4()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label2.Text;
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
                        com.Parameters.AddWithValue("@Название", label2.Text);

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

        private void label10_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label10.Text;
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
                        com.Parameters.AddWithValue("@Название", label10.Text);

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

        private void label3_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label3.Text;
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
                        com.Parameters.AddWithValue("@Название", label3.Text);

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

        private void label13_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label13.Text;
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
                        com.Parameters.AddWithValue("@Название", label13.Text);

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

        private void label8_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label8.Text;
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
                        com.Parameters.AddWithValue("@Название", label8.Text);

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

        private void label9_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label9.Text;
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
                        com.Parameters.AddWithValue("@Название", label9.Text);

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

        private void label11_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label11.Text;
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
                        com.Parameters.AddWithValue("@Название", label11.Text);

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

        private void label12_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label12.Text;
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
                        com.Parameters.AddWithValue("@Название", label12.Text);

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

        private void label16_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label16.Text;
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
                        com.Parameters.AddWithValue("@Название", label16.Text);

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

        private void label17_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label17.Text;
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
                        com.Parameters.AddWithValue("@Название", label17.Text);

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

        private void label18_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label18.Text;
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
                        com.Parameters.AddWithValue("@Название", label18.Text);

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

        private void label19_Click(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.IsAdmin = Form1.IsAdmin;
            frm.RecipeName = label19.Text;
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
                        com.Parameters.AddWithValue("@Название", label19.Text);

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

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
