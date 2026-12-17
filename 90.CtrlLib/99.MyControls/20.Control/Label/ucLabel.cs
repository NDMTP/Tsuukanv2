using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CtrlLib.MyControls
{
    public partial class ucLabel : UserControl
    {

        public int Title_width { 
            get{ return label1.Width; } 
            set{ label1.Width = value; }
        }
        public ContentAlignment Title_TextAlign { 
            get{ return label1.TextAlign; } 
            set{ label1.TextAlign = value; }
        }
        public string Title_Text { 
            get{ return label1.Text; } 
            set{ label1.Text = value; }
        }
        public ContentAlignment TextAlign { 
            get{ return label2.TextAlign; } 
            set{ label2.TextAlign = value; }
        }
        public string Text { 
            get{ return label2.Text; } 
            set{ label2.Text = value; }
        }

        public ucLabel()
        {
            InitializeComponent();
            label1.Width = 100;
        }
    }
}
