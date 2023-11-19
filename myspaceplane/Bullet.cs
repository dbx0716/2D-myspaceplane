using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using myspaceplane.Properties;

namespace myspaceplane
{/// <summary>
/// 子弹
/// </summary>
    internal class Bullet
    {
        public Rectangle Rectangle { get; set; }  
        //初始化子弹垂直方向上速度
        private int bulletspeedY;

        public Bullet(Rectangle rec)
        {
            Rectangle = rec;
            //设置子弹垂直方向上的速度
             bulletspeedY = -30;           
        }
        public void Draw(Graphics g)
        {
            //得到子弹的图           
                g.DrawImage(Properties.Resources.bullet, Rectangle);
        }
        public void Move(Size size)
        {
            //子弹移动的函数
            this.Rectangle = new Rectangle(this.Rectangle.X ,
       this.Rectangle.Y + bulletspeedY, Rectangle.Width, Rectangle.Height);
           
        }
       
    }
}