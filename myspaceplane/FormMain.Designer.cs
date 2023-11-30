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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            gameArea = new UserControlnoBlink();
            panelRight = new Panel();
            buttonaboutme = new Button();
            buttonstartgame = new Button();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // gameArea
            // 
            gameArea.BackColor = Color.FromArgb(255, 224, 192);
            gameArea.BackgroundImage = (Image)resources.GetObject("gameArea.BackgroundImage");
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
            panelRight.BackColor = Color.FromArgb(255, 128, 128);
            panelRight.Controls.Add(buttonaboutme);
            panelRight.Controls.Add(buttonstartgame);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(553, 20);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(157, 607);
            panelRight.TabIndex = 1;
            // 
            // buttonaboutme
            // 
            buttonaboutme.BackColor = Color.FromArgb(255, 192, 192);
            buttonaboutme.Font = new Font("宋体", 15F, FontStyle.Regular, GraphicsUnit.Point);
            buttonaboutme.Location = new Point(6, 146);
            buttonaboutme.Name = "buttonaboutme";
            buttonaboutme.Size = new Size(139, 40);
            buttonaboutme.TabIndex = 2;
            buttonaboutme.Text = "关于我";
            buttonaboutme.UseVisualStyleBackColor = false;
            buttonaboutme.Click += buttonaboutme_Click;
            // 
            // buttonstartgame
            // 
            buttonstartgame.BackColor = Color.FromArgb(255, 192, 192);
            buttonstartgame.Font = new Font("宋体", 15F, FontStyle.Regular, GraphicsUnit.Point);
            buttonstartgame.Location = new Point(6, 78);
            buttonstartgame.Name = "buttonstartgame";
            buttonstartgame.Size = new Size(139, 43);
            buttonstartgame.TabIndex = 1;
            buttonstartgame.Text = "开始游戏";
            buttonstartgame.UseVisualStyleBackColor = false;
            buttonstartgame.Click += buttonstartgame_Click;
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
            Text = "太空大战";
            Load += FormMain_Load;
            KeyDown += FormMain_KeyDown;
            panelRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private UserControlnoBlink gameArea;
        private Panel panelRight;
        private Button buttonstartgame;
        private Button buttonaboutme;
    }
}