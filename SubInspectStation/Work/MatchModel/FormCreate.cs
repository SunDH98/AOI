using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SubInspectStation.Work.MatchModel
{
    public partial class FormCreate : Form
    {
        public FormCreate(CModelManage obj)
        {
            InitializeComponent ();
            ModelManage = obj;
            ho_Image = ModelManage.m_hoModelImage;
            ho_ModelRegion = ModelManage.m_hoModelRegion;
            ho_SearchRegion = ModelManage.m_hoSearchRegion;
            list_hoPreInstallRegion = ModelManage.m_ListHoPreInstallRegion;
            //绑定模板参数属性表
            propertyGrid_ModelParam.SelectedObject = ModelManage.m_ModelParam;
            Init();
        }
        
        HObject ho_Image = new HObject ();
        HObject ho_ModelRegion = new HObject ();
        List<HObject> list_hoPreInstallRegion = new List<HObject> ();
        HObject ho_SearchRegion = new HObject ();
        DrawType emDrawType = DrawType.Rect1;

        public CModelManage ModelManage = new CModelManage ();

        enum DrawType 
        {
            Rect1,
            Circle,
            Rect2,
            Ellipse,
        }
        void Init()
        {
            //初始化控件
            comboBox_DrawType.SelectedIndex = (int)emDrawType;
            try
            {
                //显示当前的模板
                if (ModelManage != null)
                {
                    if (ho_Image != null && ho_Image.IsInitialized () != false)
                    {
                        hWindow_Final1.DispImage (ho_Image);
                    }
                    HOperatorSet.SetDraw (hWindow_Final1.HalconWindow, "margin");
                    if (ho_ModelRegion != null && ho_ModelRegion.IsInitialized () != false)
                    {
                        hWindow_Final1.DispObj (ho_ModelRegion, "red");
                    }
                    if(ho_SearchRegion != null && ho_SearchRegion.IsInitialized() != false)
                    {
                        hWindow_Final1.DispObj(ho_SearchRegion, "yellow");
                    }
                    for (int i = 0; i < list_hoPreInstallRegion.Count; i++)
                    {
                        if (list_hoPreInstallRegion[i] != null && list_hoPreInstallRegion[i].IsInitialized () != false)
                            hWindow_Final1.DispObj (list_hoPreInstallRegion[i], "blue");
                    }
                    HTuple hv_ModelID;
                    ModelManage.GetModelID (out hv_ModelID);
                    if (hv_ModelID != null)
                    {
                        HObject ho_Xld, ho_region;
                        HOperatorSet.GetShapeModelContours (out ho_Xld, hv_ModelID, 1);
                        HOperatorSet.GenRegionContourXld (ho_Xld, out ho_region, "filled");
                        hWindow_Final1.DispObj (ho_region, "green");
                        ho_region.Dispose();
                        ho_Xld.Dispose();
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show ("初始化界面失败，异常信息::" + ex.ToString ());
            }

        }

        private void hWindow_Final1_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent (DataFormats.FileDrop))
                {
                    string[] strs = (string[])e.Data.GetData (DataFormats.FileDrop);
                    if (strs.Length > 0)
                    {
                        if (ho_Image != null)
                            ho_Image.Dispose();
                        HOperatorSet.ReadImage (out ho_Image, strs[0]);

                        hWindow_Final1.DispImage (ho_Image);
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show (ex.StackTrace + ex.Message);
            }
        }

        private void hWindow_Final1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent (DataFormats.Bitmap, true) || e.Data.GetDataPresent (DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

       

        private void button_InspectModel_Click(object sender, EventArgs e)
        {
            if (ho_Image == null || ho_Image.IsInitialized () == false)
                return;
            hWindow_Final1.ClearROI();
            HObject hoModelRegion;
            ModelManage.InspectModel (ho_Image, ho_ModelRegion, out hoModelRegion);
            hWindow_Final1.DispObj (hoModelRegion);
            hoModelRegion.Dispose();
        }

        private void button_CreateModel_Click(object sender, EventArgs e)
        {
            if (ho_Image == null || ho_Image.IsInitialized () == false)
                return;
            if (ho_ModelRegion == null || ho_ModelRegion.IsInitialized () == false)
                return;
            Stopwatch stpch = new Stopwatch ();
            stpch.Start ();
            bool bret = ModelManage.CreateModel (ho_Image, ho_ModelRegion);
            stpch.Stop ();
            label1.Text = "创建模板耗时::" + stpch.ElapsedMilliseconds.ToString ();
            if (bret == true)
            {
                MessageBox.Show ("创建模板成功");
            }
            else {
                MessageBox.Show ("创建模板失败");
            }
        }

        private void button_Test_Click(object sender, EventArgs e)
        {
            if (ho_Image == null || ho_Image.IsInitialized () == false)
                return;
            HTuple rows, cols, angles, scores;
            Stopwatch stpch = new Stopwatch ();
            stpch.Start ();
            bool bret = ModelManage.FindModel (ho_Image, out rows, out cols, out angles, out scores);
            stpch.Stop ();
            label1.Text = "找模板耗时::" + stpch.ElapsedMilliseconds.ToString();
            
            if(bret == false)
            {
                MessageBox.Show ("找模板失败");
                return;
            }
            List<HObject> list_Region = new List<HObject> ();
            hWindow_Final1.ClearROI ();
            for(int i = 0; i < rows.Length; i++)
            {
                HTuple hom2dMatric;
                HObject hoRegion;
                ModelManage.GenHomMatrix (rows[i], cols[i], angles[i], out hom2dMatric);
                HOperatorSet.AffineTransRegion (ho_ModelRegion, out hoRegion, hom2dMatric, "nearest_neighbor");
                list_Region.Add(hoRegion);
                hWindow_Final1.DispObj(hoRegion, "red");
                for (int j = 0; j < list_hoPreInstallRegion.Count; j++)
                {
                    HOperatorSet.AffineTransRegion(list_hoPreInstallRegion[j], out hoRegion, hom2dMatric, "nearest_neighbor");
                    list_Region.Add(hoRegion);
                    hWindow_Final1.DispObj(hoRegion, "red");
                }
                //hoRegion.Dispose();
                hom2dMatric.Dispose ();
            }
            HObject searchRegion = null;
            ModelManage.GetSearchRegion(out searchRegion);
            hWindow_Final1.DispObj(searchRegion);

            for(int i = 0; i < list_Region.Count; i++)
            {
                list_Region[i].Dispose ();
            }
        }

        private void button_ReadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog ();
            //dlg.InitialDirectory = "c:\\";
            dlg.Filter = "图片|*.*|bmp|*.bmp|jpg|*.jpg|png|*.png";
            if(dlg.ShowDialog() == DialogResult.OK)
            {
                if (ho_Image != null)
                    ho_Image.Dispose();
                HOperatorSet.ReadImage (out ho_Image, dlg.FileName);
                hWindow_Final1.DispImage(ho_Image);
            }
        }
        private void comboBox_DrawType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //矩形
            //圆形
            //斜矩形
            //椭圆形
            int nIndex = comboBox_DrawType.SelectedIndex;
            switch ((DrawType)nIndex)
            {
                case DrawType.Rect1:
                    emDrawType = DrawType.Rect1;
                    break;
                case DrawType.Circle:
                    emDrawType = DrawType.Circle;
                    break;
                case DrawType.Rect2:
                    emDrawType = DrawType.Rect2;
                    break;
                case DrawType.Ellipse:
                    emDrawType = DrawType.Ellipse;
                    break;
                default:
                    emDrawType = DrawType.Rect1;
                    break;
            }
        }
        private void button_DrawModel_Click(object sender, EventArgs e)
        {
            HObject ho_Region;
            hWindow_Final1.DrawModel = true;
            hWindow_Final1.ClearROI();
            hWindow_Final1.Focus();
            switch(emDrawType)
            {
                case DrawType.Rect1:
                    HTuple hv_Row1, hv_Col1, hv_Row2, hv_Col2;
                    HOperatorSet.DrawRectangle1 (hWindow_Final1.HalconWindow, out hv_Row1, out hv_Col1, out hv_Row2, out hv_Col2);
                    HOperatorSet.GenRectangle1 (out ho_Region, hv_Row1, hv_Col1, hv_Row2, hv_Col2);
                    break;
                case DrawType.Circle:
                    HTuple hv_Row, hv_Col, hv_Radius;
                    HOperatorSet.DrawCircle (hWindow_Final1.HalconWindow, out hv_Row, out hv_Col, out hv_Radius);
                    HOperatorSet.GenCircle (out ho_Region, hv_Row, hv_Col, hv_Radius);
                    break;
                case DrawType.Rect2:
                    HTuple row, col, phi, len1, len2;
                    HOperatorSet.DrawRectangle2 (hWindow_Final1.HalconWindow, out row, out col, out phi, out len1, out len2);
                    HOperatorSet.GenRectangle2 (out ho_Region, row, col, phi, len1, len2);
                    break;
                case DrawType.Ellipse:
                    HTuple Erow, Ecol, Ephi, ra, ba;
                    HOperatorSet.DrawEllipse (hWindow_Final1.HalconWindow, out Erow, out Ecol, out Ephi, out ra, out ba);
                    HOperatorSet.GenEllipse (out ho_Region, Erow, Ecol, Ephi, ra, ba);
                    break;
                default:
                    HTuple hv_Row21, hv_Col21, hv_Row22, hv_Col22;
                    HOperatorSet.DrawRectangle1 (hWindow_Final1.HalconWindow, out hv_Row21, out hv_Col21, out hv_Row22, out hv_Col22);
                    HOperatorSet.GenRectangle1 (out ho_Region, hv_Row21, hv_Col21, hv_Row22, hv_Col22);
                    break;
            }
            if (ModelManage.m_hoModelRegion != null)
                ModelManage.m_hoModelRegion.Dispose();
            ho_ModelRegion = ho_Region.Clone();
            ModelManage.m_hoModelRegion = ho_ModelRegion;
            if (ho_ModelRegion != null)
                hWindow_Final1.DispObj(ho_ModelRegion); 
            hWindow_Final1.DrawModel = false;
            if (ho_Region != null)
                ho_Region.Dispose();
        }

        private void button_DrawDetect_Click(object sender, EventArgs e)
        {
            foreach(HObject item in list_hoPreInstallRegion)
            {
                if (item != null)
                    item.Dispose();
            }
            list_hoPreInstallRegion.Clear ();
            HObject ho_Region;
            hWindow_Final1.DrawModel = true;
            hWindow_Final1.ClearROI();
            hWindow_Final1.Focus();
            switch (emDrawType)
            {
                case DrawType.Rect1:
                    HTuple hv_Row1, hv_Col1, hv_Row2, hv_Col2;
                    HOperatorSet.DrawRectangle1 (hWindow_Final1.HalconWindow, out hv_Row1, out hv_Col1, out hv_Row2, out hv_Col2);
                    HOperatorSet.GenRectangle1 (out ho_Region, hv_Row1, hv_Col1, hv_Row2, hv_Col2);
                    break;
                case DrawType.Circle:
                    HTuple hv_Row, hv_Col, hv_Radius;
                    HOperatorSet.DrawCircle (hWindow_Final1.HalconWindow, out hv_Row, out hv_Col, out hv_Radius);
                    HOperatorSet.GenCircle (out ho_Region, hv_Row, hv_Col, hv_Radius);
                    break;
                case DrawType.Rect2:
                    HTuple row, col, phi, len1, len2;
                    HOperatorSet.DrawRectangle2 (hWindow_Final1.HalconWindow, out row, out col, out phi, out len1, out len2);
                    HOperatorSet.GenRectangle2 (out ho_Region, row, col, phi, len1, len2);
                    break;
                case DrawType.Ellipse:
                    HTuple Erow, Ecol, Ephi, ra, ba;
                    HOperatorSet.DrawEllipse (hWindow_Final1.HalconWindow, out Erow, out Ecol, out Ephi, out ra, out ba);
                    HOperatorSet.GenEllipse (out ho_Region, Erow, Ecol, Ephi, ra, ba);
                    break;
                default:
                    HTuple hv_Row21, hv_Col21, hv_Row22, hv_Col22;
                    HOperatorSet.DrawRectangle1 (hWindow_Final1.HalconWindow, out hv_Row21, out hv_Col21, out hv_Row22, out hv_Col22);
                    HOperatorSet.GenRectangle1 (out ho_Region, hv_Row21, hv_Col21, hv_Row22, hv_Col22);
                    break;
            }
            list_hoPreInstallRegion.Add(ho_Region.Clone());
            ModelManage.m_ListHoPreInstallRegion = list_hoPreInstallRegion;
            if (ho_Region != null)
                hWindow_Final1.DispObj(ho_Region);
            
            hWindow_Final1.DrawModel = false;
            if (ho_Region != null)
                ho_Region.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HObject ho_Region;
            hWindow_Final1.DrawModel = true;
            hWindow_Final1.ClearROI ();
            hWindow_Final1.Focus();
            switch (emDrawType)
            {
                case DrawType.Rect1:
                    HTuple hv_Row1, hv_Col1, hv_Row2, hv_Col2;
                    HOperatorSet.DrawRectangle1 (hWindow_Final1.HalconWindow, out hv_Row1, out hv_Col1, out hv_Row2, out hv_Col2);
                    HOperatorSet.GenRectangle1 (out ho_Region, hv_Row1, hv_Col1, hv_Row2, hv_Col2);
                    break;
                case DrawType.Circle:
                    HTuple hv_Row, hv_Col, hv_Radius;
                    HOperatorSet.DrawCircle (hWindow_Final1.HalconWindow, out hv_Row, out hv_Col, out hv_Radius);
                    HOperatorSet.GenCircle (out ho_Region, hv_Row, hv_Col, hv_Radius);
                    break;
                case DrawType.Rect2:
                    HTuple row, col, phi, len1, len2;
                    HOperatorSet.DrawRectangle2 (hWindow_Final1.HalconWindow, out row, out col, out phi, out len1, out len2);
                    HOperatorSet.GenRectangle2 (out ho_Region, row, col, phi, len1, len2);
                    break;
                case DrawType.Ellipse:
                    HTuple Erow, Ecol, Ephi, ra, ba;
                    HOperatorSet.DrawEllipse (hWindow_Final1.HalconWindow, out Erow, out Ecol, out Ephi, out ra, out ba);
                    HOperatorSet.GenEllipse (out ho_Region, Erow, Ecol, Ephi, ra, ba);
                    break;
                default:
                    HTuple hv_Row21, hv_Col21, hv_Row22, hv_Col22;
                    HOperatorSet.DrawRectangle1 (hWindow_Final1.HalconWindow, out hv_Row21, out hv_Col21, out hv_Row22, out hv_Col22);
                    HOperatorSet.GenRectangle1 (out ho_Region, hv_Row21, hv_Col21, hv_Row22, hv_Col22);
                    break;
            }
            if (ModelManage.m_hoSearchRegion != null)
                ModelManage.m_hoSearchRegion.Dispose();
            ho_SearchRegion = ho_Region.Clone() ;
            ModelManage.m_hoSearchRegion = ho_SearchRegion;
            if (ho_SearchRegion != null)
                hWindow_Final1.DispObj (ho_SearchRegion);
            hWindow_Final1.DrawModel = false;
            if (ho_Region != null)
                ho_Region.Dispose();
        }

        private void FormCreate_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ho_Image != null)
                ho_Image.Dispose();

            this.Dispose();
        }
    }
}
