using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using myspaceplane.Properties;

namespace myspaceplane
{
    /// <summary>
    /// 子弹
    /// </summary>
    internal class Bullet
    {
        public Rectangle Rectangle { get; set; }
        //初始化子弹垂直方向上速度
        private int bulletspeedY;
        public Bullet(Rectangle rec)
        {
            Rectangle = rec;
            //设置子弹垂直方向上的速度
            bulletspeedY = -30;
        }

        /// <summary>
        /// 得到子弹图片
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g)
        {
            g.DrawImage(Properties.Resources.bullet, Rectangle);
        }

        /// <summary>
        /// 子弹移动
        /// </summary>
        /// <param name="size"></param>
        public void Move(Size size)
        {
            this.Rectangle = new Rectangle(this.Rectangle.X,
       this.Rectangle.Y + bulletspeedY, Rectangle.Width, Rectangle.Height);
        }
    }
}