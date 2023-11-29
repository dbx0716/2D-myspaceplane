using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 子弹B
    /// </summary>
    internal class BulletB
    {
        public Rectangle Rectangle { get; set; }
        //初始化垂直方向上的速度
        private int bulletBspeedY = 25;
        public BulletB(Rectangle rec)
        {
            Rectangle = rec;
        }

        /// <summary>
        /// 得到子弹B的图
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g)
        {
            g.DrawImage(Properties.Resources.bulletB, Rectangle);
        }

        /// <summary>
        /// 子弹B移动
        /// </summary>
        /// <param name="size"></param>
        public void Move(Size size)
        {
            this.Rectangle = new Rectangle(this.Rectangle.X,
                          this.Rectangle.Y + bulletBspeedY, Rectangle.Width, Rectangle.Height);
        }
    }
}
