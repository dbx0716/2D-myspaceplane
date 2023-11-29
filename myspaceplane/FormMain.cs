using System.Media;

namespace myspaceplane
{
    public partial class FormMain : Form
    {
        private bool gameIsRunning = false;
        private Game _game;
        private SoundPlayer soundPlayer;
        public FormMain()
        {
            InitializeComponent();
            //播放背景音乐
            soundPlayer = new SoundPlayer(Properties.Resources.music);
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            if (gameIsRunning)
            {
                //初始化游戏类
                _game = new Game();
                _game.gameChanged += Game_gameChanged;
            }
        }

        /// <summary>
        /// 游戏发生改变了
        /// </summary>
        private void Game_gameChanged()
        {
            if (_game != null)
            {
                int Num = _game.CheckGameOver(0);
                if (Num == 1)
                {
                    //显示游戏结束
                    MessageBox.Show($"Game Over!You lose!\n   Your score is {_game.Score}");
                    if (MessageBoxButtons.OK == 0)
                    //重置游戏
                    {
                        _game = new Game();
                        _game.gameChanged += Game_gameChanged;
                    }
                }
                if (Num == 2)
                {
                    //显示游戏结束
                    MessageBox.Show($"Game Over!You win!\n   Your score is {_game.Score}");
                    if (MessageBoxButtons.OK == 0)
                    //重置游戏
                    {
                        _game = new Game();
                        _game.gameChanged += Game_gameChanged;
                    }
                }
                //重绘游戏区域
                gameArea.Invalidate();
            }
        }
        private void gameArea_Paint(object sender, PaintEventArgs e)
        {
            if (_game != null)
            //游戏已经初始化了
            {
                _game.Draw(e.Graphics, this.gameArea.Size);
            }
        }
        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (_game != null)
            {
                _game.KeyDown(e.KeyCode.ToString());
                //重绘游戏区域
                gameArea.Invalidate();
            }
        }
        private void buttonstartgame_Click(object sender, EventArgs e)
        {
            //背景音乐循环播放
            soundPlayer.PlayLooping();
            if (!gameIsRunning)
            {
                //重置游戏
                _game = new Game();
                //重绘游戏区域
                gameArea.Invalidate();
                _game.gameChanged += Game_gameChanged;
                gameIsRunning = true;
            }
        }
        private void buttonaboutme_Click(object sender, EventArgs e)
        {
            Formaboutme form = new Formaboutme();
            form.ShowDialog();
        }
    }
}
