using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{  
    /// <summary>
    /// 敌人的派生类敌人1
    /// </summary>
    internal class Enemy1:Enemy
    {
        public Enemy1(Rectangle rec) : base(rec)
        {
         this.Image=Properties.Resources.enemy1;
        }
    }
}
