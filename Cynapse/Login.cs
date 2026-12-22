using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class Login : Form
    {
        bool passwordVisible = false;

        public Login()
        {
            InitializeComponent();
<<<<<<< Updated upstream

            txtPassword.IconRightClick += txtPassword_IconRightClick;
            txtUsername.KeyDown += Input_KeyDown;
            txtPassword.KeyDown += Input_KeyDown;
            Shown += Login_Shown;
        }

        private void Login_Shown(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void txtPassword_IconRightClick(object sender, EventArgs e)
        {
            if (passwordVisible == true)
            {
                passwordVisible = false;
                txtPassword.UseSystemPasswordChar = true;
            }
            else
            {
                passwordVisible = true;
                txtPassword.UseSystemPasswordChar = false;
            }
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin_Click(this, EventArgs.Empty);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "")
            {
                MessageBox.Show("Please enter your username.", "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Please enter your password.", "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

<<<<<<< Updated upstream
            // Connect to database and check username + password
            // Table: UserTbl   Columns: 0 = UserId, 1 = Name, 3 = Password, 5 = IsActive
            try
            {
                SqlConnection sqlcon = new SqlConnection(@"Data Source=SAMI-TUF\SAMISSERVER;Initial Catalog=CynapseDB;Integrated Security=True");
                sqlcon.Open();

                SqlCommand sqlcom = new SqlCommand("SELECT * FROM UserTbl", sqlcon);
                SqlDataAdapter sda = new SqlDataAdapter(sqlcom);
                DataSet ds = new DataSet();
                sda.Fill(ds);
                sqlcon.Close();

                bool validUser = false;
                string loginName = username.ToLower();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string dbUserId = ds.Tables[0].Rows[i][0].ToString().ToLower();
                    string dbUserName = ds.Tables[0].Rows[i][1].ToString().ToLower();
                    string dbPassword = ds.Tables[0].Rows[i][3].ToString();
                    string dbIsActive = ds.Tables[0].Rows[i][5].ToString();

                    if ((loginName == dbUserId || loginName == dbUserName) && password == dbPassword && dbIsActive == "True")
                    {
                        validUser = true;
                    }
                }

                if (validUser == true)
                {
                    MessageBox.Show("Valid User", "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    pos posForm = new pos();
                    posForm.Show();
                }
                else
                {
                    MessageBox.Show("Invalid User", "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed.\n" + ex.Message, "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
=======
            MessageBox.Show("Signed in as '" + username + "'", "Cynapse", MessageBoxButtons.OK, MessageBoxIcon.Information);
/*
            this.Hide();
            pos posForm = new pos();
            posForm.Show();*/
=======
>>>>>>> Stashed changes
>>>>>>> Stashed changes
        }
    }
}
