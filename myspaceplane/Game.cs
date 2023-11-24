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
using static System.Reflection.Metadata.BlobBuilder;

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
        //初始化分数
        private int Score = 0;
        private Random rnd { get; set; }
        //初始化飞机
        private Plane _plane;
        //得到keydown事件前飞机的位置
        private Point _planePosition;
        //初始化子弹
        private Bullet bullet;
        private BulletA bulletA;
        private BulletB bulletB;
        //自义定子弹属性
        private List<Bullet> Bullets { get; set; }
        private List<BulletA> BulletsA { get; set; }
        private List<BulletB> BulletsB { get; set; }
        //初始化子弹集合
        private Point[] _bulletPoints;
        private Point[] _bulletAPoints;
        private Point[] _bulletBPoints;
        //初始化子弹上一次发射的时间
        private DateTime lastBulletTime;
        private DateTime lastBulletATime;
        private DateTime lastBulletBTime;
        //初始化敌人
        private Enemy _enemy;
        private EnemyA _enemyA;
        //自义定敌人属性
        private List<Enemy> Enemies { get; set; }
        //初始化敌人集合
        private Point[] _enemyPoints;
        //初始化敌人上一次出现的时间
        private DateTime lastEnemyTime;

        //自义定时钟属性
        private System.Timers.Timer Timer { get; set; }
        //定义委托
        public delegate void GameChanged(string message);
        //定义事件
        public event GameChanged gameChanged;
        //设置背景图的位置
        private int backgroundY = 0;
        private Label scoreLabel = new Label();
        private Point GetBulletLocation()
        {
            //子弹出现的位置在飞机的上方的函数
            int bulletX = _plane.Rectangle.X + (_plane.Rectangle.Width / 2) - 15;
            int bulletY = _plane.Rectangle.Y - 80;
            bullet = new Bullet(new Rectangle(bulletX, bulletY, 25, 80));
            return new Point(bulletX, bulletY);
        }
        private Point GetEnemyLocation()
        {
            //随机在顶部产生敌人的函数
            int enemyX = new Random().Next(0, GameWidth - 60);
            int enemyY = 0;
            return new Point(enemyX, enemyY);
        }
        private Point GetBulletALocation(Point _planePosition)
        {
            //子弹出现的位置在敌人的下方的函数
            int bulletAX = _enemyA.Rectangle.X + (_enemyA.Rectangle.Width / 2) - 15;
            int bulletAY = _enemyA.Rectangle.Y + 90;
            bulletA = new BulletA(new Rectangle(bulletAX, bulletAY, 25, 50), _plane);
            return new Point(bulletAX, bulletAY);
        }
        private Point GetBulletBLocation()
        {
            if (_enemy != null)
            {
                //子弹B出现的位置在敌人的下方的函数
                int bulletBX = _enemy.Rectangle.X + (_enemy.Rectangle.Width / 2) - 15;
                int bulletBY = _enemy.Rectangle.Y + 90;
                bulletB = new BulletB(new Rectangle(bulletBX, bulletBY, 20, 40));
                return new Point(bulletBX, bulletBY);
            }
            return  Point.Empty;
        }

        public Game()
        {
            rnd = new Random();
            //初始化飞机位置
            _plane = new Plane(GameWidth, GameHeight);
            //初始化子弹位置
            _bulletPoints = new Point[]
        {
             GetBulletLocation()
         };
            Bullets = new List<Bullet>();
            BulletsA = new List<BulletA>();
            BulletsB = new List<BulletB>();
            Enemies = new List<Enemy>();
            //初始化敌人产生的时间是游戏开始后第一秒
            lastEnemyTime = DateTime.Now.AddSeconds(1);
            //初始化时钟
            Timer = new System.Timers.Timer();
            Timer.Elapsed += Timer_Elapsed;
            Timer.Start();
        }
        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            this.Timer.Stop();
            List<Bullet> bulletsBack = new List<Bullet>();
            List<BulletA> bulletsABack = new List<BulletA>();
            List<BulletB> bulletsBBack = new List<BulletB>();
            List<Enemy> enemiesBack = new List<Enemy>();
            //对子弹
            foreach (var bullet in Bullets)
            {
                bullet.Move(new Size(GameWidth, GameHeight));
                if (bullet.Rectangle.Bottom < 0)
                {
                    // 子弹底部超出边界时回收
                    bulletsBack.Add(bullet);
                }
                foreach (var _enemy in Enemies)
                {
                    if (bullet.Rectangle.IntersectsWith(_enemy.Rectangle))
                    {
                        //子弹和敌人相撞时回收子弹和敌人
                        bulletsBack.Add(bullet);
                        enemiesBack.Add(_enemy);
                        Score += 20;
                    }
                }
            }
            foreach (var bulletB in BulletsB)
            {
                bulletB.Move(new Size(GameWidth, GameHeight));
                if (bulletB.Rectangle.Top > 700)
                {
                    // 子弹B顶部超出边界时回收
                    bulletsBBack.Add(bulletB);
                }
                foreach (var _enemy in Enemies)
                {
                    if (bulletB.Rectangle.IntersectsWith(_plane.Rectangle))
                    {
                        //子弹B和飞机相撞时回收子弹B，飞机扣血
                        bulletsBBack.Add(bulletB);
                        _plane.DecreaseBloodLevel(10);
                    }
                }
            }
            if (DateTime.Now > lastBulletBTime)
            {
                {
                    //得到子弹B位置
                    BulletB bulletB = new BulletB(new Rectangle(GetBulletBLocation(), new Size(20, 40)));
                    //产生子弹B
                    BulletsB.Add(bulletB);
                    // 更新上次发射子弹B的时间为后面这次发射子弹B的时间
                    lastBulletBTime = DateTime.Now;
                }
                //敌人每三秒定位攻击飞机一次
                lastBulletBTime = DateTime.Now.AddSeconds(3);
            }
            //对敌人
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
                }
            }
            //对敌人A
            if (Score >= 200 && _enemyA == null)
            {
                _enemyA = new EnemyA(GameWidth, GameHeight);
            }
            if (_enemyA != null)
            {
                //敌人A移动
                _enemyA.Move(new Size(GameWidth, GameHeight));

                if (DateTime.Now > lastBulletATime)
                {
                    {
                        //得到飞机位置
                        _planePosition = _plane.GetPosition();
                        Point bulletALocation = GetBulletALocation(_planePosition);
                        //得到子弹A位置
                        BulletA bulletA = new BulletA(new Rectangle(bulletALocation, new Size(25, 50)), _plane);
                        //产生子弹
                        BulletsA.Add(bulletA);
                        // 更新上次发射子弹的时间为后面这次发射子弹的时间
                        lastBulletATime = DateTime.Now;
                    }
                    //敌人A每五秒定位攻击飞机一次
                    lastBulletATime = DateTime.Now.AddSeconds(5);
                }
                foreach (var bulletA in BulletsA)
                {
                    //子弹移动
                    bulletA.Move(new Size(GameWidth, GameHeight));
                    if (bulletA.Rectangle.Top > 700)
                    {
                        // 子弹底部超出边界时回收
                        bulletsABack.Add(bulletA);
                    }
                    if (bulletA.Rectangle.IntersectsWith(_plane.Rectangle))
                    {
                        //子弹A和飞机相撞时回收子弹A,飞机扣血
                        bulletsABack.Add(bulletA);
                        _plane.DecreaseBloodLevel(10);
                    }
                }
                foreach (var bullet in Bullets)
                {
                    if (bullet.Rectangle.IntersectsWith(_enemyA.Rectangle))
                    {
                        //子弹和敌人A相撞时回收子弹,并且敌人A扣血
                        bulletsBack.Add(bullet);
                        _enemyA.DecreaseBloodLevelA(10);
                    }
                }
            }
            //保证两秒生成一个敌人
            if (DateTime.Now > lastEnemyTime)
            {
                var kindOfEnemy = rnd.Next(1, 5);
                switch (kindOfEnemy)
                {
                    case 1:
                         _enemy = new Enemy1(new Rectangle(GetEnemyLocation(), new Size(120, 60)));
                        Enemies.Add(_enemy);
                        break;
                    case 2:
                         _enemy = new Enemy2(new Rectangle(GetEnemyLocation(), new Size(140, 50)));
                        Enemies.Add(_enemy);
                        break;
                    case 3:
                         _enemy = new Enemy3(new Rectangle(GetEnemyLocation(), new Size(110, 80)));
                        Enemies.Add(_enemy);
                        break;
                    case 4:
                         _enemy = new Enemy4(new Rectangle(GetEnemyLocation(), new Size(130, 80)));
                        Enemies.Add(_enemy);
                        break;
                    default:
                        break;
                }
                lastEnemyTime = DateTime.Now.AddSeconds(2);
            }
            //子弹回收
            foreach (var bulletBack in bulletsBack)
            {
                Bullets.Remove(bulletBack);
            }
            foreach (var bulletABack in bulletsABack)
            {
                BulletsA.Remove(bulletABack);
            }
            foreach (var bulletBBack in bulletsBBack)
            {
                BulletsB.Remove(bulletBBack);
            }
            //敌人回收
            foreach (var enemyBack in enemiesBack)
            {
                Enemies.Remove(enemyBack);
            }
            //通知form游戏改变了
            gameChanged($"Scores:{Score}");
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
            //画子弹
            foreach (var bullet in Bullets)
            {
                bullet.Draw(_g);
            }
            foreach (var bulletA in BulletsA)
            {
                bulletA.Draw(_g);
            }
            foreach (var bulletB in BulletsB)
            {
                bulletB.Draw(_g);
            }
            //画血条
            _plane.DrawBloodLevel(_g);
            if (_enemyA != null)
            {
                _enemyA.DrawBloodLevelA(_g);
            }
            //画敌人
            foreach (var _enemy in Enemies)
            {
                _enemy.Draw(_g);
            }
            if (_enemyA != null)
            {
                _enemyA.Draw(_g);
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

