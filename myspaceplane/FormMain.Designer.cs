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
            gameArea = new UserControlnoBlink();
            panelRight = new Panel();
            SuspendLayout();
            // 
            // gameArea
            // 
            gameArea.BackColor = Color.FromArgb(255, 192, 192);
            gameArea.BackgroundImage = Properties.Resources.bg;
            gameArea.Dock = DockStyle.Fill;
            gameArea.Location = new Point(20, 20);
            gameArea.Name = "gameArea";
            gameArea.Size = new Size(690, 607);
            gameArea.TabIndex = 0;
            gameArea.Load += FormMain_Load;
            gameArea.Paint += gameArea_Paint;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.FromArgb(255, 192, 192);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(553, 20);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(157, 607);
            panelRight.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(730, 647);
            Controls.Add(panelRight);
            Controls.Add(gameArea);
            KeyPreview = true;
            Name = "FormMain";
            Padding = new Padding(20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            Load += FormMain_Load;
            KeyDown += FormMain_KeyDown;
            ResumeLayout(false);
        }

        #endregion

        private UserControlnoBlink gameArea;
        private Panel panelRight;
    }
}