using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    internal class Enemy2 : Enemy
    {

        public Enemy2(Rectangle rec) : base(rec)
        {
            this.Image = Properties.Resources.enemy2;
        }
      
    }
}

