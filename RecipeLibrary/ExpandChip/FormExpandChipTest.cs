using DataStructure;
using DataStructureBase;
using OrderNS;
using RecipeLibrary;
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
using WaferDisp;

namespace RecipeLibrary
{
    public partial class FormExpandChipTest : Form
    {
        public FormExpandChipTest(CChipExpand chipExpand, List<ChipExpandParam> chipExpandParams, MapFormatSetting MapFormat,double pixelRate)
        {
            InitializeComponent();
            mMapFormatSetting = MapFormat;
            m_ChipExpand = chipExpand;
            m_ChipExpandParams = chipExpandParams;
            this.pixelRate = pixelRate;
        }
        double pixelRate;
        CChipExpand m_ChipExpand = new CChipExpand();
        public MapFormatSetting mMapFormatSetting { set; get; } = new MapFormatSetting();
        List<ChipInfo> m_ChipInfos = new List<ChipInfo>();
        List<ChipExpandParam> m_ChipExpandParams = new List<ChipExpandParam>();
        private void init()
        {
            try
            {
                waferGrid1.SetMapConfig(mMapFormatSetting);
                waferGrid2.SetMapConfig(mMapFormatSetting);
            }
            catch(Exception ex)
            {

            }
        }
        private void Button_Read_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Multiselect = true;
                dlg.Filter = "csv(*.csv)|*.csv|txt(*.txt)|*.txt";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string[] files = dlg.FileNames;
                    List<ChipInfo> ChipInfoListArray = new List<ChipInfo>();
                    foreach (string file in files)
                    {
                        ReadCsv(file, ref ChipInfoListArray);
                    }
                    int rowDis = RecipeData.Instance.waferParam.ChipRowDis;
                    int colDis = RecipeData.Instance.waferParam.ChipColDis;
                    double enLarge = RecipeData.Instance.waferParam.ChipOverLap;
#if COW
enLarge = 1;
#endif
                    List<ChipInfoBase> waferBase = new List<ChipInfoBase>(ChipInfoListArray);
                    CombianImageNew combianImageNew1 = new CombianImageNew();
                    List<ChipInfoBase> SortFinshChipBase;

                    if (!RecipeData.Instance.waferParam.AllowGapDis)
                    {
                        SortFinshChipBase = CombianImageD.SOrderAll(waferBase, rowDis, colDis, enLarge, pixelRate, RecipeData.Instance.waferParam.Scale);
                    }
                    else
                    {
                        SortFinshChipBase = CombianImageD.SOrderAllD(waferBase, rowDis, colDis, enLarge, pixelRate, RecipeData.Instance.waferParam.Scale, RecipeData.Instance.waferParam.GapDis);
                    }

                    List<ChipInfo> result = new List<ChipInfo>();
                    foreach (var item in SortFinshChipBase)
                    {
                        result.Add(item as ChipInfo);
                    }
                 
                    waferGrid1.UpdateMap(result.Cast<ChipInfoBase>().ToList());
                    m_ChipInfos = result;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }

        private void Button_Test_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_ChipInfos != null)
                {
                    CChipExpand cChipExpand = new CChipExpand();
                    List<List<ChipInfo>> ExpandChips1 = new List<List<ChipInfo>>();
                    List<ChipInfo> ExpandChips2 = new List<ChipInfo>();
                    string msg = "";
                    //cChipExpand.ChipNGExpandCal(m_ChipInfos, m_ChipExpandParams, out ExpandChips1, out ExpandChips2, ref msg);
                    List<ChipInfo> chipInfos = new List<ChipInfo>();
                    //cChipExpand.ChipNGExpand(m_ChipInfos, ExpandChips2, out chipInfos);
                    List<ChipInfo> tmpChips =  XMLSerializer<List<ChipInfo>>.Clone(m_ChipInfos);
                    m_ChipExpand.ChipNGExpand(tmpChips, out chipInfos, ref msg);
               
                    waferGrid2.UpdateMap(chipInfos.Cast<ChipInfoBase>().ToList());
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }         
        }

        bool ReadCsv(string FilePath, ref List<ChipInfo> ChipInfoListArray)
        {           
            try
            {
                int rowIndex = Convert.ToInt32(textBox_Row.Text);
                int colIndex = Convert.ToInt32(textBox_Col.Text);
                int binIndex = Convert.ToInt32(textBox_Bin.Text);
                int NGLocIndex = Convert.ToInt32(textBox_NGLoc.Text);
                int colorIndex = Convert.ToInt32(textBox_Color.Text);
                if (File.Exists(FilePath))
                {
                    using (StreamReader fileRead = new StreamReader(FilePath, Encoding.Default))
                    {
                        string mes = string.Empty;
                        //第一行是标题
                        mes = fileRead.ReadLine();
                        StringBuilder sb = new StringBuilder();
                        while (!fileRead.EndOfStream)
                        {
                            ChipInfo chipInfo = new ChipInfo();

                            sb.Append(fileRead.ReadLine());
                            string[] data = sb.ToString().Split(new char[] { ',' }, StringSplitOptions.None);
                            //[] data = sb.ToString().Split (',');
                            sb.Clear();
                            if (data.Length > rowIndex && data.Length > colIndex && data.Length > binIndex && data.Length > colorIndex && data.Length > NGLocIndex) 
                            {
                                //int i = 0;
                                //chipInfo.m_RowIndex = int.Parse(data[i++]);
                                //chipInfo.m_ColIndex = int.Parse(data[i++]);
                                //chipInfo.m_row_Image = int.Parse(data[i++]);
                                //chipInfo.m_col_Image = int.Parse(data[i++]);

                                //chipInfo.m_ColIndex = int.Parse(data[i++]);
                                //chipInfo.m_row_Image = int.Parse(data[i++]);
                                //chipInfo.m_col_Image = int.Parse(data[i++]);
         
                                chipInfo.m_AxisRowlocal = double.Parse(data[rowIndex]);
                                chipInfo.m_AxisCollocal = double.Parse(data[colIndex]);
                                chipInfo.m_Bin = int.Parse(data[binIndex]);
                                chipInfo.WaferErrorLoca = data[NGLocIndex];
                                chipInfo.NGRegionColor = int.Parse(data[colorIndex]);
   
                                ChipInfoListArray.Add(chipInfo);
                            }
                        }
                    }
                    return true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
            return true;
        }

        private void FormExpandChipTest_Load(object sender, EventArgs e)
        {
            init();
        }
    }
}
