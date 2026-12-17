using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Xml;
using System.IO;
using HalconDotNet;
using System.Reflection;

namespace InspectionSystem
{
  
    public partial class DefectFlow : Form
    {
        public DefectFlow()
        {
            InitializeComponent();
            this.ProductName = "test2";
        }
        string ProductName;

        public DefectFlow(string ProductName,string ProductBasePath,InspectPlatType inspectPlatType)
        {
            InitializeComponent();
            this.TopLevel = false;
            this.ProductName = ProductName;
            this.inspectPlatType = inspectPlatType;
            this.ProductBasePath = ProductBasePath;
        }
        public DefectFlow(string ProductName, string ProductBasePath, InspectPlatType inspectPlatType,Action<int,int,int,int> updateCryDistance)
        {
            InitializeComponent();
            this.TopLevel = false;
            this.ProductName = ProductName;
            this.inspectPlatType = inspectPlatType;
            this.ProductBasePath = ProductBasePath;
            A_UpdateCryDistance += updateCryDistance;
        }
        public DefectFlow(VisionInspectPlat plat)
        {
            InitializeComponent();
            this.TopLevel = false;
            this.InspectPlat = plat;
        }
        Action<int, int, int, int> A_UpdateCryDistance;

        VisionInspectPlat InspectPlat;
        VisionInspectItem InspectItem;

        InspectPlatType inspectPlatType;

        string ProductBasePath;


        private bool FinishWork { get; set; } = false;
        public bool GetWorkState()
        {
            return FinishWork;
        }
        public void ResetWorkState()
        {
            FinishWork = false;
        }










        private void UpdateCryDistance(int width,int height,int rowD,int colD)
        {
            if (A_UpdateCryDistance!=null)
            {
                A_UpdateCryDistance(width, height, rowD, colD);
            }
        }

        /// <summary>
        /// 检测设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ImageDetectionSet1_Click(object sender, EventArgs e)
        {
            if (InspectItem == null)
            {
                MessageBox.Show("请选择检测项！");
                return;
            }

            FormItemsInspectParamSet formItemsInspectParamSet = new FormItemsInspectParamSet(InspectItem, InspectPlat);
            formItemsInspectParamSet.ShowDialog();

        }

        /// <summary>
        /// 分析设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ImageAnalysisSet1_Click(object sender, EventArgs e)
        {
        
            if (InspectItem == null)
            {
                MessageBox.Show("请选择检测项！");
                return;
            }


            FormItemsJudgeParamSet formItemsJudgeParamSet = new FormItemsJudgeParamSet(InspectItem, InspectPlat.platConfig);
            formItemsJudgeParamSet.ShowDialog();
        }
       
        private void PlayBackTest_Button_Click(object sender, EventArgs e)
        {

            PlayBackTest pl1 = new PlayBackTest(InspectPlat, UpdateCryDistance);
            pl1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormInspectMethManager obj = new FormInspectMethManager(InspectPlat);
            obj.Show();

        }

        private void ModelButton_Click(object sender, EventArgs e)
        {
            ModelMatch MF = new ModelMatch(InspectPlat);
            MF.Show();
        }

        private void DefectFlow_Load(object sender, EventArgs e)
        {
            if (InspectPlat == null)
            {
                InspectPlat = new VisionInspectPlat(ProductBasePath, ProductName, inspectPlatType);
            }

            string mes;
            if (!InspectPlat.IsInitFinish(out mes))
            {
                MessageBox.Show(mes);
            }

         
            foreach (var item in InspectPlat.InspectItems)
            {
                cbx_inspectItem.Items.Add(item.InspectItemName);
            }

            for (int i = 0; i < InspectPlat.InspectItems.Count; i++)
            {
                clbx_inspectItems.Items.Add(InspectPlat.InspectItems[i].InspectItemName);
                clbx_inspectItems.SetItemChecked(i, InspectPlat.InspectItems[i].inspectItemParam.UseToInspect);

                clbx_variaModel.Items.Add(InspectPlat.InspectItems[i].InspectItemName);
                clbx_variaModel.SetItemChecked(i, InspectPlat.InspectItems[i].inspectItemParam.UseVariationCompare);
            }

            for (int i = 0; i < InspectPlat.globalMatchMeths.Count; i++)
            {
                clbx_matchItems.Items.Add(InspectPlat.globalMatchMeths[i].Name);
                clbx_matchItems.SetItemChecked(i, InspectPlat.globalMatchMeths[i].GetMatchParam().IsUse);
            }

            ppgt_platParam.SelectedObject = InspectPlat.inspectPlatParam;
        }

        private void cbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str = cbx_inspectItem.SelectedItem.ToString();
            InspectPlat.GetInspectItem(str, out InspectItem);
        }

        private void btn_loadMatch_Click(object sender, EventArgs e)
        {
            FormMatchParam formMatchParam = new FormMatchParam(InspectPlat.globalMatchMeths);
            formMatchParam.ShowDialog();
        }



        private void DefectFlow_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }


        private void DefectFlow_FormClosing(object sender, FormClosingEventArgs e)
        {

            List<VisionInspectItem> unUseItems = InspectPlat.InspectItems.Where(s => !s.inspectItemParam.UseToInspect).ToList();
            if (unUseItems != null)
            {
                foreach (var item in unUseItems)
                {
                    InspectPlat.InspectItems.Remove(item);

                }
                InspectPlat.InspectItems.AddRange(unUseItems);
            }
            List<VisionInspectItem> items = InspectPlat.InspectItems.Where(s => s.inspectItemParam.SubInspectItem).ToList();
            if (items != null)
            {
                foreach (var item in items)
                {
                    InspectPlat.InspectItems.Remove(item);

                }
                InspectPlat.InspectItems.AddRange(unUseItems);
            }
            InspectPlat.InspectItems.AddRange(items);
            InspectPlat.InspectItems.AddRange(unUseItems);
            InspectPlat.SaveParam();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            VisionInspectItem item;

            int num = 0;

            for (int i = 0; i < InspectPlat.InspectItems.Count; i++)
            {
                InspectPlat.InspectItems[i].inspectItemParam.UseToInspect = clbx_inspectItems.GetItemChecked(i);
                if (InspectPlat.InspectItems[i].inspectItemParam.UseToInspect)
                {
                    num++;
                }
            }
            InspectPlat.inspectPlatParam.InspectItemNum = num;
            for (int i = 0; i < InspectPlat.InspectItems.Count; i++)
            {
                InspectPlat.InspectItems[i].inspectItemParam.UseVariationCompare = clbx_variaModel.GetItemChecked(i);
            }

      
            for (int i = 0; i < InspectPlat.globalMatchMeths.Count; i++)
            {
                InspectPlat.globalMatchMeths[i].GetMatchParam().IsUse = clbx_matchItems.GetItemChecked(i);
            }

            InspectPlat.SaveParam();
            FinishWork = true;
            MessageBox.Show("保存成功");
        }
  

        private void btn_methConfig_Click(object sender, EventArgs e)
        {
            FormInspectPlatConfig1 form = new FormInspectPlatConfig1(InspectPlat);
            form.ShowDialog();
        }
    }
}
