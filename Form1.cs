using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZMiniGames
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        

        // It display an Account to signup and copy the username to ZMiniGames Website
        private void guna2BtnLogin_Click(object sender, EventArgs e)
        {
            string _UN = guna2txtUsername.Text;
            string _P = guna2txtPass.Text;

            // Validation
            if (string.IsNullOrEmpty(_UN) || string.IsNullOrEmpty(_P))
            {
                MessageBox.Show("Both fields are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if the user exists
            var user = UserManagement.RegisteredUsers.FirstOrDefault(u => u.Username == _UN);

            if (user == null)
            {
                MessageBox.Show("Username does not exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (user.Password == _P)
            {
                MessageBox.Show($"Login Successful! Welcome, {_UN}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MiniGames mg = new MiniGames
                {
                    Username = _UN
                };
                this.Hide();
                mg.Show();

            }
            else
            {
                MessageBox.Show("Incorrect password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //To show Password while clicking the show and hide Button
        private void btnHidePass_Click(object sender, EventArgs e)
        {
            if (guna2txtPass.PasswordChar == '\0')
            {
                btnShowPass.BringToFront();
                guna2txtPass.PasswordChar = '*';
            }
        }

        private void btnShowPass_Click(object sender, EventArgs e)
        {
            if (guna2txtPass.PasswordChar == '*')
            {
                btnHidePass.BringToFront();
                guna2txtPass.PasswordChar = '\0';
            }
        }

        //If the user don't have an Account It direct to signup.cs and create your account and confirmed and direct back to login Form
        private void linklblCreateAcc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Signup su = new Signup();
            this.Hide();
            su.Show();
        }

        private void guna2txtUsername_Enter(object sender, EventArgs e)
        {
            if (lblUsername.Visible)
            {
                lblUsername.Visible = false;
            }
        }

        private void guna2txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(guna2txtUsername.Text))
            {
                lblUsername.Visible = true;
            }
        }

        private void guna2txtPass_Enter(object sender, EventArgs e)
        {
            if (lblPassword.Visible)
            {
                lblPassword.Visible = false;
            }
        }

        private void guna2txtPass_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(guna2txtPass.Text))
            {
                lblPassword.Visible = true;
            }
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {
            guna2txtUsername.Focus();
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
            guna2txtPass.Focus();
        }
    }
}
