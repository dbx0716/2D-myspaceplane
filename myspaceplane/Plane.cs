using myspaceplane.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 飞机
    /// </summary>
    internal class Plane
    {
        public Rectangle Rectangle { get; set; }
        //初始化飞机的速度
        private const int Step = 12;
        //初始化飞机大小
        private const int PlaneWidth = 120;
        private const int PlaneHeight = 55;
        //初始化飞机血量
        private const int MaxBloodLevel = 200;
        public int BloodLevel { get; set; }
        private int _gameWidth;
        private int _gameHeight;
        //初始化子弹A开始追踪飞机时飞机位置
        private Point _position;
        public Plane(int gameWidth, int gameHeight)
        {
            _gameWidth = gameWidth;
            _gameHeight = gameHeight;
            //初始化飞机位置
            Rectangle = new Rectangle((_gameWidth - PlaneWidth) / 2, 600, PlaneWidth, PlaneHeight);
            BloodLevel = MaxBloodLevel;
        }

        /// <summary>
        /// 子弹A开始追踪飞机时飞机位置
        /// </summary>
        /// <returns></returns>
        public System.Drawing.Point GetPosition()
        {
            return new System.Drawing.Point(Rectangle.X, Rectangle.Y);
        }
        
        /// <summary>
        /// 得到飞机的图
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g)
        {
            g.DrawImage(Resources.plane, Rectangle);
        }

        /// <summary>
        /// 画飞机血条
        /// </summary>
        /// <param name="g"></param>
        public void DrawBloodLevel(Graphics g)
        {
            //设置血条长宽
            int BloodLevelWidth = (int)(Rectangle.Width * ((double)BloodLevel / MaxBloodLevel));
            int BloodLevelHeight = 10;
            //设置血条的位置在飞机下方
            int BloodLevelX = Rectangle.X;
            int BloodLevelY = Rectangle.Y + 60;
            //设置血条颜色，大于80时是绿色，小于80时是红色
            g.FillRectangle(Brushes.Gray, Rectangle.X, BloodLevelY, Rectangle.Width, BloodLevelHeight);
            if (BloodLevel > 80)
            {
                g.FillRectangle(Brushes.Green, BloodLevelX, BloodLevelY, BloodLevelWidth, BloodLevelHeight);
            }
            else g.FillRectangle(Brushes.Red, BloodLevelX, BloodLevelY, BloodLevelWidth, BloodLevelHeight);
        }

        /// <summary>
        /// 飞机扣血
        /// </summary>
        /// <param name="amount"></param>
        public void DecreaseBloodLevel(int amount)
        {
            BloodLevel -= amount;
            //控制血量不为负
            if (BloodLevel < 0)
                BloodLevel = 0;
        }

        /// <summary>
        /// 处理键盘
        /// </summary>
        /// <param name="key"></param>
        public void KeyDown(String key)
        {
            //按键盘上的键实现移动的函数
            int newX = Rectangle.X;
            int newY = Rectangle.Y;
            if (key == "A")
            {
                newX -= Step;
                if (newX < 0)
                    newX = 0;
            }
            if (key == "D")
            {
                newX += Step;
                if (newX + PlaneWidth > _gameWidth)
                    newX = _gameWidth - PlaneWidth;
            }
            if (key == "W")
            {
                newY -= Step;
                if (newY < 0)
                    newY = 0;
            }
            if (key == "S")
            {
                newY += Step;
                if (newY + PlaneHeight > _gameHeight)
                    newY = _gameHeight - PlaneHeight;
            }
            Rectangle = new Rectangle(newX, newY,
                PlaneWidth,
                PlaneHeight);
        }
    }
}
