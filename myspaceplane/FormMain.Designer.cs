namespace myspaceplane
{
    partial class FormMain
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
            gameArea = new Panel();
            plane = new PictureBox();
            menuStrip = new MenuStrip();
            toolStripMenuItem = new ToolStripMenuItem();
            toolStripContainer1 = new ToolStripContainer();
            gameArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)plane).BeginInit();
            menuStrip.SuspendLayout();
            toolStripContainer1.ContentPanel.SuspendLayout();
            toolStripContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // gameArea
            // 
            gameArea.Controls.Add(plane);
            gameArea.Controls.Add(menuStrip);
            gameArea.Location = new Point(0, 0);
            gameArea.Name = "gameArea";
            gameArea.Size = new Size(529, 519);
            gameArea.TabIndex = 0;
            gameArea.Paint += gameArea_Paint;
            // 
            // plane
            // 
            plane.BackColor = Color.Transparent;
            plane.Image = Properties.Resources.plane;
            plane.Location = new Point(224, 410);
            plane.Name = "plane";
            plane.Size = new Size(39, 41);
            plane.TabIndex = 0;
            plane.TabStop = false;
            plane.MouseMove += plane_MouseMove;
            // 
            // menuStrip
            // 
            menuStrip.Dock = DockStyle.None;
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { toolStripMenuItem });
            menuStrip.Location = new Point(199, 351);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(241, 28);
            menuStrip.TabIndex = 1;
            menuStrip.Text = "menuStrip1";
            menuStrip.Click += StartGameMenuItem_Click;
            // 
            // toolStripMenuItem
            // 
            toolStripMenuItem.BackColor = Color.Transparent;
            toolStripMenuItem.BackgroundImage = Properties.Resources.button_p;
            toolStripMenuItem.Name = "toolStripMenuItem";
            toolStripMenuItem.Size = new Size(83, 24);
            toolStripMenuItem.Text = "开始游戏";
            toolStripMenuItem.Click += StartGameMenuItem_Click;
            // 
            // toolStripContainer1
            // 
            toolStripContainer1.BottomToolStripPanelVisible = false;
            // 
            // toolStripContainer1.ContentPanel
            // 
            toolStripContainer1.ContentPanel.AutoScroll = true;
            toolStripContainer1.ContentPanel.Controls.Add(gameArea);
            toolStripContainer1.ContentPanel.Size = new Size(690, 582);
            toolStripContainer1.ContentPanel.Load += StartGameMenuItem_Click;
            toolStripContainer1.Dock = DockStyle.Fill;
            toolStripContainer1.LeftToolStripPanelVisible = false;
            toolStripContainer1.Location = new Point(20, 20);
            toolStripContainer1.Name = "toolStripContainer1";
            toolStripContainer1.RightToolStripPanelVisible = false;
            toolStripContainer1.Size = new Size(690, 607);
            toolStripContainer1.TabIndex = 1;
            toolStripContainer1.Text = "toolStripContainer1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(730, 647);
            Controls.Add(toolStripContainer1);
            MainMenuStrip = menuStrip;
            Name = "FormMain";
            Padding = new Padding(20);
            Text = "FormMain";
            Load += FormMain_Load;
            gameArea.ResumeLayout(false);
            gameArea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)plane).EndInit();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            toolStripContainer1.ContentPanel.ResumeLayout(false);
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel gameArea;
        private PictureBox plane;
        private ToolStripContainer toolStripContainer1;
        private MenuStrip menuStrip;
        private ToolStripMenuItem toolStripMenuItem;
    }
}