using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 敌人A
    /// </summary>
    internal class EnemyA
    {
        public Rectangle Rectangle { get; set; }
        //初始化垂直方向上的速度
        private int enemyAspeedY =1;
        //初始化水平方向上的速度，为随机
        private int enemyAspeedX = new Random().Next(5, 10);
        //初始化敌人A大小
        private const int EnemyAWidth = 300;
        private const int EnemyAHeight = 100;
        //初始化敌人A血量
        private const int MaxBloodLevelA = 100;
        private int _gameWidth;
        private int _gameHeight;
        public int BloodLevelA { get; set; }
        public EnemyA(Rectangle rec)
        {
            Rectangle = rec;
        }
        public EnemyA(int gameWidth, int gameHeight)
        {
            _gameWidth = gameWidth;
            _gameHeight = gameHeight;
            //初始化敌人A位置
            Rectangle = new Rectangle((_gameWidth - EnemyAWidth) / 2, -20, EnemyAWidth, EnemyAHeight);
            BloodLevelA = MaxBloodLevelA;
        }

        /// <summary>
        /// 画敌人A血条
        /// </summary>
        /// <param name="g"></param>
        public void DrawBloodLevelA(Graphics g)
        {
            //设置血条长宽
            int BloodLevelWidth = (int)(Rectangle.Width * ((double)BloodLevelA / MaxBloodLevelA));
            int BloodLevelHeight = 15;
            //设置血条的位置在敌人下方
            int BloodLevelAX = Rectangle.X;
            int BloodLevelAY = Rectangle.Y + 110;
            //设置血条颜色，大于30是绿色，小于30是红色
            g.FillRectangle(Brushes.Gray, Rectangle.X, BloodLevelAY, Rectangle.Width, BloodLevelHeight);
            if (BloodLevelA > 30)
            {
                g.FillRectangle(Brushes.Green, BloodLevelAX, BloodLevelAY, BloodLevelWidth, BloodLevelHeight);
            }
            else g.FillRectangle(Brushes.Red, BloodLevelAX, BloodLevelAY, BloodLevelWidth, BloodLevelHeight);
        }

        /// <summary>
        /// 敌人A扣血
        /// </summary>
        /// <param name="amount"></param>
        public void DecreaseBloodLevelA(int amount)
        {
            BloodLevelA -= amount;
            //控制血量不为负
            if (BloodLevelA < 0)
                BloodLevelA = 0;
        }     

        /// <summary>
        /// 得到敌人A的图
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g)
        {          
            g.DrawImage(Properties.Resources.enemyA, Rectangle);
        }

        /// <summary>
        /// 敌人A移动
        /// </summary>
        /// <param name="size"></param>
        public void Move(Size size)
        {
            this.Rectangle = new Rectangle(this.Rectangle.X + enemyAspeedX,
       this.Rectangle.Y + enemyAspeedY, Rectangle.Width, Rectangle.Height);
            //使轨迹多变，左右来回移动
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
