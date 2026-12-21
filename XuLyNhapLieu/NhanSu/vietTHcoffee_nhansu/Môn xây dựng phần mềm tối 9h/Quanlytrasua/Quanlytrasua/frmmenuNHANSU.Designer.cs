namespace Quanlytrasua
{
    partial class frmmenuNHANSU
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.phânCaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.phânCaToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.chấmCôngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.phânCaToolStripMenuItem,
            this.phânCaToolStripMenuItem1,
            this.chấmCôngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(565, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // phânCaToolStripMenuItem
            // 
            this.phânCaToolStripMenuItem.Name = "phânCaToolStripMenuItem";
            this.phânCaToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.phânCaToolStripMenuItem.Text = "Ca Làm";
            this.phânCaToolStripMenuItem.Click += new System.EventHandler(this.phânCaToolStripMenuItem_Click);
            // 
            // phânCaToolStripMenuItem1
            // 
            this.phânCaToolStripMenuItem1.Name = "phânCaToolStripMenuItem1";
            this.phânCaToolStripMenuItem1.Size = new System.Drawing.Size(63, 20);
            this.phânCaToolStripMenuItem1.Text = "Phân Ca";
            this.phânCaToolStripMenuItem1.Click += new System.EventHandler(this.phânCaToolStripMenuItem1_Click);
            // 
            // chấmCôngToolStripMenuItem
            // 
            this.chấmCôngToolStripMenuItem.Name = "chấmCôngToolStripMenuItem";
            this.chấmCôngToolStripMenuItem.Size = new System.Drawing.Size(83, 20);
            this.chấmCôngToolStripMenuItem.Text = "Chấm Công";
            this.chấmCôngToolStripMenuItem.Click += new System.EventHandler(this.chấmCôngToolStripMenuItem_Click);
            // 
            // frmmenuNHANSU
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 349);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmmenuNHANSU";
            this.Text = "frmmenuNHANSU";
            this.Load += new System.EventHandler(this.frmmenuNHANSU_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem phânCaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phânCaToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem chấmCôngToolStripMenuItem;
    }
}