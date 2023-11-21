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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace myspaceplane
{
    /// <summary>
    /// 游戏类
    /// </summary>
    internal class Game
    {
        //定义图片大小
        private const int GameWidth = 1000;
        private const int GameHeight = 700;
        //初始化飞机
        private Plane _plane;
        //初始化子弹
        private Bullet bullet;
        //初始化爆炸
        private Bomb bomb;
        //初始化敌人
        private Enemy _enemy;
        //自义定子弹属性
        private List<Bullet> Bullets { get; set; }
        //自义定敌人属性
        private List<Enemy> Enemies { get; set; }
        //自义定爆炸属性
        private List<Bomb> Bombs { get; set; }
        //自义定时钟属性
        private System.Timers.Timer Timer { get; set; }
        //初始化子弹集合
        private Point[] _bulletPoints;
        //初始化敌人集合
        private Point[] _enemyPoints;
        //初始化爆炸集合
        private Point[] _bombPoints;
        //定义委托
        public delegate void GameChanged(string message1, string message2);
        //定义事件
        public event GameChanged gameChanged;
        //初始化子弹上一次发射的时间
        private DateTime lastBulletTime;
        //初始化敌人上一次出现的时间
        private DateTime lastEnemyTime;
        //设置背景图的位置
        private int backgroundY = 0;
        private Point GetBulletLocation()
        {
            //子弹出现的位置在飞机的上方的函数
            int bulletX = _plane.Rectangle.X + (_plane.Rectangle.Width / 2) - 15;
            int bulletY = _plane.Rectangle.Y - 80;
            bullet = new Bullet(new Rectangle(bulletX, bulletY, 25, 80));
            return new Point(bulletX, bulletY);
        }
        private Point GetBombLocation()
        {
            //爆炸出现的位置在飞机的上方的函数
            int bombX = _plane.Rectangle.X + (_plane.Rectangle.Width / 2) - 15;
            int bombY = _plane.Rectangle.Y - 15;
            bomb = new Bomb(new Rectangle(bombX, bombY, 25, 100));
            return new Point(bombX, bombY);
        }
        private Point GetEnemyLocation()
        {
            //随机在顶部产生敌人的函数
            int m = new Random().Next(1, 3);
            switch (m)
            {
                case 1:
                    int enemy1X = new Random().Next(0, GameWidth - 20);
                    int enemy1Y = 0;
                    return new Point(enemy1X, enemy1Y); break;
                case 2:
                    int enemy2X = new Random().Next(0, GameWidth - 20);
                    int enemy2Y = 0;
                    return new Point(enemy2X, enemy2Y); break;
                case 3:
                    int enemy3X = new Random().Next(0, GameWidth - 20);
                    int enemy3Y = 0;
                    return new Point(enemy3X, enemy3Y); break;
                default: return new Point();
            }
        }
        public Game()
        {
            _plane = new Plane(GameWidth, GameHeight);
            //初始化敌人位置
            _enemyPoints = new Point[]
            {
              GetEnemyLocation()
             };
            //初始化子弹位置
            _bulletPoints = new Point[]
            {
             GetBulletLocation()
             };
            //初始化爆炸位置
            _bombPoints = new Point[]
            {
             GetBombLocation()
             };
            Bullets = new List<Bullet>();
            Enemies = new List<Enemy>();
            Bombs = new List<Bomb>();
            //初始化时钟
            Timer = new System.Timers.Timer();
            Timer.Elapsed += Timer_Elapsed;
            Timer.Start();
        }
        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            this.Timer.Stop();
            List<Bullet> bulletsBack = new List<Bullet>();
            List<Enemy> enemiesBack = new List<Enemy>();
            //保证两秒生成一个敌人
            if ((DateTime.Now - lastEnemyTime).TotalSeconds >= 2)
            {
                Enemy _enemy = new Enemy(new Rectangle(GetEnemyLocation(), new Size(100, 60)));
                Enemies.Add(_enemy);
                lastEnemyTime = DateTime.Now;
            }
            // 子弹底部超出边界时回收
            foreach (var bullet in Bullets)
            {
                bullet.Move(new Size(GameWidth, GameHeight));
                if (bullet.Rectangle.Bottom < 0)
                {
                    bulletsBack.Add(bullet);
                }
                foreach (var _enemy in Enemies)
                {
                    if (bullet.Rectangle.IntersectsWith(_enemy.Rectangle))
                    {
                        //子弹和敌人相撞时回收子弹和敌人
                        bulletsBack.Add(bullet);
                        enemiesBack.Add(_enemy);
                    }
                }
            }
            foreach (var bulletBack in bulletsBack)
            {
                Bullets.Remove(bulletBack);
            }
            foreach (var _enemy in Enemies)
            {
                _enemy.Move(new Size(GameWidth, GameHeight));
                if (_enemy.Rectangle.Top > 700)
                {
                    // 敌人顶部超出边界回收,并且飞机扣血
                    enemiesBack.Add(_enemy);
                    _plane.DecreaseBloodLevel(10);
                }
                if (_enemy.Rectangle.IntersectsWith(_plane.Rectangle))
                {
                    // 敌人和飞机相撞回收,产生爆炸，并且飞机扣血
                    enemiesBack.Add(_enemy);
                    _plane.DecreaseBloodLevel(10);
                    Bomb bomb = new Bomb(new Rectangle(GetBombLocation(), new Size(25, 100)));
                    Bombs.Add(bomb);
                }
                foreach (var enemyBack in enemiesBack)
                {
                    Enemies.Remove(enemyBack);
                }
            }
            //通知form游戏改变了
            gameChanged($"Bullets:{Bullets.Count}", $"BloodLevel: {_plane.BloodLevel}");
            this.Timer.Start();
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
            //设置背景图移动速度
            backgroundY += 3;
            //把图片循环
            if (backgroundY >= GameHeight)
            {
                backgroundY = 0;
            }
            //把两张图连在一起
            Rectangle rec1 = new Rectangle(new Point(0, backgroundY), new Size(GameWidth, GameHeight));
            Rectangle rec2 = new Rectangle(new Point(0, backgroundY - GameHeight + 10), new Size(GameWidth, GameHeight));
            //画背景
            _g.DrawImage(Resources.bg, rec1);
            _g.DrawImage(Resources.bg, rec2);
            //画飞机
            _plane.Draw(_g);
            //画血条
            _plane.DrawBloodLevel(_g);
            //画敌人
            foreach (var _enemy in Enemies)
            {
                _enemy.Draw(_g);
            }
            //画子弹
            foreach (var bullet in Bullets)
            {
                bullet.Draw(_g);
            }
            //画爆炸
            foreach (var bomb in Bombs)
            {
                bomb.Draw(_g);
            }
            //画到主图上
            g.DrawImage(img, new Rectangle(new Point(0, 0), size));
        }
        public void KeyDown(string key)
        {
            if (key == "Space")
            {
                //按下"Space"发射子弹
                if ((DateTime.Now - lastBulletTime).TotalSeconds >= 1)
                {
                    //保证一秒内只能发射一颗bullet避免卡bug
                    Bullet bullet = new Bullet(new Rectangle(GetBulletLocation(), new Size(25, 80)));
                    Bullets.Add(bullet);
                    // 更新上次发射子弹的时间为后面这次发射子弹的时间
                    lastBulletTime = DateTime.Now;
                }
            }
            //按"A""W""S""D"控制飞机移动
            _plane.KeyDown(key);
        }
    }
}

