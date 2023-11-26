namespace myspaceplane
{
    partial class Formaboutme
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Formaboutme));
            pictureme = new PictureBox();
            label1 = new Label();
            buttonok = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureme).BeginInit();
            SuspendLayout();
            // 
            // pictureme
            // 
            pictureme.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            pictureme.BackgroundImage = (Image)resources.GetObject("pictureme.BackgroundImage");
            pictureme.Location = new Point(-1, -55);
            pictureme.Name = "pictureme";
            pictureme.Size = new Size(385, 426);
            pictureme.TabIndex = 0;
            pictureme.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(474, 142);
            label1.Name = "label1";
            label1.Size = new Size(192, 27);
            label1.TabIndex = 1;
            label1.Text = "学号：3022209070";
            // 
            // buttonok
            // 
            buttonok.Location = new Point(337, 394);
            buttonok.Name = "buttonok";
            buttonok.Size = new Size(99, 44);
            buttonok.TabIndex = 2;
            buttonok.Text = "确定";
            buttonok.UseVisualStyleBackColor = true;
            buttonok.Click += buttonok_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(474, 191);
            label2.Name = "label2";
            label2.Size = new Size(152, 27);
            label2.TabIndex = 3;
            label2.Text = "班级：信管一班";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(474, 94);
            label3.Name = "label3";
            label3.Size = new Size(132, 27);
            label3.TabIndex = 4;
            label3.Text = "姓名：董边昕";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(474, 244);
            label4.Name = "label4";
            label4.Size = new Size(224, 27);
            label4.TabIndex = 5;
            label4.Text = "手机号：18907225007";
            // 
            // Formaboutme
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(buttonok);
            Controls.Add(label1);
            Controls.Add(pictureme);
            Name = "Formaboutme";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "关于我";
            ((System.ComponentModel.ISupportInitialize)pictureme).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureme;
        private Label label1;
        private Button buttonok;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}