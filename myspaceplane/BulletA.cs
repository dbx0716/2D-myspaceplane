using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class BulletA
    {
        public Rectangle Rectangle { get; set; }
        //初始化子弹垂直方向上速度
        private int bulletAspeedY;
        //初始化子弹水平方向上速度
        private int bulletAspeedX;
        public BulletA(Rectangle rec)
        {
            Rectangle = rec;
            //设置子弹垂直方向上的速度
            bulletAspeedY = 20;
        }
        public void Draw(Graphics g)
        {
            //得到子弹的图           
            g.DrawImage(Properties.Resources.bulletA, Rectangle);
        }
        public void Move(Size size)
        {
            //子弹移动的函数
            this.Rectangle = new Rectangle(this.Rectangle.X,
        this.Rectangle.Y + bulletAspeedY, Rectangle.Width, Rectangle.Height);

        }
    }
}
