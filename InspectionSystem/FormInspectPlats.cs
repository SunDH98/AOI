using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem
{
    public partial class FormInspectPlats : Form
    {
        public FormInspectPlats()
        { 
            InitializeComponent();

            string[] platType = Enum.GetNames(typeof(InspectPlatType));
            this.ProductName = "1N41B";
            this.Text = ProductName;
            this.ProductBasePath = "z:\\Products";
            TabPage tabPage;
            foreach (var item in platType)
            {
                tabPage = new TabPage();
                tabPage.Text = item;
                InspectPlatType inspectPlatType;
                Enum.TryParse(item, out inspectPlatType);

                DefectFlow defectFlow = new DefectFlow(ProductName, ProductBasePath, inspectPlatType);
                defectFlow.Dock = DockStyle.Fill;
                defectFlow.Show();
                tabPage.Controls.Add(defectFlow);
                tbc_inspectPlat.TabPages.Add(tabPage);
            }
        }




        /// <summary>
        /// 统计监测算法有多少种类
        /// </summary>
        Action<List<string>,List<string>> A_updateInspectMethType;

        /// <summary>
        /// 更新晶粒间距信息
        /// </summary>
        Action<int,int,int,int> A_updateCryDistance;

        string ProductName;
        string ProductBasePath;
        public FormInspectPlats(string ProductName,string ProductBasePath,Action<List<string>,List<string>> updateInspectMethType)
        {
            InitializeComponent();

            string[] platType = Enum.GetNames(typeof(InspectPlatType));
            this.ProductName = ProductName;
            this.Text = ProductName;
            this.ProductBasePath = ProductBasePath;
            TabPage tabPage;
            foreach (var item in platType)
            {
                tabPage = new TabPage();
                tabPage.Text = item;
                InspectPlatType inspectPlatType;
                Enum.TryParse(item, out inspectPlatType);
                DefectFlow defectFlow = new DefectFlow(ProductName, ProductBasePath, inspectPlatType, null);
                defectFlow.Dock = DockStyle.Fill;
                defectFlow.Show();
                tabPage.Controls.Add(defectFlow);
                tbc_inspectPlat.TabPages.Add(tabPage);
            }
            A_updateInspectMethType += updateInspectMethType;
           
        }
        public FormInspectPlats(string ProductName, string ProductBasePath, Action<List<string>,List<string>> updateInspectMethType, Action<int, int, int, int> updateCryDistance)
        {
            InitializeComponent();

            string[] platType = Enum.GetNames(typeof(InspectPlatType));
            this.ProductName = ProductName;
            this.Text = ProductName;
            this.ProductBasePath = ProductBasePath;
            TabPage tabPage;
            foreach (var item in platType)
            {
                tabPage = new TabPage();
                tabPage.Text = item;
                InspectPlatType inspectPlatType;
                Enum.TryParse(item, out inspectPlatType);
                DefectFlow defectFlow = new DefectFlow(ProductName, ProductBasePath, inspectPlatType, UpdateCryDistance);
                defectFlow.Dock = DockStyle.Fill;
                defectFlow.Show();
                tabPage.Controls.Add(defectFlow);
                tbc_inspectPlat.TabPages.Add(tabPage);
            }
            if (updateInspectMethType!=null)
            {
                A_updateInspectMethType += updateInspectMethType;
            }
            if (updateCryDistance!=null)
            {
                A_updateCryDistance += updateCryDistance;
            }
         
        }

        private void UpdateCryDistance(int width,int height,int rowD,int colD)
        {
            if (A_updateCryDistance!=null)
            {
                A_updateCryDistance(width, height, rowD, colD);
            }
        }

        private void FormInspectPlats_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                for (int i = 0; i < tbc_inspectPlat.TabPages.Count; i++)
                {
                    tbc_inspectPlat.TabPages[i].Controls[0].Controls[0].Dispose();
                    tbc_inspectPlat.TabPages[i].Dispose();
                }


                string[] strs = Enum.GetNames(typeof(InspectPlatType));
                List<string> methType = new List<string>();
                List<string> methBin = new List<string>();
                string mes;
                foreach (string stritem in strs)
                {
                    VisionInspectPlat inspectPlat = new VisionInspectPlat(ProductBasePath, ProductName, (InspectPlatType)Enum.Parse(typeof(InspectPlatType), stritem));
                    if (!inspectPlat.IsInitFinish(out mes))
                    {
                        MessageBox.Show("初始化失败:" + mes);
                        break;
                    }
                    List<VisionInspectItem> unUseItems = inspectPlat.InspectItems.Where(s => !s.inspectItemParam.UseToInspect).ToList();
                    if (unUseItems != null)
                    {
                        foreach (var item in unUseItems)
                        {
                            inspectPlat.InspectItems.Remove(item);

                        }
                    }
                    List<VisionInspectItem> items = inspectPlat.InspectItems.Where(s => s.inspectItemParam.SubInspectItem).ToList();
                    if (items != null)
                    {
                        foreach (var item in items)
                        {
                            inspectPlat.InspectItems.Remove(item);

                        }
                    }
                    inspectPlat.InspectItems.AddRange(items);
                    inspectPlat.InspectItems.AddRange(unUseItems);
                    inspectPlat.inspectPlatParam.InspectItems.Clear();
                    foreach (var item in inspectPlat.InspectItems)
                    {
                        inspectPlat.inspectPlatParam.InspectItems.Add(item.InspectItemName);
                    }

                    inspectPlat.SaveParam();
                    //用来统计检测算法的种类有多少
                    methType.AddRange(inspectPlat.GetInspectMethList());
                    methBin.AddRange(inspectPlat.GetInspectMethBinList());
                }
                if (A_updateInspectMethType != null)
                {
                    A_updateInspectMethType(methType, methBin);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
         
        }

        private void btn_imgReduce_Click(object sender, EventArgs e)
        {
            try
            {
                FormImgReduced formImgReduced = new FormImgReduced();
                formImgReduced.ShowDialog();
            }
            catch (Exception)
            {

            }
           
        }

        private void FormInspectPlats_FormClosed(object sender, FormClosedEventArgs e)
        {
            A_updateInspectMethType = null;
            A_updateCryDistance = null;

            for (int i = 0; i < tbc_inspectPlat.TabPages.Count; i++)
            {
                TabPage tabPage = tbc_inspectPlat.TabPages[i];
                tbc_inspectPlat.TabPages.Remove(tabPage);
                tabPage.Dispose();
            }
            GC.Collect();
        }
    }
}
