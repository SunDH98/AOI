using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem
{
    public partial class FormSetMatchSearchRegion : Form
    {
        public FormSetMatchSearchRegion(HObject Image)
        {
            InitializeComponent();
            HOperatorSet.GenEmptyRegion(out SearchRegion);
        }

        HObject ho_Image;
        public HObject SearchRegion;

        public Action<HObject> A_updateSearchRegion;

        private void hWindow_main_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] strs = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (strs.Length > 0)
                    {
                        if (File.Exists(strs[0]))
                        {
                            if (ho_Image != null) ho_Image.Dispose();
                            HOperatorSet.ReadImage(out ho_Image, strs[0]);
                            hWindow_main.DispImage(ho_Image);
                        }
                        else
                        {
                            MessageBox.Show("图像文件不存在");
                        }
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void hWindow_main_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Bitmap, true) || e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void btn_drawAffineRegion_Click(object sender, EventArgs e)
        {
            try
            {

                HTuple hwindow = hWindow_main.HalconWindow;
                //使显示窗体获取焦点
                this.hWindow_main.Focus();

                hWindow_main.DispImage(ho_Image);

                HOperatorSet.SetColor(hwindow, "red");
                HOperatorSet.SetDraw(hwindow, "fill");


                HTuple row1, col1, row2, col2;
                //图像移动和缩放功能失效

                hWindow_main.DrawModel = true;
                HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

                hWindow_main.DrawModel = false;
                HObject itemArea;
                HOperatorSet.GenRectangle1(out itemArea, row1, col1, row2, col2);

                HObject tran;
                HOperatorSet.Union2(SearchRegion, itemArea, out tran);
                SearchRegion.Dispose();
                SearchRegion = tran;

                hWindow_main.DispObj(SearchRegion, Color.Blue);

                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
                itemArea.Dispose();


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_clearAffineRegion_Click(object sender, EventArgs e)
        {
            SearchRegion.Dispose();
            HOperatorSet.GenEmptyRegion(out SearchRegion);
        }

        private void btn_SaveRegion_Click(object sender, EventArgs e)
        {
            if (A_updateSearchRegion!=null)
            {
                A_updateSearchRegion(SearchRegion);
            }
        }
    }
}
