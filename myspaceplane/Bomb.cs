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
        private int timeLeft = 2;
        private bool isAlive;

        // TimerTick 方法用于处理计时器逻辑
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
