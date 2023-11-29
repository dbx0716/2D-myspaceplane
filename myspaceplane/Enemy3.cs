using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 敌人的派生类敌人3
    /// </summary>
    internal class Enemy3 : Enemy
    {
        public Enemy3(Rectangle rec) : base(rec)
        {
            this.Image = Properties.Resources.enemy3;
        }
    }
}
