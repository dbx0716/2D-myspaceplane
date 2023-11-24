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
        private int enemyAspeedY =1;
        //初始化水平方向上的速度
        private int enemyAspeedX = new Random().Next(5, 10);
        private const int Step = 12;
        private const int PlaneWidth = 300;
        private const int PlaneHeight = 100;
        private const int MaxBloodLevelA = 100;
        private int _gameWidth;
        private int _gameHeight;
        public int BloodLevelA { get; set; }
        public EnemyA(int gameWidth, int gameHeight)
        {
            //设置飞机位置的函数
            _gameWidth = gameWidth;
            _gameHeight = gameHeight;
            Rectangle = new Rectangle((_gameWidth - PlaneWidth) / 2, -20, PlaneWidth, PlaneHeight);
            BloodLevelA = MaxBloodLevelA;
        }
        public void DrawBloodLevelA(Graphics g)
        {
            //设置血条长宽
            int BloodLevelWidth = (int)(Rectangle.Width * ((double)BloodLevelA / MaxBloodLevelA));
            int BloodLevelHeight = 15;
            //设置血条的位置在敌人下方
            int BloodLevelAX = Rectangle.X;
            int BloodLevelAY = Rectangle.Y + 110;
            //设置血条颜色
            g.FillRectangle(Brushes.Gray, Rectangle.X, BloodLevelAY, Rectangle.Width, BloodLevelHeight);
            if (BloodLevelA > 30)
            {
                g.FillRectangle(Brushes.Green, BloodLevelAX, BloodLevelAY, BloodLevelWidth, BloodLevelHeight);
            }
            else g.FillRectangle(Brushes.Red, BloodLevelAX, BloodLevelAY, BloodLevelWidth, BloodLevelHeight);
        }
        public void DecreaseBloodLevelA(int amount)
        {
            //敌人扣血函数
            BloodLevelA -= amount;
            //控制血量不为负
            if (BloodLevelA < 0)
                BloodLevelA = 0;
        }
        public EnemyA(Rectangle rec)
        {
            Rectangle = rec;
        }
        public void Draw(Graphics g)
        {
            //得到敌人A的图           
            g.DrawImage(Properties.Resources.enemyA, Rectangle);
        }
        public void Move(Size size)
        {
            //敌人A移动的函数
            this.Rectangle = new Rectangle(this.Rectangle.X + enemyAspeedX,
       this.Rectangle.Y + enemyAspeedY, Rectangle.Width, Rectangle.Height);
            //使轨迹多变
            if (this.Rectangle.X < 100)
            {
                this.Rectangle = new Rectangle(100, this.Rectangle.Y, Rectangle.Width, Rectangle.Height);
                enemyAspeedX *= -1;
            }
            if (this.Rectangle.X + Rectangle.Width > size.Width-100)
            {
                this.Rectangle = new Rectangle(size.Width - this.Rectangle.Width-100, this.Rectangle.Y, Rectangle.Width, Rectangle.Height);
                enemyAspeedX *= -1;
            }
        }
    }
}
