using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 敌人
    /// </summary>
    internal class Enemy
    {
        public Rectangle Rectangle { get; set; }
        public Image Image { get; set; }
        //初始化垂直方向上的速度
        private int enemyspeedY;
        //初始化水平方向上的速度
        private int enemyspeedX;
        public Enemy(Rectangle rec)
        {
            Rectangle = rec;
            //设置垂直方向上的速度
            enemyspeedY = new Random().Next(8, 15);
            //设置垂直方向上的速度
            enemyspeedX = new Random().Next(-10, 10);
        }

        /// <summary>
        /// 得到敌人的图
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g)
        {
            if(this.Image != null) 
            g.DrawImage(Image, Rectangle);
        }

        /// <summary>
        /// 敌人移动
        /// </summary>
        /// <param name="size"></param>
        public void Move(Size size)
        {
            this.Rectangle = new Rectangle(this.Rectangle.X + enemyspeedX,
                             this.Rectangle.Y + enemyspeedY, Rectangle.Width, Rectangle.Height);
            //使轨迹多变，触碰左右边界反弹
            if (this.Rectangle.X < 0)
            {
                this.Rectangle = new Rectangle(0, this.Rectangle.Y, Rectangle.Width, Rectangle.Height);
                enemyspeedX *= -1;
            }
            if (this.Rectangle.X +Rectangle.Width>size.Width)
            {
                this.Rectangle = new Rectangle(size.Width-this.Rectangle.Width, this.Rectangle.Y, Rectangle.Width, Rectangle.Height);
                enemyspeedX *= -1;
            }
        }
    }
}
