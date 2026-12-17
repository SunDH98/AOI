using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageConvertCenter
{
    public partial class FormImgConvertParam : Form
    {
        public FormImgConvertParam(List<ImageConvetHelperParam> imageConvetHelperParam)
        {
            InitializeComponent();
            this.imageConvetHelperParam = imageConvetHelperParam;
            tbc_converters.TabPages.Clear();

            int index = 0;
            foreach (var item in imageConvetHelperParam)
            {
                TabPage tabPage=new TabPage("转码"+index);
               
                PropertyGrid propertyGrid = new PropertyGrid();
                propertyGrid.Dock = DockStyle.Fill;
                propertyGrid.SelectedObject = item;
                tabPage.Controls.Add(propertyGrid);
                tbc_converters.TabPages.Add(tabPage);
                index++;
            }
        }
        public FormImgConvertParam()
        {
            InitializeComponent();
        }
        List< ImageConvetHelperParam> imageConvetHelperParam;

        private void button1_Click(object sender, EventArgs e)
        {
            ImageConvertCenter.ImageConvertHelper.Save();
        }

        private void FormImgConvertParam_FormClosing(object sender, FormClosingEventArgs e)
        {
            for (int i = 0; i < tbc_converters.TabPages.Count; i++)
            {
                tbc_converters.TabPages[i].Dispose();
            }
            tbc_converters.TabPages.Clear();
        }
    }
}
