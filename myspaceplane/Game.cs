using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myspaceplane.Properties;
using myspaceplane;

namespace myspaceplane
{
        /// <summary>
        /// 游戏类
        /// </summary>
        internal class Game
        {
        private const int GameWidth = 1000;
        private const int GameHeight = 700;
        private Plane _plane;
        public Game()
        {
            _plane = new Plane(GameWidth,GameHeight);         
        }
       
        /// <summary>
        /// 绘制当前游戏的场景
        /// </summary>
        /// <param name="g">绘制句柄</param>
        /// <param name="size">游戏区域的尺寸</param>
        public void Draw(Graphics g, Size size)
        {
            //定义一张空白图
            Image img = new Bitmap(GameWidth, GameHeight);
            Graphics _g = Graphics.FromImage(img);
            Rectangle rec = new Rectangle(new Point(0, 0), new Size(GameWidth, GameHeight));
            _g.DrawImage(Resources.bg, rec);
            _plane.Draw(_g);
            g.DrawImage(img, new Rectangle(new Point(0, 0), size));
        }
        public void KeyDown(string key)
        {
            _plane.KeyDown(key);
        }
    }
}

