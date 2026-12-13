using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace students
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox4.Text, out int id) ||
    string.IsNullOrWhiteSpace(textBox3.Text) ||
    string.IsNullOrWhiteSpace(textBox1.Text) ||
    string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please fill all fields (ID must be a number)");
                return;
            }

            Student s = new Student
            {
                ID = id,
                Name = textBox3.Text,
                College = textBox1.Text,
                Major = textBox2.Text
            };

            string cs = @"Data Source=(localdb)\MSSQLLOCALDB;Initial Catalog=StudentsDb;Integrated Security=True;Trust Server Certificate=True";
            string sql = "INSERT INTO Students (ID, Name, College, Major) VALUES (@id, @name, @college, @major)";

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", s.ID);
                    cmd.Parameters.AddWithValue("@name", s.Name);
                    cmd.Parameters.AddWithValue("@college", s.College);
                    cmd.Parameters.AddWithValue("@major", s.Major);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Student added successfully");
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); textBox4.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close ();
        }
    }
}
