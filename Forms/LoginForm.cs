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

namespace EsemkaMart
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            Connection.conn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Employee WHERE Email=@email",
                Connection.conn
            );

            cmd.Parameters.AddWithValue("@email", tbEmail.Text);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string password = reader["Password"].ToString();

                if (password == tbPass.Text)
                {
                    MainForm frm = new MainForm();

                    frm.Show();
                    this.Hide();
                }
                else
                {
                    lblError.Text = "Incorrect Password";
                }
            }
            else
            {
                lblError.Text = "Username not found";
            }

            Connection.conn.Close();

        }
    }
}
