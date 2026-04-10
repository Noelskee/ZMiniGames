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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void guna2BtnCreateAcc_Click(object sender, EventArgs e)
        {
             string username = guna2TxtUsername.Text;
            string password = guna2txtPass.Text;
            string confirmPassword = guna2txtConfirmPass.Text;

            // Validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("All fields are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (UserManagement.RegisteredUsers.Any(u => u.Username == username))
            {
                MessageBox.Show("Username already exists. Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Register user
            UserManagement.RegisteredUsers.Add(new SignupCreateAcc(username, password));
            MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Login l = new Login();
            this.Hide();
            l.Show();
            
        }

        private void btnShowPass_Click(object sender, EventArgs e)
        {
            if (guna2txtPass.PasswordChar == '*')
            {
                btnHidePass.BringToFront();
                guna2txtPass.PasswordChar = '\0';
            }
        }

        private void btnHidePass_Click(object sender, EventArgs e)
        {
            if (guna2txtPass.PasswordChar == '\0')
            {
                btnShowPass.BringToFront();
                guna2txtPass.PasswordChar = '*';
            }
        }

        private void btnHidePass1_Click(object sender, EventArgs e)
        {
            if (guna2txtConfirmPass.PasswordChar == '\0')
            {
                btnShowPass1.BringToFront();
                guna2txtConfirmPass.PasswordChar = '*';
            }
        }

        private void btnShowPass1_Click(object sender, EventArgs e)
        {
            if (guna2txtConfirmPass.PasswordChar == '*')
            {
                btnHidePass1.BringToFront();
                guna2txtConfirmPass.PasswordChar = '\0';
            }
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {
            guna2TxtUsername.Focus();
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
            guna2txtPass.Focus();
        }

        private void lblConfirmPass_Click(object sender, EventArgs e)
        {
            guna2txtConfirmPass.Focus();
        }

        private void guna2TxtUsername_Enter(object sender, EventArgs e)
        {
            if (lblUsername.Visible)
            {
                lblUsername.Visible = false;
            }
        }

        private void guna2TxtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(guna2TxtUsername.Text))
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

        private void guna2txtConfirmPass_Enter(object sender, EventArgs e)
        {
            if (lblConfirmPass.Visible)
            {
                lblConfirmPass.Visible = false;
            }
        }

        private void guna2txtConfirmPass_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(guna2txtConfirmPass.Text))
            {
                lblConfirmPass.Visible = true;
            }
        }
    }
}
