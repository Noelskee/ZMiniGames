using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Windows.Forms;

namespace ZMiniGames
{
    public partial class Gameplay : Form
    {
        public string Username { get; set; }
        private int ballSpeedX = 9;
        private int ballSpeedY = 9;
        private int score = 0;
        private int countdownTimer = 5;
        private bool gameStarted = false;
        private Point mouseLocation;
        public Gameplay()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Essential for smooth animation
            InitializeGame();
        }

        private void InitializeGame()
        {
            countdownTimer = 5;
            lblCountdown.Text = countdownTimer.ToString();
            gameStarted = false; // Reset game state
            // Reset block visibility (important for restarts)
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "Blocks")
                {
                    x.Visible = true;
                }
            }
            player.Location = new Point(390, 523);
            ball.Location = new Point(439, 487);
            score = 0;
            lbl_score.Text = "Score : 0";
            lblHighScore.Text = "HighScore : 0";// Update score label
            timer1.Enabled = true;
            countdownTimer1.Enabled = true;
            Gameover_lbl.Visible = false;
            Gamewin_lbl.Visible = false;
            lblOver.Visible = false;
            lblwin.Visible = false;

          



            //These are your original block locations. You can keep them here or in the designer
            RedBlock1.Location = new Point(61, 95);
            RedBlock2.Location = new Point(61, 146);
            RedBlock3.Location = new Point(61, 199);
            RedBlock4.Location = new Point(61, 248);
            RedBlock5.Location = new Point(61, 298);
            OrangeBlock1.Location = new Point(159, 95);
            OrangeBlock2.Location = new Point(159, 146);
            OrangeBlock3.Location = new Point(159, 199);
            OrangeBlock4.Location = new Point(159, 248);
            OrangeBlock5.Location = new Point(159, 298);
            YellowBlock1.Location = new Point(258, 95);
            YellowBlock2.Location = new Point(258, 146);
            YellowBlock3.Location = new Point(258, 199);
            YellowBlock4.Location = new Point(258, 248);
            YellowBlock5.Location = new Point(258, 298);
            GreenBlock1.Location = new Point(357, 95);
            GreenBlock2.Location = new Point(357, 146);
            GreenBlock3.Location = new Point(357, 199);
            GreenBlock4.Location = new Point(357, 248);
            GreenBlock5.Location = new Point(357, 298);
            BlueBlock1.Location = new Point(461, 95);
            BlueBlock2.Location = new Point(461, 146);
            BlueBlock3.Location = new Point(461, 199);
            BlueBlock4.Location = new Point(461, 248);
            BlueBlock5.Location = new Point(461, 298);
            PurpleBlock1.Location = new Point(563, 95);
            PurpleBlock2.Location = new Point(563, 146);
            PurpleBlock3.Location = new Point(563, 199);
            PurpleBlock4.Location = new Point(563, 248);
            PurpleBlock5.Location = new Point(563, 298);
            PinkBlock1.Location = new Point(663, 95);
            PinkBlock2.Location = new Point(663, 146);
            PinkBlock3.Location = new Point(663, 199);
            PinkBlock4.Location = new Point(663, 248);
            PinkBlock5.Location = new Point(663, 298);
            CyanBlock1.Location = new Point(760, 95);
            CyanBlock2.Location = new Point(760, 146);
            CyanBlock3.Location = new Point(760, 199);
            CyanBlock4.Location = new Point(760, 246);
            CyanBlock5.Location = new Point(760, 298);
        }

        private void Game_over()
        {
            if (ball.Top + ball.Height > ClientSize.Height)
            {
                timer1.Stop();
                Gameover_lbl.Show();
                lblOver.Show();
            }
        }

        private void Get_Score()
        {
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "Blocks" && x.Visible) // Check visibility
                {
                    if (ball.Bounds.IntersectsWith(x.Bounds))
                    {
                        x.Visible = false; // Hide the block
                        ballSpeedY = -ballSpeedY; // Reverse vertical direction
                        switch ((string)x.Name)
                        {
                            case "RedBlock1":
                            case "RedBlock2":
                            case "RedBlock3":
                            case "RedBlock4":
                            case "RedBlock5":
                                score += 25;
                                break;
                            case "OrangeBlock1":
                            case "OrangeBlock2":
                            case "OrangeBlock3":
                            case "OrangeBlock4":
                            case "OrangeBlock5":
                                score += 50;
                                break;
                            case "YellowBlock1":
                            case "YellowBlock2":
                            case "YellowBlock3":
                            case "YellowBlock4":
                            case "YellowBlock5":
                                score += 75;
                                break;
                            case "GreenBlock1":
                            case "GreenBlock2":
                            case "GreenBlock3":
                            case "GreenBlock4":
                            case "GreenBlock5":
                                score += 100;
                                break;
                            case "BlueBlock1":
                            case "BlueBlock2":
                            case "BlueBlock3":
                            case "BlueBlock4":
                            case "BlueBlock5":
                                score += 125;
                                break;
                            case "PurpleBlock1":
                            case "PurpleBlock2":
                            case "PurpleBlock3":
                            case "PurpleBlock4":
                            case "PurpleBlock5":
                                score += 150;
                                break;
                            case "PinkBlock1":
                            case "PinkBlock2":
                            case "PinkBlock3":
                            case "PinkBlock4":
                            case "PinkBlock5":
                                score += 175;
                                break;
                            case "CyanBlock1":
                            case "CyanBlock2":
                            case "CyanBlock3":
                            case "CyanBlock4":
                            case "CyanBlock5":
                                score += 200;
                                break;
                        }


                        lbl_score.Text = "Score : " +  score ;
                        lblHighScore.Text = "HighScore : " + score;

                        
                        
                    }
                }
            }
        }

        private void Ball_Movement()
        {
            if (!gameStarted) return;
            ball.Left += ballSpeedX;
            ball.Top += ballSpeedY;

            if (ball.Left + ball.Width > ClientSize.Width || ball.Left < 0)
            {
                ballSpeedX = -ballSpeedX;
            }

            if (ball.Top < 0 || ball.Bounds.IntersectsWith(player.Bounds))
            {
                ballSpeedY = -ballSpeedY;
            }
        }

        private void Gameplay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                HomePage hp = new HomePage
                {
                    Username = this.Username
                };
                this.Hide();
                hp.Show();
            }
            if (e.KeyCode == Keys.Enter)
            {
                InitializeGame(); // Call the initialization function
            }
        }

        private void Gameplay_MouseMove(object sender, MouseEventArgs e)
        {
            // Ensure mouse stays within form boundaries
            mouseLocation.X = Math.Max(0, Math.Min(e.X, ClientSize.Width - player.Width)); // Clamp X
            mouseLocation.Y = player.Location.Y; // Keep Y same as player (horizontal movement)

            player.Location = mouseLocation;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
                Ball_Movement();
                Get_Score();
                Game_over();
                
            
            if (score == 4500)
            {
                lblwin.Show();
                Gamewin_lbl.Show();
                timer1.Stop();
            }
        }

        private void countdownTimer1_Tick(object sender, EventArgs e)
        {
            if (countdownTimer > 0)
            {
                lblCountdown.Text = countdownTimer.ToString(); // Display the countdown number
                lblCountdown.Font = new Font(lblCountdown.Font.FontFamily, lblCountdown.Font.Size + 2, FontStyle.Bold); // Increase font size dynamically
                countdownTimer--;

                // Adjust the interval dynamically to slow down the countdown
                countdownTimer1.Interval = 500 + (5 - countdownTimer) * 200;
            }
            else
            {
                lblCountdown.Text = "GO!";
                lblCountdown.Font = new Font(lblCountdown.Font.FontFamily, lblCountdown.Font.Size, FontStyle.Bold); // Keep it bold for "GO!"

                // Reset timer interval to standard 1-second delay after "GO!"
                countdownTimer1.Interval = 1000;

                // Start the game after "GO!"
                countdownTimer1.Enabled = false; // Stop the countdown timer
                gameStarted = true; // Allow the game to start
                timer1.Enabled = true; // Start the main game timer

                // Hide the "GO!" message after a short delay
                Task.Delay(1000).ContinueWith(_ =>
                {
                    if (lblCountdown.InvokeRequired)
                    {
                        lblCountdown.Invoke(new Action(() => lblCountdown.Text = string.Empty));
                    }
                    else
                    {
                        lblCountdown.Text = string.Empty;
                    }
                });
            }
        }

        private void RedBlock3_Click(object sender, EventArgs e)
        {

        }
    }
}
