using DataStructure;
using DataStructureBase;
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

namespace WaferEditor
{
    public partial class FormWaferEditor : Form
    {
        //public FormWaferEditor()
        //{
        //    InitializeComponent();
        //}
        //public FormWaferEditor(string platPath, string recipeName, LogNetD.ILogNet logNet = null)
        //{
        //    InitializeComponent();
        //    mPlatPath = platPath;
        //    mRecipeName = recipeName;
        //}
        public FormWaferEditor(CMapEditor editor, MapFormatSetting mapSet)
        {
            InitializeComponent();
            mEditor = editor;
            m_mapFormatSetting = mapSet;
           
        }
      
        MapFormatSetting m_mapFormatSetting = new MapFormatSetting();

        CMapEditor mEditor = null;
        //public Action<List<ChipInfo>> A_UpdateChip;
        void Init()
        {

            return;
        }
        /// <summary>
        /// 必须创建窗体对象后才能进行MAP图刷新
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        public bool RefreshMap(List<ChipInfo> chips)
        {
            try
            {
                waferGrid.SetMapConfig(m_mapFormatSetting);
                waferGrid.UpdateMap(chips.Cast<ChipInfoBase>().ToList());
            }
            catch(Exception ex)
            {
                MessageBox.Show("刷新MAP异常，异常信息为::" + ex);
            }
            return true;
        }

        //配方路径
        private string mPlatPath = "C:\\Products";
        //配方名
        private string mRecipeName = "Default";

        private void Button_Save_Click(object sender, EventArgs e)
        {
            List<ChipInfoBase> waferBase = waferGrid.Map.m_wafer_chipdata;
            List<ChipInfo> waferOri = new List<ChipInfo>();

            List<ChipInfo> waferMeasure = new List<ChipInfo>();
            GetOriChipInfo(waferBase,1, out waferOri);//原始Map

            bool bret = true;
            if(DialogResult.Yes == MessageBox.Show("是否保存Map档", "提示", MessageBoxButtons.YesNo))
            {
                if (mEditor != null)
                {
                    bret &= mEditor.UpdateOriChip(waferOri);
                    bret &= mEditor.UpdateMeasureChip(waferOri);
                    bret &= mEditor.SaveChip();
                }
                else
                {
                    bret = false;
                }
                if(bret == true)
                {
                    MessageBox.Show("保存Map档成功");
                }
                else
                {
                    MessageBox.Show("保存Map档失败");
                }
            }            
            //MapFileOperator.WriteChipInfoList(mPlatPath, mRecipeName, waferOri);
            // MapFileOperator.
        }
       

