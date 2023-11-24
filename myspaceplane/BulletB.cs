using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class BulletB
    {
        //初始化垂直方向上的速度
        private int bulletBspeedY = 25;
        public Rectangle Rectangle { get; set; }
        public BulletB(Rectangle rec)
        {
            Rectangle = rec;
        }
        public void Draw(Graphics g)
        {
            //得到子弹A的图           
            g.DrawImage(Properties.Resources.bulletB, Rectangle);
        }
        public void Move(Size size)
        {
            //子弹移动的函数
            this.Rectangle = new Rectangle(this.Rectangle.X,
       this.Rectangle.Y + bulletBspeedY, Rectangle.Width, Rectangle.Height);

        }
    }
}
