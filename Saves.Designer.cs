namespace SuperMario
{
    partial class Saves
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Saves));
            this.lb_saves = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lb_saves
            // 
            this.lb_saves.Font = new System.Drawing.Font("Dogica", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_saves.FormattingEnabled = true;
            this.lb_saves.ItemHeight = 24;
            this.lb_saves.Location = new System.Drawing.Point(194, 137);
            this.lb_saves.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lb_saves.Name = "lb_saves";
            this.lb_saves.Size = new System.Drawing.Size(798, 556);
            this.lb_saves.TabIndex = 0;
            // 
            // Saves
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SuperMario.Properties.Resources.bg;
            this.ClientSize = new System.Drawing.Size(1176, 863);
            this.Controls.Add(this.lb_saves);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Saves";
            this.Text = "Supermfld";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lb_saves;
    }
}