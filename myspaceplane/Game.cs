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
using System.Linq.Expressions;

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
        public int Score = 0;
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
        //初始化爆炸
        private Bomb bomb;
        //自义定爆炸属性
        private List<Bomb> Bombs { get; set; }
        //初始化爆炸集合
        private Point[] _bombPoints;
        //自义定时钟属性
        public System.Timers.Timer Timer { get; set; }
        //定义委托
        public delegate void GameChanged();
        //定义事件
        public event GameChanged gameChanged;
        //设置背景图的位置
        private int backgroundY = 0;
        //关联子弹和被其打到的敌人
        private Dictionary<Bullet, Enemy> HitEnemies = new Dictionary<Bullet, Enemy>();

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
            int enemyX = new Random().Next(60, GameWidth - 60);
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
            return Point.Empty;
        }
       private Point GetBombLocation(Enemy hitEnemy)
        {
            // 爆炸出现的位置在被打到的敌人的下方的函数
            int bombX = hitEnemy.Rectangle.X-50;
            int bombY = hitEnemy.Rectangle.Y-80;
            return new Point(bombX, bombY);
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
            Bombs = new List<Bomb>();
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
            List<Bomb> bombsBack = new List<Bomb>();
            //对子弹
            foreach (var bullet in Bullets.ToList())
            {
                bullet.Move(new Size(GameWidth, GameHeight));
                if (bullet.Rectangle.Bottom < 0)
                {
                    // 子弹底部超出边界时回收
                    bulletsBack.Add(bullet);
                }
                foreach (var _enemy in Enemies.ToList())
                {
                    if (bullet.Rectangle.IntersectsWith(_enemy.Rectangle))
                    {
                        //子弹和敌人相撞时回收子弹和敌人,产生爆炸
                        bulletsBack.Add(bullet);
                        enemiesBack.Add(_enemy);
                        HitEnemies[bullet] = _enemy;                      
                        Score += 20;
                    }
                }
            }
            //对子弹B
            foreach (var bulletB in BulletsB.ToList())
            {
                //子弹B移动
                bulletB.Move(new Size(GameWidth, GameHeight));
                if (bulletB.Rectangle.Top > 700)
                {
                    // 子弹B顶部超出边界时回收
                    bulletsBBack.Add(bulletB);
                }
                foreach (var _enemy in Enemies.ToList())
                {
                    if (bulletB.Rectangle.IntersectsWith(_plane.Rectangle))
                    {
                        //子弹B和飞机相撞时回收子弹B
                        bulletsBBack.Add(bulletB);
                        //飞机扣血
                        _plane.DecreaseBloodLevel(10);
                    }
                }
            }
            if (DateTime.Now > lastBulletBTime&&Enemies.Count!=0)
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
            foreach (var _enemy in Enemies.ToList())
            {
                //敌人移动
                _enemy.Move(new Size(GameWidth, GameHeight));
                if (_enemy.Rectangle.Top > 700)
                {
                    // 敌人顶部超出边界回收
                    enemiesBack.Add(_enemy);
                    //飞机扣血
                    _plane.DecreaseBloodLevel(10);
                    //检查游戏是否结束
                    CheckGameOver(0);
                }
                if (_enemy.Rectangle.IntersectsWith(_plane.Rectangle))
                {
                    // 敌人和飞机相撞回收
                    enemiesBack.Add(_enemy);
                    //飞机扣血
                    _plane.DecreaseBloodLevel(10);
                    //检查游戏是否结束
                    CheckGameOver(0);
                }
            }
            //对敌人A
            if (Score >= 200 && _enemyA == null)
            {
                //得到敌人A位置
                _enemyA = new EnemyA(GameWidth, GameHeight);
            }
            if (_enemyA != null)
            {
                //敌人A移动
                _enemyA.Move(new Size(GameWidth, GameHeight));
                if (_plane.Rectangle.IntersectsWith(_enemyA.Rectangle) || _enemyA.Rectangle.Top > 700)
                {
                    //飞机和敌人A相撞时候或敌人A离开游戏屏幕时候检查游戏是否结束
                    CheckGameOver(0);
                }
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
                foreach (var bulletA in BulletsA.ToList())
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
                        //子弹A和飞机相撞时回收子弹A
                        bulletsABack.Add(bulletA);
                        //飞机扣血
                        _plane.DecreaseBloodLevel(10);
                        //检查游戏是否结束
                        CheckGameOver(0);
                    }
                }
                foreach (var bullet in Bullets.ToList())
                {
                    if (bullet.Rectangle.IntersectsWith(_enemyA.Rectangle))
                    {
                        //子弹和敌人A相撞时回收子弹
                        bulletsBack.Add(bullet);
                        //敌人A扣血
                        _enemyA.DecreaseBloodLevelA(10);
                        //检查游戏是否结束
                        CheckGameOver(0);
                    }
                    foreach (var bulletA in BulletsA.ToList())
                    {
                        if (bullet.Rectangle.IntersectsWith(bulletA.Rectangle))
                        {
                            //子弹A和子弹相撞时回收子弹和子弹A，防止子弹A继续追踪
                            bulletsBack.Add(bullet);
                            bulletsABack.Add(bulletA);
                        }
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
            foreach (var bulletBack in bulletsBack.ToList())
            {
                Bullets.Remove(bulletBack);
            }
            //子弹A回收
            foreach (var bulletABack in bulletsABack.ToList())
            {
                BulletsA.Remove(bulletABack);
            }
            //子弹B回收
            foreach (var bulletBBack in bulletsBBack.ToList())
            {
                BulletsB.Remove(bulletBBack);
            }           
            //敌人回收
            foreach (var enemyBack in enemiesBack.ToList())
            {
                Enemies.Remove(enemyBack);
            }
            //子弹打到敌人产生爆炸
            foreach (var hitBulletEnemyPair in HitEnemies)
            {
                var hitBullet = hitBulletEnemyPair.Key;
                var hitEnemy = hitBulletEnemyPair.Value;
                Bomb bomb = new Bomb(new Rectangle(GetBombLocation(hitEnemy), new Size(250, 250)));
                Bombs.Add(bomb);
            }
            //爆炸回收
            foreach (var bombBack in bombsBack.ToList())
            {
                Bombs.Remove(bombBack);
            }
            //爆炸定时
            foreach (var bomb in Bombs.ToList())
            {
                bomb.TimerTick();
                if (bomb.IsAlive==false)
                {
                    bombsBack.Remove(bomb);
                }
            }
            //清空被打到的敌人
            HitEnemies.Clear();
            //通知form游戏改变了
            gameChanged();
            this.Timer.Start();
        }

        /// <summary>
        /// 判断游戏是否结束
        /// </summary>
        /// <returns></returns>
        public int CheckGameOver(int num)
        {
            if (_plane.BloodLevel <= 0)
            {
                //当飞机被击败时游戏结束
                return 1;
            }
            if (_enemyA != null)
            {
                if (_enemyA.BloodLevelA <= 0)
                {
                    //当敌人A被击败时游戏结束
                    return 2;
                }
                if (_plane.Rectangle.IntersectsWith(_enemyA.Rectangle) || _enemyA.Rectangle.Top > 700)
                {
                    //当飞机和敌人A相撞或敌人A离开游戏界面时游戏结束
                    return 1;
                }
            }
            return 0;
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
            foreach (var bullet in Bullets.ToList())
            {
                bullet.Draw(_g);
            }
            //画子弹A
            foreach (var bulletA in BulletsA.ToList())
            {
                bulletA.Draw(_g);
            }
            //画子弹B
            foreach (var bulletB in BulletsB.ToList())
            {
                if (_enemy != null)
                {
                    bulletB.Draw(_g);
                }
            }
            //画血条
            _plane.DrawBloodLevel(_g);
            if (_enemyA != null)
            {
                _enemyA.DrawBloodLevelA(_g);
            }
            //画敌人
            foreach (var _enemy in Enemies.ToList())
            {
                _enemy.Draw(_g);
            }
            if (_enemyA != null)
            {
                _enemyA.Draw(_g);
            }
            //画爆炸
            foreach (var bomb in Bombs.ToList())
            {
                if (bomb.IsAlive)
                {
                    bomb.Draw(_g);
                }
            }
            //显示得分和提示语
            //字体
            Font font = new Font("黑体", 20);
            Font fontword = new Font("黑体", 15);
            //字体颜色
            Brush brush = Brushes.Black;
            //得分
            string text = $"Scores:{Score}";
            //提示语
            string textword1 = "一大波敌人正在来临...";
            string textword2 = "你需要击败Boss取得胜利!";
            //位置
            PointF location = new PointF(20, 20);
            PointF locationword = new PointF(20, 60);
            //画出得分和提示语
            _g.DrawString(text, font, brush, location);
            if (_enemyA == null)
            {
                _g.DrawString(textword1, fontword, brush, locationword);
            }
            if (_enemyA != null)
            {
                _g.DrawString(textword2, fontword, brush, locationword);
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

