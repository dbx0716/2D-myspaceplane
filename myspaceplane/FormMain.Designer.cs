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
            scorelabel = new Label();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // gameArea
            // 
            gameArea.BackColor = Color.FromArgb(255, 224, 192);
            gameArea.Dock = DockStyle.Fill;
            gameArea.Location = new Point(20, 20);
            gameArea.Name = "gameArea";
            gameArea.Size = new Size(533, 607);
            gameArea.TabIndex = 0;
            gameArea.Load += FormMain_Load;
            gameArea.Paint += gameArea_Paint;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.FromArgb(255, 192, 192);
            panelRight.Controls.Add(scorelabel);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(553, 20);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(157, 607);
            panelRight.TabIndex = 1;
            // 
            // scorelabel
            // 
            scorelabel.AutoSize = true;
            scorelabel.Location = new Point(15, 18);
            scorelabel.Name = "scorelabel";
            scorelabel.Size = new Size(51, 20);
            scorelabel.TabIndex = 0;
            scorelabel.Text = "Score";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(730, 647);
            Controls.Add(gameArea);
            Controls.Add(panelRight);
            KeyPreview = true;
            Name = "FormMain";
            Padding = new Padding(20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            Load += FormMain_Load;
            KeyDown += FormMain_KeyDown;
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private UserControlnoBlink gameArea;
        private Panel panelRight;
        private Label scorelabel;
    }
}