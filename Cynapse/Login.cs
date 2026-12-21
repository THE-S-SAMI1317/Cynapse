using System;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class Login : Form
    {
        bool passwordVisible = false;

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

            MessageBox.Show("Signed in as '" + username + "'", "Cynapse", MessageBoxButtons.OK, MessageBoxIcon.Information);
/*
            this.Hide();
            pos posForm = new pos();
            posForm.Show();*/
        }
    }
}
