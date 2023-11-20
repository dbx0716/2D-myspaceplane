using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class Enemy3:Enemy
    {
        public Enemy3(Rectangle rec) : base(rec)
        {

        }
        public override void Draw(Graphics g)
        {
            //得到敌人的图
            g.DrawImage(Properties.Resources.enemy3, Rectangle);
        }
    }
}
