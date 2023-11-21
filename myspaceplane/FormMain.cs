namespace myspaceplane
{
    public partial class FormMain : Form
    {
        private Game? _game;
        public FormMain()
        {
            InitializeComponent();
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            //初始化游戏类
            _game = new Game();
            _game.gameChanged += Game_gameChanged;

        }
        private void Game_gameChanged(string message1, string message2)
        {
            if (_game != null)
            {
                this.lblMessage.Text = message1;
                this.BloodLevellabel.Text = message2;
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
                gameArea.Invalidate();
            }
        }


    }
}
