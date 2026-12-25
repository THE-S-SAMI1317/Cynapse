using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class Login : Form
    {
        bool passwordVisible = false;

      
        public static string LoggedInUserId = "";  
        public static string LoggedInUserName = ""; 
        public static string LoggedInUserRole = ""; 

        public Login()
        {
            InitializeComponent();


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


        public static void OpenDashboard(Form currentForm)
        {
            if (string.Equals(LoggedInUserRole, "Employee", StringComparison.OrdinalIgnoreCase))
            {
                FormDashboardEmployee empDashboard = new FormDashboardEmployee();
                empDashboard.Show();
            }
            else
            {
                FormDashboard dashboard = new FormDashboard();
                dashboard.Show();
            }

            currentForm.Close();
        }
        public static void LogoutToLogin(Form currentForm)
        {
            Form existingLogin = Application.OpenForms["Login"];
            if (existingLogin != null)
            {
                existingLogin.Show();
            }
            else
            {
                Login login = new Login();
                login.Show();
            }

            currentForm.Close();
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

            DataAccess da = new DataAccess();
            DataTable dt = da.ExecutQueryTable(
                "SELECT UserId, Name, Role, Password, IsActive FROM UserTbl WHERE LOWER(UserId) = @LoginName OR LOWER(Name) = @LoginName",
                new SqlParameter("@LoginName", username.ToLower()));

            bool validUser = false;
            bool inactiveMatch = false;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string dbPassword = dt.Rows[i]["Password"].ToString();
                bool isActive = Convert.ToBoolean(dt.Rows[i]["IsActive"]);

                if (password == dbPassword)
                {
                    if (isActive)
                    {
                        LoggedInUserId = dt.Rows[i]["UserId"].ToString();
                        LoggedInUserName = dt.Rows[i]["Name"].ToString();
                        LoggedInUserRole = dt.Rows[i]["Role"].ToString();
                        validUser = true;
                        break;
                    }
                    else
                    {
                        inactiveMatch = true;
                    }
                }
            }


            // Connect to database and check username + password
            // Table: UserTbl   Columns: 0 = UserId, 1 = Name, 3 = Password, 5 = IsActive
            if (validUser)
            {
                MessageBox.Show("Welcome, " + LoggedInUserName + "!", "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Clear();
                this.Hide();

                if (string.Equals(LoggedInUserRole, "Employee", StringComparison.OrdinalIgnoreCase))
                {
                    FormDashboardEmployee empDashboard = new FormDashboardEmployee();
                    empDashboard.Show();
                }
                else
                {
                    FormDashboard dashboard = new FormDashboard();
                    dashboard.Show();
                }
            }
            else if (inactiveMatch)
            {
                MessageBox.Show("Your account is currently inactive. Please contact an administrator.", "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtUsername.Focus();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Cynapse Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }
    }
}
