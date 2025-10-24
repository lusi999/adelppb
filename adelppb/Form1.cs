using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace adelppb
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnlogin_Click_1(object sender, EventArgs e)
        {
            SqlConnection loginConnection;
            SqlConnection loginCommand;
            SqlDataReader loginDataReader;

            string username = txtusername.Text;
            string password = txtpassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan password tidak boleh kosong!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(
                @"Data Source=MYPCPRO\SQLEXPRESS; Initial Catalog=db_LoginApp; Integrated Security=True; TrustServerCertificate=True"))
            {
                conn.Open();
                string query = "SELECT * FROM login WHERE username = @nama AND password = @password";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Home f2 = new Home();
                        f2.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah!");
                        txtusername.Clear();
                        txtpassword.Clear();
                    }
                }
            }
        }
    }
}
    