        private void Button_Load_Click(object sender, EventArgs e)
        {
            bool bret = true;
            if(mEditor != null)
            {
                bret = mEditor.LoadChip();
                if(bret == true)
                {
                    //刷新MAP图
                    bret = RefreshMap(mEditor.GetOriChipInfo());
                }
            }
            else
            {
                bret = false;
            }
            if(bret == false)
            {
                MessageBox.Show("加载Map档失败");
            }
        }
        private void GetOriChipInfo(List<ChipInfoBase> waferBase, int OriBin, out List<ChipInfo> OriChip)
        {
            OriChip = new List<ChipInfo>();

            for (int i = 0; i < waferBase.Count; i++)
            {
                if (waferBase[i] == null)
                    continue;
                //bool isUpdateBin = true;

                if (waferBase[i] != null)
                {
                    if (waferBase[i].m_Bin == 0)
                    {
                        continue;
                    }

                    ChipInfo chiptmp = new ChipInfo().AutoCopyChip(waferBase[i]);
                    OriChip.Add(chiptmp);
                    //ChipInfo chiptmp = new ChipInfo();
                    //chiptmp.Mcol_Pos = waferBase[i].Mcol_Pos;
                    //chiptmp.Mrow_Pos = waferBase[i].Mrow_Pos;
                    //chiptmp.m_AoiBin = waferBase[i].m_AoiBin;
                    //chiptmp.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                    //chiptmp.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                    //chiptmp.m_Bin = waferBase[i].m_Bin;
                    //chiptmp.m_wafercol = waferBase[i].m_wafercol;
                    //chiptmp.m_waferrow = waferBase[i].m_waferrow;
                    //chiptmp.NGRegionColor = waferBase[i].NGRegionColor;
                    //chiptmp.m_ProbeBin = waferBase[i].m_ProbeBin;
                    //MeasureChip.Add(chiptmp);

                    //ChipInfo chipori = new ChipInfo();
                    //chipori.Mcol_Pos = waferBase[i].Mcol_Pos;
                    //chipori.Mrow_Pos = waferBase[i].Mrow_Pos;
                    //chipori.m_AoiBin = waferBase[i].m_AoiBin;
                    //chipori.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                    //chipori.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                    //if (waferBase[i].m_Bin == 0)
                    //{
                    //    //chiptmp.m_Bin = 0;//BIN值为0则把对象设为NULL
                    //    continue;
                    //}
                    //else
                    //{
                    //    chipori.m_Bin = OriBin;
                    //}
                    //chipori.m_wafercol = waferBase[i].m_wafercol;
                    //chipori.m_waferrow = waferBase[i].m_waferrow;
                    //chipori.NGRegionColor = waferBase[i].NGRegionColor;
                    //chipori.m_ProbeBin = waferBase[i].m_ProbeBin;
                    //OriChip.Add(chipori);
                }
                //    ChipInfo chip = waferData.Find(s => (s.m_waferrow == waferBase[i].m_waferrow && s.m_wafercol == waferBase[i].m_wafercol));

                //if (chip != null)
                //{
                //    //chip.m_Bin = waferData[i].m_Bin;
                //    //chip.m_AxisRowlocal = waferData[i].m_AxisRowlocal;
                //    //chip.m_AxisCollocal = waferData[i].m_AxisCollocal;
                //    //chip.m_waferrow = waferData[i].m_waferrow;
                //    //chip.m_wafercol = waferData[i].m_wafercol;
                //    //chip.Mcol_Pos = waferData[i].Mrow_Pos;
                //    //chip.Mrow_Pos = waferData[i].Mcol_Pos;
                //    chip.m_Bin = waferBase[i].m_Bin;//需要保存设置的Bin值
                //    MeasureChip.Add(chip);

                //    ChipInfo chiptmp = new ChipInfo();
                //    if(waferBase[i].m_Bin == 0)
                //    {
                //        //chiptmp.m_Bin = 0;//BIN值为0则把对象设为NULL
                //        continue;
                //    }
                //    else
                //    {
                //        chiptmp.m_Bin = OriBin;
                //    }

                //    chiptmp.m_AxisRowlocal = chip.m_AxisRowlocal;
                //    chiptmp.m_AxisCollocal = chip.m_AxisCollocal;
                //    chiptmp.m_waferrow = chip.m_waferrow;
                //    chiptmp.m_wafercol = chip.m_wafercol;
                //    chiptmp.Mcol_Pos = chip.Mrow_Pos;
                //    chiptmp.Mrow_Pos = chip.Mcol_Pos;
                //    chiptmp.m_ColIndex = chip.m_ColIndex;
                //    chiptmp.m_col_Image = chip.m_col_Image;
                //    chiptmp.m_RowIndex = chip.m_RowIndex;
                //    chiptmp.m_row_Image = chip.m_row_Image;                    
                //    OriChip.Add(chiptmp);
                //}            
                //else
                //{
                //    if(waferBase[i] != null)
                //    {
                //        ChipInfo chiptmp = new ChipInfo ();                       
                //        chiptmp.Mcol_Pos = waferBase[i].Mcol_Pos;
                //        chiptmp.Mrow_Pos = waferBase[i].Mrow_Pos;
                //        chiptmp.m_AoiBin = waferBase[i].m_AoiBin;
                //        chiptmp.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                //        chiptmp.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                //        chiptmp.m_Bin = waferBase[i].m_Bin;
                //        chiptmp.m_wafercol = waferBase[i].m_wafercol;
                //        chiptmp.m_waferrow = waferBase[i].m_waferrow;
                //        chiptmp.NGRegionColor = waferBase[i].NGRegionColor;
                //        chiptmp.m_ProbeBin = waferBase[i].m_ProbeBin;
                //        MeasureChip.Add (chiptmp);
                //        ChipInfo chipori = new ChipInfo ();
                //        chipori.Mcol_Pos = waferBase[i].Mcol_Pos;
                //        chipori.Mrow_Pos = waferBase[i].Mrow_Pos;
                //        chipori.m_AoiBin = waferBase[i].m_AoiBin;
                //        chipori.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                //        chipori.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                //        if (waferBase[i].m_Bin == 0)
                //        {
                //            //chiptmp.m_Bin = 0;//BIN值为0则把对象设为NULL
                //            continue;
                //        }
                //        else
                //        {
                //            chiptmp.m_Bin = OriBin;
                //        }
                //        chipori.m_wafercol = waferBase[i].m_wafercol;
                //        chipori.m_waferrow = waferBase[i].m_waferrow;
                //        chipori.NGRegionColor = waferBase[i].NGRegionColor;
                //        chipori.m_ProbeBin = waferBase[i].m_ProbeBin;
                //        OriChip.Add (chipori);
                //    }
                //}    
            }
            return;
        }

        private void FormWaferEditor_Load(object sender, EventArgs e)
        {
            //bool bret = RefreshMap(mEditor.GetOriChipInfo());
        }

        private void FormWaferEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (A_UpdateChip != null)
            //    A_UpdateChip(mEditor.mMapEditor.GetOriChipInfo());
            this.DialogResult = DialogResult.OK;
            this.Dispose();
        }

        private void FormWaferEditor_Shown(object sender, EventArgs e)
        {
            //第一次显示时刷新控件
            bool bret = RefreshMap(mEditor.GetOriChipInfo());
        }
    }
}
