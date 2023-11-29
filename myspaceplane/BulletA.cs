using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 子弹A
    /// </summary>
    internal class BulletA
    {
        //初始化飞机
        private Plane _plane;
        public Rectangle Rectangle { get; set; }
        public BulletA(Rectangle rec, Plane targetplane)
        {
            Rectangle = rec;
            //设置飞机为子弹A追踪的目标
            _plane = targetplane;
        }

        /// <summary>
        /// 得到子弹A的图 
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g)
        {
            g.DrawImage(Properties.Resources.bulletA, Rectangle);
        }

        /// <summary>
        /// 子弹A移动
        /// </summary>
        /// <param name="size"></param>
        public void Move(Size size)
        {
            // 得到方向向量
            float directionX = _plane.Rectangle.X - this.Rectangle.X;
            float directionY = _plane.Rectangle.Y - this.Rectangle.Y;
            // 得到和飞机的距离
            float distance = (float)Math.Sqrt(directionX * directionX + directionY * directionY);
            //得到单位向量
            directionX /= distance;
            directionY /= distance;
            // 设置子弹的速度
            float bulletSpeed = 10;
            // 更新子弹的位置
            this.Rectangle = new Rectangle(
                this.Rectangle.X + (int)(directionX * bulletSpeed),
                this.Rectangle.Y + (int)(directionY * bulletSpeed),
                this.Rectangle.Width,
                this.Rectangle.Height
            );
        }
    }
}
