namespace SuperMario
{
    partial class MainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenu));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_newgame = new System.Windows.Forms.Label();
            this.lbl_loadgame = new System.Windows.Forms.Label();
            this.lbl_exit = new System.Windows.Forms.Label();
            this.gb_exitconf = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_no = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_yes = new System.Windows.Forms.Label();
            this.Timer = new System.Windows.Forms.Timer(this.components);
            this.pb_credits = new System.Windows.Forms.PictureBox();
            this.Creditst = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gb_exitconf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_credits)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SuperMario.Properties.Resources.sky1;
            this.pictureBox1.Location = new System.Drawing.Point(-318, -58);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1095, 877);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_newgame
            // 
            this.lbl_newgame.AutoSize = true;
            this.lbl_newgame.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_newgame.Location = new System.Drawing.Point(287, 231);
            this.lbl_newgame.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_newgame.Name = "lbl_newgame";
            this.lbl_newgame.Size = new System.Drawing.Size(215, 29);
            this.lbl_newgame.TabIndex = 6;
            this.lbl_newgame.Text = "NEW GAME";
            // 
            // lbl_loadgame
            // 
            this.lbl_loadgame.AutoSize = true;
            this.lbl_loadgame.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_loadgame.Location = new System.Drawing.Point(275, 298);
            this.lbl_loadgame.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_loadgame.Name = "lbl_loadgame";
            this.lbl_loadgame.Size = new System.Drawing.Size(233, 29);
            this.lbl_loadgame.TabIndex = 7;
            this.lbl_loadgame.Text = "LOAD GAME";
            // 
            // lbl_exit
            // 
            this.lbl_exit.AutoSize = true;
            this.lbl_exit.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_exit.Location = new System.Drawing.Point(338, 363);
            this.lbl_exit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_exit.Name = "lbl_exit";
            this.lbl_exit.Size = new System.Drawing.Size(106, 29);
            this.lbl_exit.TabIndex = 9;
            this.lbl_exit.Text = "EXIT";
            // 
            // gb_exitconf
            // 
            this.gb_exitconf.BackColor = System.Drawing.Color.Azure;
            this.gb_exitconf.Controls.Add(this.label1);
            this.gb_exitconf.Controls.Add(this.lbl_no);
            this.gb_exitconf.Controls.Add(this.label2);
            this.gb_exitconf.Controls.Add(this.lbl_yes);
            this.gb_exitconf.Location = new System.Drawing.Point(118, 204);
            this.gb_exitconf.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gb_exitconf.Name = "gb_exitconf";
            this.gb_exitconf.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gb_exitconf.Size = new System.Drawing.Size(542, 212);
            this.gb_exitconf.TabIndex = 13;
            this.gb_exitconf.TabStop = false;
            this.gb_exitconf.Text = "gb_exitconf";
            this.gb_exitconf.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(57, 85);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(405, 29);
            this.label1.TabIndex = 11;
            this.label1.Text = "TO EXIT THE GAME?";
            // 
            // lbl_no
            // 
            this.lbl_no.AutoSize = true;
            this.lbl_no.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_no.Location = new System.Drawing.Point(363, 146);
            this.lbl_no.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_no.Name = "lbl_no";
            this.lbl_no.Size = new System.Drawing.Size(63, 29);
            this.lbl_no.TabIndex = 15;
            this.lbl_no.Text = "NO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(18, 43);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(506, 29);
            this.label2.TabIndex = 10;
            this.label2.Text = "ARE YOU SURE YOU WANT";
            // 
            // lbl_yes
            // 
            this.lbl_yes.AutoSize = true;
            this.lbl_yes.Font = new System.Drawing.Font("Dogica Pixel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_yes.Location = new System.Drawing.Point(92, 146);
            this.lbl_yes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_yes.Name = "lbl_yes";
            this.lbl_yes.Size = new System.Drawing.Size(88, 29);
            this.lbl_yes.TabIndex = 14;
            this.lbl_yes.Text = "YES";
            // 
            // pb_credits
            // 
            this.pb_credits.BackgroundImage = global::SuperMario.Properties.Resources.credits;
            this.pb_credits.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pb_credits.Location = new System.Drawing.Point(-14, -120);
            this.pb_credits.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pb_credits.Name = "pb_credits";
            this.pb_credits.Size = new System.Drawing.Size(796, 807);
            this.pb_credits.TabIndex = 14;
            this.pb_credits.TabStop = false;
            // 
            // Creditst
            // 
            this.Creditst.Interval = 2000;
            this.Creditst.Tick += new System.EventHandler(this.Creditst_Tick);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(176)))), ((int)(((byte)(236)))));
            this.BackgroundImage = global::SuperMario.Properties.Resources.sky1;
            this.ClientSize = new System.Drawing.Size(778, 544);
            this.Controls.Add(this.pb_credits);
            this.Controls.Add(this.gb_exitconf);
            this.Controls.Add(this.lbl_exit);
            this.Controls.Add(this.lbl_loadgame);
            this.Controls.Add(this.lbl_newgame);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainMenu";
            this.Text = "Supermfld";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainMenu_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gb_exitconf.ResumeLayout(false);
            this.gb_exitconf.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_credits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_newgame;
        private System.Windows.Forms.Label lbl_loadgame;
        private System.Windows.Forms.Label lbl_exit;
        private System.Windows.Forms.GroupBox gb_exitconf;
        private System.Windows.Forms.Label lbl_no;
        private System.Windows.Forms.Label lbl_yes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer Timer;
        private System.Windows.Forms.PictureBox pb_credits;
        private System.Windows.Forms.Timer Creditst;
    }
}