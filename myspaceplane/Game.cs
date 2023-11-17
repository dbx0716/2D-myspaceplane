using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myspaceplane.Properties;
using myspaceplane;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using System.Drawing.Text;
using System.Windows.Forms;

namespace myspaceplane
{
    /// <summary>
    /// 游戏类
    /// </summary>
    internal class Game
    {
        private const int GameWidth = 1000;
        private const int GameHeight = 700;
        
        //初始化飞机
        private Plane _plane;
        //初始化子弹
        private Bullet bullet;
        private List<Bullet> Bullets { get; set; }
        private Point[] _bulletPoints;
        
        private System.Timers.Timer Timer { get; set; }
        //定义委托
        public delegate void GameChanged();
        //定义事件
        public event GameChanged gameChanged;
       
        private Point GetLocation()
        {
               
           int bulletX=_plane.Rectangle.X + (_plane.Rectangle.Width / 2) - 15;
           int bulletY = _plane.Rectangle.Y - 25;
            bullet = new Bullet(new Rectangle(bulletX, bulletY, 25, 20));
            return new Point(bulletX, bulletY);          
        }                  
        public Game()
        { 
            _plane = new Plane(GameWidth, GameHeight);
            _bulletPoints = new Point[] 
            {
             GetLocation()
             };    
            Bullets=new List<Bullet>();
          
            Timer=new System.Timers.Timer();
            Timer.Elapsed += Timer_Elapsed;
            Timer.Start();
        }
        private void Timer_Elapsed( object sender,System.Timers.ElapsedEventArgs e)
        {
            foreach (var bullet in Bullets)
            {
                bullet.Move(new Size(GameWidth, GameHeight));
            }
            gameChanged();
        }
        /// <summary>
        /// 绘制当前游戏的场景
        /// </summary>
        /// <param name="g">绘制句柄</param>
        /// <param name="size">游戏区域的尺寸</param>
        public void Draw(Graphics g, Size size)
        {
            //定义空白图
            Image img = new Bitmap(GameWidth, GameHeight);
            Graphics _g = Graphics.FromImage(img);
            Rectangle rec = new Rectangle(new Point(0, 0), new Size(GameWidth, GameHeight));
            _g.DrawImage(Resources.bg, rec);
            _plane.Draw(_g);                               
            foreach (var bullet in Bullets)
            {            
                    bullet.Draw(_g);                          
            }
            g.DrawImage(img, new Rectangle(new Point(0, 0), size));
        }
        public void KeyDown(string key)
        {
            if (key == "Space")
            {
                Bullet bullet = new Bullet(new Rectangle(GetLocation(), new Size(25, 20)));
                Bullets.Add(bullet);
            }
             _plane.KeyDown(key);                        
        }
    }
}

