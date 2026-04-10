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
    public partial class HomePage : Form
    {
        public string Username {  get; set; }
        public HomePage()
        {
            InitializeComponent();
        }

       

       

        private void guna2BtnABout_Click(object sender, EventArgs e)
        {

        }

        private void guna2BtnStart_Click(object sender, EventArgs e)
        {
            Gameplay GP = new Gameplay
            {
                Username = this.Username
            };
            this.Hide();
            GP.Show();
        }

        private void guna2BtnHelp_Click(object sender, EventArgs e)
        {

        }

        private void guna2BtnQuit_Click(object sender, EventArgs e)
        {
            MiniGames mg = new MiniGames
            {
                Username = this.Username
            };
            this.Hide();
            mg.Show();
        }
    }
}
