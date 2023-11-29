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
        private int timeLeft = 100;
        private bool isAlive=true;
        public void TimerTick()
        {
            timeLeft--;
            if (timeLeft <= 0)
            {
                isAlive = false;
            }
        }
        public bool IsAlive
        {
            get { return isAlive; }
        }
        public Bomb(Rectangle rec)
        {
            this.Rectangle = rec;
        }
        public void Draw(Graphics g)
        {
            //得到爆炸的图           
            g.DrawImage(Properties.Resources.bomb, Rectangle);
        }

    }
}
