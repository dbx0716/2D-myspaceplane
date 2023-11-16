using myspaceplane.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class Plane
    {
        public Rectangle Rectangle { get; set; }
        private const int Step = 10;
        private const int PlaneWidth = 100;
        private const int PlaneHeight = 50;
        private int _gameWidth;
        private int _gameHeight;
        public Plane(int gameWidth,int gameHeight)
        {
            _gameWidth = gameWidth;
            _gameHeight = gameHeight;
            Rectangle = new Rectangle((_gameWidth - PlaneWidth) / 2, 500, PlaneWidth, 50);
        }
        public void Draw(Graphics g)
        {                   
                g.DrawImage(Resources.plane, Rectangle);            
        }
        /// <summary>
        /// 处理键盘
        /// </summary>
        /// <param name="key"></param>
        public void KeyDown(String key)
        {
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
                Rectangle.Width,
                Rectangle.Height);
        }
    }
}
