namespace Ekspedisi
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStripUtama = new MenuStrip();
            pnlContainer = new Panel();
            SuspendLayout();
            // 
            // menuStripUtama
            // 
            menuStripUtama.BackColor = SystemColors.ControlDark;
            menuStripUtama.Location = new Point(0, 0);
            menuStripUtama.Name = "menuStripUtama";
            menuStripUtama.Size = new Size(800, 24);
            menuStripUtama.TabIndex = 0;
            menuStripUtama.Text = "menuStrip1";
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = SystemColors.GradientInactiveCaption;
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 24);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(800, 426);
            pnlContainer.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlContainer);
            Controls.Add(menuStripUtama);
            MainMenuStrip = menuStripUtama;
            Name = "MainForm";
            Text = "Paket";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripUtama;
        private Panel pnlContainer;
    }
}
