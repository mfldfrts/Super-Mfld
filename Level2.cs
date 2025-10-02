using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static SuperMario.MainMenu.DataManager;
using static SuperMario.SuperMfld;

namespace SuperMario
{
    public partial class Level2 : Form
    {
        private int score;
        private int lives;
        Point initialPanelPosition, initialCharPosition;
        int coins = 0, level = 2, groundbase;
        int speed = 8, upspeed = 0;
        int upforce = 30, gravity = 5;
        bool right, left, up;

        List<PictureBox> coinsbag = new List<PictureBox>();
        List<PictureBox> platforms = new List<PictureBox>();
        List<PictureBox> enemies = new List<PictureBox>();
        List<PictureBox> flowers = new List<PictureBox>();

        Image idleMfld;
        Image walkLeftMfld;
        Image walkRightMfld;
        Image jumpingMfld;

        public Level2(int totalScore, int totalLives)
        {
            InitializeComponent();

            initialPanelPosition = panel1.Location;
            initialCharPosition = mfld.Location;

            score = totalScore; //valores do nível anterior
            lives = totalLives;

            idleMfld = Properties.Resources.side;
            walkRightMfld = Properties.Resources.walk;
            walkLeftMfld = Properties.Resources.walkleft;
            jumpingMfld = Properties.Resources.jump;

            mfld.Image = idleMfld;

            groundbase = pb_ground.Top - mfld.Height;

            coinsbag.AddRange(new List<PictureBox> { coin0, coin1, coin2, coin3, coin4, coin5, coin6, coin7, coin8, coin9, coin10, coin11, coin12, coin13, coin14, coin15 });
            platforms.AddRange(new List<PictureBox> { platform0, platform1, platform2, pipe0, platform3, pipe1, pipe2, pipe3, pipe4, pipe5 });
            enemies.AddRange(new List<PictureBox> { enemy0, enemy1, enemy2, enemy3, enemy4 });
            flowers.AddRange(new List<PictureBox> { flower0, flower1, flower2, flower3, flower4, flower5, flower6, flower7, flower8, flower9, flower10, flower11, flower12 });
        }

        private void Game_Timer_Tick(object sender, EventArgs e)
        {
            lbl_score.Text = "Score: " + score;
            lbl_coins.Text = coins.ToString();
            lbl_lives.Text = "x" + lives;

            foreach (PictureBox enemy in enemies.ToList())
            {
                if (mfld.Bounds.IntersectsWith(enemy.Bounds))
                {
                    if (IsAboveEnemy(enemy))
                    {
                        enemy.Visible = false;
                        enemies.Remove(enemy);
                        score += 50;
                        up = true;
                        upspeed = upforce / 2;
                    }
                    else
                    {
                        CharacterDies();
                        return;
                    }
                }
            }

            foreach (PictureBox flower in flowers.ToList())
            {
                if (mfld.Bounds.IntersectsWith(flower.Bounds))
                {
                    CharacterDies();
                    return;
                }
            }
            if (left && !CollisionWithPlatformSide("left"))
            {
                mfld.Left -= speed;
                mfld.Image = walkLeftMfld;
            }

            if (right && !CollisionWithPlatformSide("right"))
            {
                mfld.Left += speed;
                mfld.Image = walkRightMfld;
            }

            if (up)
            {
                mfld.Top -= upspeed;
                upspeed -= gravity;

                if (CollisionWithPlatformBottom())
                {
                    upspeed = 0;
                    up = false;
                }

                if (upspeed <= 0)
                {
                    up = false;
                }
            }
            else
            {
                mfld.Top += gravity;
                if (onPlatform() || mfld.Top >= groundbase)
                {
                    mfld.Top = onPlatform() ? mfld.Top : groundbase;
                    upspeed = 0;
                }
            }

            PanelScroll();
            ComerMoedas();

            if (mfld.Bounds.IntersectsWith(pb_pizza.Bounds))
            {
                FinalizarNivel();
            }
        }

        private void FinalizarNivel()
        {
            Game_Timer.Stop();
            pn_complete.Visible = true;
        }

        private bool IsAboveEnemy(PictureBox enemy)
        {
            return mfld.Bottom <= enemy.Top + gravity && !up;
        }

        private void CharacterDies()
        {
            if (lives <= 0)
            {
                pnl_gameover.Visible = true;
            }
            else
            {
                lives -= 1;
                mfld.Location = initialCharPosition;
                score -= 50;
                panel1.Location = initialPanelPosition;
            }
        }

        private bool CollisionWithPlatformSide(string direcao)
        {
            foreach (PictureBox platform in platforms)
            {
                if (direcao == "left" && mfld.Left <= platform.Right && mfld.Right > platform.Left && mfld.Bottom > platform.Top && mfld.Top < platform.Bottom)
                {
                    mfld.Left = platform.Right;
                    return true;
                }

                if (direcao == "right" && mfld.Right >= platform.Left && mfld.Left < platform.Right && mfld.Bottom > platform.Top && mfld.Top < platform.Bottom)
                {
                    mfld.Left = platform.Left - mfld.Width;
                    return true;
                }
            }
            return false;
        }

        private bool CollisionWithPlatformBottom()
        {
            foreach (PictureBox platform in platforms)
            {
                if (mfld.Top <= platform.Bottom && mfld.Bottom > platform.Top && mfld.Left + mfld.Width > platform.Left && mfld.Left < platform.Right)
                {
                    mfld.Top = platform.Bottom;
                    return true;
                }
            }
            return false;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            DateTime saveDate = DateTime.Now;
            var gameSave = new SavedGames
            {
                Date = saveDate,
                Level = level,
                Score = score
            };
            MainMenu.DataManager.SaveGame(gameSave);

            MessageBox.Show("Game Saved!", "Game Saved!", MessageBoxButtons.OK);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mainMenuForm = new MainMenu();
            mainMenuForm.ShowDialog();
            this.Close();
        }

        private void btn_return_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mainMenuForm = new MainMenu();
            mainMenuForm.ShowDialog();
            this.Close();
        }

        private void PanelScroll()
        {
            int center = this.ClientSize.Width / 2;

            if (mfld.Left > center && mfld.Left < panel1.Width - center)
            {
                panel1.Left = -mfld.Left + center;
            }
        }

        private void Level2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                right = true;
            }

            if (e.KeyCode == Keys.Left)
            {
                left = true;
            }

            if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
                && (mfld.Top >= groundbase || onPlatform()))
            {
                up = true;
                upspeed = upforce;
                mfld.Image = jumpingMfld;
            }
        }

        private bool onPlatform()
        {
            foreach (PictureBox platform in platforms)
            {
                if (mfld.Bottom <= platform.Top + gravity &&
                    mfld.Bottom >= platform.Top - gravity &&
                    mfld.Left + mfld.Width > platform.Left &&
                    mfld.Left < platform.Right)
                {
                    mfld.Top = platform.Top - mfld.Height;
                    return true;
                }
            }
            return false;
        }

        private void ComerMoedas()
        {
            foreach (var coin in coinsbag.ToList())
            {
                if (mfld.Bounds.IntersectsWith(coin.Bounds))
                {
                    coin.Visible = false;
                    coinsbag.Remove(coin);
                    score += 10;
                    coins += 1;
                }
            }
        }

        private void Level2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                left = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                right = false;
            }
            if (!left && !right && !up)
            {
                mfld.Image = idleMfld;
            }
        }

    }
}
