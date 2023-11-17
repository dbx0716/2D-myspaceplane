using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using myspaceplane.Properties;

namespace myspaceplane
{/// <summary>
/// 子弹
/// </summary>
    internal class Bullet
    {
        public Rectangle Rectangle { get; set; }
        private int speedX;
        private int speedY;
        public Bullet(Rectangle rec)
        {
            Rectangle = rec;
            speedX = -20; speedY = -20;
        }
        public void Draw(Graphics g)
        {
            g.DrawImage(Properties.Resources.bullet, Rectangle);
        }
        public void Move(Size size)
        {
            this.Rectangle = new Rectangle(this.Rectangle.X + speedX,
       this.Rectangle.Y + speedY, Rectangle.Width, Rectangle.Height);
            if (this.Rectangle.X < 0)
            {
                this.Rectangle = new Rectangle(0,
    this.Rectangle.Y + speedY, Rectangle.Width, Rectangle.Height);
                speedX *= -1;
            }
            if (this.Rectangle.X + this.Rectangle.Width > size.Width)
            {
                this.Rectangle = new Rectangle(size.Width-this.Rectangle.Width,
    this.Rectangle.Y + speedY, Rectangle.Width, Rectangle.Height);
                speedX *= -1;
            }
    }
    }
}