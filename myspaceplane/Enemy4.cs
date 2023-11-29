using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 敌人的派生类敌人4
    /// </summary>
    internal class Enemy4:Enemy
    {
        public Enemy4(Rectangle rec) : base(rec)
        {
            this.Image = Properties.Resources.enemy4;
        }
    }
}
