using Microsoft.Data.SqlClient;

namespace students
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cs = @"Data Source=(localdb)\MSSQLLOCALDB;Initial Catalog=StudentsDb;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@u", textBox3.Text);
                    cmd.Parameters.AddWithValue("@p", textBox2.Text);

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        Form2 f = new Form2();
                        this.Hide();
                        f.ShowDialog();
                        this.Show();
                    }
                    else
                        MessageBox.Show("Wrong");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
