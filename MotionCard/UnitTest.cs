using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MotionCard
{
    public partial class UnitTest : Form
    {

        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new UnitTest());

        }



        public UnitTest()
        {
            InitializeComponent();
        }

        private void UnitTest_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
    }
}
