using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class Enemy
    {
        public Rectangle Rectangle { get; set; }
        //初始化垂直方向上的速度
        private int enemyspeedY;
        public Enemy(Rectangle rec)
        {
            Rectangle = rec;
            //设置垂直方向上的速度
            enemyspeedY = 10;
        }
        public virtual void Draw(Graphics g)
        {
            g.DrawImage(Properties.Resources.enemy1, Rectangle);
            g.DrawImage(Properties.Resources.enemy2, Rectangle);
            g.DrawImage(Properties.Resources.enemy3, Rectangle);
        }
            public void Move(Size size)
        {
            //敌人移动的函数
            this.Rectangle = new Rectangle(this.Rectangle.X,
       this.Rectangle.Y + enemyspeedY, Rectangle.Width, Rectangle.Height);
        }
    }
}
