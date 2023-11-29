using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myspaceplane
{
    /// <summary>
    /// 爆炸
    /// </summary>
    internal class Bomb
    {
        public Rectangle Rectangle { get; set; }
        //设置爆炸停留时间
        private int timeLeft = 3;
        //判断爆炸是否停留的bool值
        private bool isAlive=true;
        public Bomb(Rectangle rec)
        {
            this.Rectangle = rec;
        }

        /// <summary>
        /// 爆炸的计时器
        /// </summary>
        public void TimerTick()
        {

            timeLeft--;
            if (timeLeft <= 0)
            {
                isAlive = false;
            }
        }

        /// <summary>
        /// 判断爆炸是否停留
        /// </summary>
        public bool IsAlive
        {
            get { return isAlive; }
        }      

        /// <summary>
        /// 得到爆炸图片
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g)
        {                     
            g.DrawImage(Properties.Resources.bomb, Rectangle);
        }

    }
}
