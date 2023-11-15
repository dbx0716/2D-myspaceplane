using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myspaceplane.Properties;


namespace myspaceplane
{
    /// <summary>
    /// 游戏类
    /// </summary>
    internal class Game
    {
        /// <summary>
        /// 绘制当前游戏的场景
        /// </summary>
        /// <param name="g">绘制句柄</param>
        /// <param name="size">游戏区域的尺寸</param>
        public void Draw(Graphics g, Size size)
        {//画背景
            Rectangle rec = new Rectangle(new Point(0, 0), size);
            g.DrawImage(Resources.bg, rec);
        }
    }
}
