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
    public partial class MainMenu : Form
    {
        public string Username { get; internal set; }

        public MainMenu()
        {
            InitializeComponent();
        }

        private void guna2BtnLanGame_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConnectionForm connectionForm = new ConnectionForm();
            connectionForm.ShowDialog();
        }

        private void guna2BtnSingleGame_Click(object sender, EventArgs e)
        {

            InGameForm igf = new InGameForm(true, false)
            {
                Username = this.Username
            };
            this.Hide();
            igf.ShowDialog();


        }

        private void MainMenu_Load(object sender, EventArgs e)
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
