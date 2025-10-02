using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SuperMario.MainMenu;

namespace SuperMario
{
    public partial class Saves : Form
    {
        public Saves()
        {
            InitializeComponent();

            var highScores = DataManager.LoadData();
            lb_saves.Items.Clear();

            foreach (var highScore in highScores)
            {
                lb_saves.Items.Add($"[{highScore.Date.ToShortDateString()}]: {highScore.Score} POINTS\n\n");
            }
        }
    }
}
