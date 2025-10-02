using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static SuperMario.SuperMfld;
using static SuperMario.MainMenu.DataManager;

namespace SuperMario
{
    public partial class MainMenu : Form
    {
        SuperMfld Game = new SuperMfld();
        Saves Saves = new Saves();
        private Label[] MenuInicial, MenuSair;
        private int selecao = 0, sair = 1;
        private Timer timer, credits;

        public MainMenu()
        {
            InitializeComponent();

            //arrays com as opções do menu
            MenuInicial = new Label[] { lbl_newgame, lbl_loadgame, lbl_exit };
            MenuSair = new Label[] { lbl_yes, lbl_no };

            AtualizarSelecao();

            this.KeyPreview = true;
            this.KeyDown += MainMenu_KeyDown;

            //timer para teclas funcionarem bem
            timer = new Timer();
            timer.Interval = 100;
            timer.Tick += (s, e) => { timer.Stop(); };

            //timer para a imagem de créditos
            credits = new Timer();
            credits.Interval = 2000;
            credits.Tick += Creditst_Tick;
            credits.Start();
        }

        private void MainMenu_KeyDown(object sender, KeyEventArgs e)
        {
            //a seleção do menu estava a saltar opções, pelo que tive de colocar um temporizador
            //que desativa as setas a cada clique, de modo a não saltar uma das opções
            if (timer.Enabled)
            {
                return;
            }
            timer.Start();

            //quando o menu Exit está ativado
            if (gb_exitconf.Visible)
            {
                if (e.KeyCode == Keys.Escape) //se o user carregar esc, fecha o menu de saída
                {
                    gb_exitconf.Visible = false;
                }

                if (e.KeyCode == Keys.Left)
                {
                    sair = (sair - 1 + MenuSair.Length) % MenuSair.Length;
                    AtualizarSelecao2();
                }
                else if (e.KeyCode == Keys.Right)
                {
                    sair = (sair + 1) % MenuSair.Length;
                    AtualizarSelecao2();
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    if (sair == 0)
                    {
                        this.Close();
                    }
                    else if (sair == 1)
                    {
                        gb_exitconf.Visible = false;
                    }
                }
                return;
            }

            //menu principal
            if (e.KeyCode == Keys.Up)
            {
                selecao = (selecao - 1 + (MenuInicial.Length)) % (MenuInicial.Length);
                AtualizarSelecao();
            }
            else if (e.KeyCode == Keys.Down)
            {
                selecao = (selecao + 1) % (MenuInicial.Length);
                AtualizarSelecao();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                SelecionarItem();
            }
        }

        private void AtualizarSelecao() //seleção do menu principal
        {
            for (int i=0; i < MenuInicial.Length; i++)
            {
                if (i == selecao)
                {
                    //lbl selecionada
                    MenuInicial[i].Text = "> " + MenuInicial[i].Text.TrimStart('>', ' ');
                    MenuInicial[i].ForeColor = Color.White;
                    MenuInicial[i].BackColor = Color.Red;                    
                }
                else
                {
                    //outras lbls
                    MenuInicial[i].Text = MenuInicial[i].Text.TrimStart('>', ' ');
                    MenuInicial[i].ForeColor = Color.Black;
                    MenuInicial[i].BackColor = SystemColors.Control;
                }
            }
            
        }

        private void AtualizarSelecao2() //seleção do menu de saída
        {
            for (int i = 0; i < MenuSair.Length; i++)
            {
                if (i == sair)
                {
                    //lbl selecionada
                    MenuSair[i].ForeColor = Color.White;
                    MenuSair[i].BackColor = Color.Red;
                }
                else
                {
                    //outras lbls
                    MenuSair[i].ForeColor = Color.Black;
                    MenuSair[i].BackColor = SystemColors.Control;
                }
            }

        }

        private void Creditst_Tick(object sender, EventArgs e)
        {
            //fim de passar a imagem de créditos
            credits.Stop();
            pb_credits.Visible = false;
        }

        private void SelecionarItem()
        {
            switch (selecao)
            {
                case 0: //New Game
                    var gameForm = new SuperMfld();
                    Game.Show();
                    break;

                case 1: //Load Game
                    var savedGames = DataManager.LoadData();
                    Saves.Show();
                    break;

                case 2: //Exit Game - feito
                    SairJogo();
                    break;
            }
        }

        private void SairJogo()
        {
            //menu de sair
            gb_exitconf.Visible = true;
            gb_exitconf.BringToFront();
            sair = 1;
            AtualizarSelecao2();
        }




        //********************** gestão de dados do jogo *****************************
        public static class DataManager
        {
            //ficheiros para guardar os jogos que o user quer salvar, e os scores
            private static string savesPath = "savedGames.txt";

            public class GameData
            {
                public List<SavedGames> Saves { get; set; } = new List<SavedGames>();
            }

            public static List<SavedGames> LoadData()
            {              

                var savedGames = new List<SavedGames>();
                if (File.Exists(savesPath))
                {
                    foreach (var linha in File.ReadLines(savesPath))
                    {
                        var partes = linha.Split('|');
                        savedGames.Add(new SavedGames
                        {
                            Date = DateTime.Parse(partes[0]),
                            Level = int.Parse(partes[1]),
                            Score = int.Parse(partes[2])
                        });
                    }
                }
                return savedGames;
            }

            public static void SaveGame(SavedGames game)
            {
                var savedGames = LoadData();

                if (savedGames.Count >= 3)
                {
                    savedGames.RemoveAt(0);
                }

                savedGames.Add(game);
                WriteSave(savedGames);
            }

            public static void WriteSave(List<SavedGames> savedGames)
            {
                var linha = savedGames.Select(game => $"{game.Date}|{game.Level}|{game.Score}");
                File.WriteAllLines(savesPath, linha);
            }

            public class SavedGames
            {
                public void new_save(DateTime g_date, int g_level, int g_score)
                {
                    Date = g_date;
                    Level = g_level;
                    Score = g_score;
                }
                public DateTime Date { get; set; }
                public int Level { get; set; }
                public int Score { get; set; }

            }
        }
    }
}
