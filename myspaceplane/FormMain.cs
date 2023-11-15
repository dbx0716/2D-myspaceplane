
using System.Numerics;
using System.Windows.Forms;

namespace myspaceplane
{
    public partial class FormMain : Form
    {
        private const int objectSpeed = 5;
        private bool isMousePressed = false;

        private Game _game;
        public FormMain()
        {
            InitializeComponent();
            InitializeObject();
            InitializeMenu();
        }
        private void FormMain_Load(object sender, EventArgs e)
        {//初始化游戏类
            _game = new Game();
        }
        private void gameArea_Paint(object sender, PaintEventArgs e)
        {
            if (_game != null)//游戏已经初始化了
            {
                _game.Draw(e.Graphics, this.gameArea.Size);
            }

            void plane_Paint(object sender, PaintEventArgs e)
            {
                if (_game != null)
                {
                    _game.Draw(e.Graphics, this.plane.Size);
                }
            }
        }
        private void plane_MouseMove(object sender, MouseEventArgs e)
        {
            // 鼠标按下时，移动plane
            if (isMousePressed)
            {
                plane.Left += e.X - (plane.Width / 2);
                plane.Top += e.Y - (plane.Height / 2);
            }
        }
        private void InitializeObject()
        {
            // plane的拖动
            plane.MouseDown += (sender, e) => isMousePressed = true;
            plane.MouseUp += (sender, e) => isMousePressed = false;
            plane.MouseMove += plane_MouseMove;
        }
        private void InitializeMenu()
        {
            // 创建MenuStrip和ToolStripMenuItem
            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem startGameMenuItem = new ToolStripMenuItem("开始游戏");
            // 为开始游戏菜单项添加点击事件
            startGameMenuItem.Click += StartGameMenuItem_Click;
            // 将菜单项添加到MenuStrip
            menuStrip.Items.Add(startGameMenuItem);
            // 将MenuStrip设置为菜单
            this.MainMenuStrip = menuStrip;
        }
        private void StartGameMenuItem_Click(object sender, EventArgs e)
        {
            // 开始游戏提示        
            if (isMousePressed)
            {
                MessageBox.Show("游戏开始！");
                menuStrip.Visible = false;
            }
        }
        private void plane_Click(object sender, PaintEventArgs e)
        {
        }
        
    }
}