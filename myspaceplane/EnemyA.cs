using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class EnemyA
    {
        public Rectangle Rectangle { get; set; }
        //初始化垂直方向上的速度
        private int enemyAspeedY;
        //初始化水平方向上的速度
        private int enemyAspeedX;
        public EnemyA(Rectangle rec)
        {
            Rectangle = rec;
            //设置垂直方向上的速度
            enemyAspeedY = 1;
            //设置垂直方向上的速度
            enemyAspeedX = new Random().Next(0, 5); ;
        }
        public void Draw(Graphics g)
        {
            //得到敌人的图           
            g.DrawImage(Properties.Resources.enemyA, Rectangle);
        }
        public void Move(Size size)
        {
            //敌人移动的函数
            this.Rectangle = new Rectangle(this.Rectangle.X + enemyAspeedX,
       this.Rectangle.Y + enemyAspeedY, Rectangle.Width, Rectangle.Height);

        }
    }
}
