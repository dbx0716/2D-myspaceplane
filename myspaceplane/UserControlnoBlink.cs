using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myspaceplane
{
    public partial class UserControlnoBlink : UserControl
    {
        public UserControlnoBlink()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer 
                | ControlStyles.ResizeRedraw |
                ControlStyles.AllPaintingInWmPaint,true
                );
        }

        private void UserControlnoBlink_Load(object sender, EventArgs e)
        {

        }
    }
}
