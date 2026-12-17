using CTCPSocket;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IntranetReader
{
    public partial class MesTCP : Form
    {
        public MesTCP(CTCPSever tcp)
        {
            InitializeComponent();
            mTcp = tcp;
        }

        CTCPSever mTcp;
        private void Button1_Click(object sender, EventArgs e)
        {
            ServerDemo.ServerDemo dlg = new ServerDemo.ServerDemo(mTcp);           
            dlg.ShowDialog();

        }
    }
}
