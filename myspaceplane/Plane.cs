using myspaceplane.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myspaceplane
{/// <summary>
/// 飞机
/// </summary>
    internal class Plane
    {
        public void Draw(Graphics g,Size size)
        {//画飞机
            Rectangle rec = new Rectangle(new Point(0, 0), size);
            g.DrawImage(Resources.plane,rec);
        }
       
    }
}