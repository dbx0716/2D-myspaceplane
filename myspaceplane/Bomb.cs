using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class Bomb
    {
        public Rectangle Rectangle { get; set; }
        public Bomb(Rectangle rec)
        {
          
        }
        public void Draw(Graphics g)
        {
            //得到子弹的图           
            g.DrawImage(Properties.Resources.bomb, Rectangle);
        }
    }
}
