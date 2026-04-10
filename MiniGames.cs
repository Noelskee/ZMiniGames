using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZMiniGames.Forms;

namespace ZMiniGames
{
    public partial class MiniGames : Form
    {
        public MiniGames()
        {
            InitializeComponent();
        }

        public string Username { get; set; }

        private void guna2Btnpac_Click(object sender, EventArgs e)
        {
            frmMain fm = new frmMain
            {
                Username = Username
            };
            this.Hide();
            fm.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

       

        private void label2_Click(object sender, EventArgs e)
        {

        }

       
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

       

        private void guna2btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (dialog == DialogResult.Yes)
            {
                MessageBox.Show("Thank you for Playing ZMiniGames!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Login l = new Login();
                l.Show();
                this.Hide();
            }
            else
            {
                return;
            }
        }

      

      

       

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2BtnBrickBreaker_Click(object sender, EventArgs e)
        {
            HomePage hp = new HomePage
            {
                Username = Username
            };
            this.Hide();
            hp.Show();
        }

        private void guna2BtnChess_Click(object sender, EventArgs e)
        {
            MainMenu mm = new MainMenu
            {
                Username = Username
            };
            this.Hide();
            mm.Show();
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            About a = new About
            {
                Username = Username
            };
            this.Hide();
            a.Show();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void MiniGames_Load(object sender, EventArgs e)
        {
            lblName.Text = $"{Username}";
        }

        private void guna2BtnTetris_Click(object sender, EventArgs e)
        {
            MainWindow mw = new MainWindow
            {
                Username = Username
            };
            this.Hide();
            mw.Show();
        }

        private void guna2BtnTicTacToe_Click(object sender, EventArgs e)
        {
            TicTacToeGame tttg = new TicTacToeGame
            {
                Username = Username
            };
            this.Hide();
            tttg.Show();
        }

        private void guna2BtnBrickBreaker_MouseEnter(object sender, EventArgs e)
        {
            guna2BtnBrickBreaker.Text = "Brick Breaker : ZMinigames";
        }

        private void guna2BtnBrickBreaker_MouseLeave(object sender, EventArgs e)
        {
            guna2BtnBrickBreaker.Text = "";
        }

        private void guna2Btnpac_MouseEnter(object sender, EventArgs e)
        {
            guna2Btnpac.Text = "Pacman : ZMinigames";
        }

        private void guna2Btnpac_MouseLeave(object sender, EventArgs e)
        {
            guna2Btnpac.Text = "";
        }

        private void guna2BtnChess_MouseEnter(object sender, EventArgs e)
        {
            guna2BtnChess.Text = "Chess : ZMinigames";
        }

        private void guna2BtnChess_MouseLeave(object sender, EventArgs e)
        {
            guna2BtnChess.Text = "";
        }

        private void guna2BtnTicTacToe_MouseEnter(object sender, EventArgs e)
        {
            guna2BtnTicTacToe.Text = "Tic Tac Toe : ZMinigames";
        }

        private void guna2BtnTicTacToe_MouseLeave(object sender, EventArgs e)
        {
            guna2BtnTicTacToe.Text = "";
        }

        private void guna2BtnTetris_MouseEnter(object sender, EventArgs e)
        {
            guna2BtnTetris.Text = "Tetris : ZMinigames";
        }

        private void guna2BtnTetris_MouseLeave(object sender, EventArgs e)
        {
            guna2BtnTetris.Text = "";
        }
    }
}
