using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace OutLineResultManager
{
    public partial class FormOutlineCombine : Form
    {
        public FormOutlineCombine(CassetData.WaferData waferData, InspectDataSummary.WaferStatue waferStatue, OutLineResultHelperParam outlineReusltHelperParam,Action<CassetData.WaferData,OutlineCombineType, List<DataStructure.ChipInfo>> meth)
        {
            InitializeComponent();
            this.outlineReusltHelperParam = outlineReusltHelperParam;
      
            WaferData = waferData;
            WaferStatue = waferStatue;
            A_Combine += meth;
            Init();
        }

        OutLineResultHelperParam outlineReusltHelperParam;
        InspectDataSummary.WaferStatue WaferStatue;
        CassetData.WaferData WaferData;
        OutReportManager.CombineCheckParamCol mCombineCheckParamCol;


        Action<CassetData.WaferData,OutlineCombineType,List<DataStructure.ChipInfo>> A_Combine;
        public void Init()
        {
        
            string waferID = "";
            if (WaferData.FinalWaferID == string.Empty)
            {
                waferID = WaferData.OCRWaferID;
            }
            else
            {
                waferID = WaferData.FinalWaferID;
            }

            string path = outlineReusltHelperParam.OriFilePath + "\\" + WaferData.CassetID + "$" + WaferData.WaferStation + "\\" + waferID;
            if (WaferStatue != null)
            {
                if (WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Count > 0)
                {
                    string workMes = "";
                    foreach (var item in WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas)
                    {
                        if (!item.ReadCombineobjChip(path, out workMes))
                        {
                            MessageBox.Show("读取失败" + workMes);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("未获取到合档的晶粒列表");
                }

            }

            if (!OutReportManager.CombineCheckParamCol.Load(outlineReusltHelperParam.RecipeParamFilePath + "\\" + WaferStatue.RecipeName + "\\Solutions\\", out mCombineCheckParamCol, out string mes))
            {
                Log.Error("加载合档自检参数失败,无法加载对应配方的自检参数" + mes);
            }
            for (int i = 0; i < WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Count; i++)
            {
                WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].AllowToManualCombine = false;
                if (mCombineCheckParamCol.combineCheckParams.Count > i)
                {
                    WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].CombineCheckParam = mCombineCheckParamCol.combineCheckParams[i];
                }
                else
                {
                    MessageBox.Show(WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].Name + "未配置对应合档自检参数，未进行合档自检判断！！！！！");
                }

                TabPage tbp = new TabPage(WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].Name);
                PublicFuctionMeth.MapSettingColItem mapSettingCol = outlineReusltHelperParam.GetMapSetColItem(i);
                FormCombineOffsetSet form = new FormCombineOffsetSet(mapSettingCol.mMapFormatSettingMain,
                                                                     mapSettingCol.mMapFormatSettingSub,
                                                                     mapSettingCol.mMapFormatSettingState,
                                                                      WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i]);
                form.Dock = DockStyle.Fill;
                form.TopLevel = false;
                form.Show();
                tbp.Controls.Add(form);
                tbc_combines.TabPages.Add(tbp);
            }
        }

        private void FormOutlineCombine_FormClosing(object sender, FormClosingEventArgs e)
        {
            for (int i = 0; i < tbc_combines.TabPages.Count; i++)
            {
                tbc_combines.TabPages[i].Controls[0].Dispose();
                tbc_combines.TabPages[i].Dispose();
            }
            tbc_combines.Dispose();
            A_Combine = null;
        }

        private void btn_combine_Click(object sender, EventArgs e)
        {
            string filePath = "";
            if (WaferData.FinalWaferID != string.Empty)
            {
                filePath = outlineReusltHelperParam.OriFilePath + "\\" + WaferData.CassetID + "$" + WaferData.WaferStation + "\\" + WaferData.FinalWaferID + "\\WaferData.xml";
            }
            else
            {
                filePath = outlineReusltHelperParam.OriFilePath + "\\" + WaferData.CassetID + "$" + WaferData.WaferStation + "\\" + WaferData.OCRWaferID + "\\WaferData.xml";
            }
            foreach (var item in WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas)
            {
                if (!item.AllowToManualCombine)
                {
                    MessageBox.Show(item.Name + "未通过手动合档允许，请进行合档偏差校验后再进行手动合档！！");
                    return;
                }
            }
            DataStructure.XMLSerializer<InspectDataSummary.WaferStatue>.Save(WaferStatue, filePath);

            if (A_Combine!=null)
            {
                A_Combine(WaferData,OutlineCombineType.指定偏移合档,null);
            }

            WaferStatue.ClearChipInfoData();
            WaferStatue = null;
            this.Dispose();
        }

        private void btn_configCombineCheckParam_Click(object sender, EventArgs e)
        {
            OutReportManager.FormCombineCheckSet FormCombineCheckSet = new OutReportManager.FormCombineCheckSet(WaferStatue.CombineCheckParams, outlineReusltHelperParam.CombineCheckParamMapSetting);
            FormCombineCheckSet.ShowDialog();
            if (WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Count != WaferStatue.CombineCheckParams.combineCheckParams.Count)
            {
                MessageBox.Show("配置后的合档自检参数数量与合档的晶粒集合不对应，请保证下参数数目!!");
            }
            else
            {
                for (int i = 0; i < WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Count; i++)
                {
                    WaferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].CombineCheckParam = WaferStatue.CombineCheckParams.combineCheckParams[i];
                }
            }



        }
    }
}
