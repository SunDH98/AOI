using DataStructure;
using PublicFuctionMeth;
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

namespace InspectDataSummary
{
    public partial class FormMapDataAnalyze : Form
    {
        string RecipePath;
        string RecipeName;


        List<ChipInfo> ChipInfos = new List<ChipInfo>();
        MapFormatSetting MapFormatSetting = new MapFormatSetting();
        public FormMapDataAnalyze(string recipeName, string recipePath)
        {
            InitializeComponent();
       
            RecipeName = recipeName;
            RecipePath = recipePath;

        }
        public void UpDateMes(MapFormatSetting mMapFormatSetting, List<ChipInfo> chipInfos)
        {
            wfg_map.SetMapConfig(mMapFormatSetting);
            MapFormatSetting = mMapFormatSetting;
            ChipInfos = chipInfos;

            try
            {
                wfg_map.UpdateMap(ChipInfos.Cast<DataStructureBase.ChipInfoBase>().ToList());
            }
            catch (Exception)
            {

            }


            int Num = 0;
            int OKNum = 0;
            int NGNum = 0;


            List<BinResult> binResults = new List<BinResult>();
            AnalyzeMapData(ChipInfos, out binResults, out Num, out OKNum, out NGNum);

            disPlay(binResults, NGNum);
        }
        public void AnalyzeMapData(List<ChipInfo> chipInfos,out List<BinResult> binResults,out int num,out int okNum,out int ngNum)
        {
            binResults = new List<BinResult>();
            num = 0;
            okNum = 0;
            ngNum = 0;
            try
            {
                foreach (ChipInfo item in chipInfos)
                {
                    num++;
                    if (item.m_Bin!=1)
                    {
                        ngNum++;
                        BinResult binre = binResults.Find(s => s.Bin.Equals(item.m_Bin));
                        if (binre!=null)
                        {
                            binre.Num++;
                        }
                        else
                        {
                            BinResult re = new BinResult(item.m_Bin.ToString(), Color.FromArgb(item.NGRegionColor));
                            binResults.Add(re);
                        }
                    }
                    else
                    {
                        okNum++;
                    }
                }

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }
        public void disPlay(List<BinResult> binResults,double InspectNGNumBack)
        {
            InspectionSystem.VisionInspectPlat mainInspectPlat = new InspectionSystem.VisionInspectPlat(RecipePath, RecipeName, InspectionSystem.InspectPlatType.正检);
            richTextBox1.Clear();

            InspectionSystem.InspectMeths.ICOTInspectMeth meth;
            //richTextBox1.AppendText("瑕疵占总背检NG占比：" + "\r\n");
            string analyzeMes = "";
            string workMes = "";
            string classFlag = "";
            Dictionary<string, int> dic_classNum = new Dictionary<string, int>();
            foreach (BinResult item in binResults)
            {
                meth = mainInspectPlat.GetMethByBin(item.Bin);
                if (meth != null)
                {
                    if (meth.GetMethAnalyzeShowMes(out analyzeMes, out workMes, out classFlag))
                    {
                        richTextBox1.SelectionColor = item.Color;
                        richTextBox1.AppendText(item.Bin + ":" + analyzeMes + item.Num + "占比" + /*"(" +*/ ((item.Num / InspectNGNumBack) * 100).ToString("f2") + "%" + "(当前这面)" +/*")" +*/ "\r\n");

                        if (classFlag!=string.Empty)
                        {
                            if (dic_classNum.ContainsKey(classFlag))
                            {
                                dic_classNum[classFlag] += item.Num;
                            }
                            else
                            {
                                dic_classNum.Add(classFlag, item.Num);
                            }
                        }
                    }
                }
                else
                {
                    richTextBox1.SelectionColor = Color.Black;
                    richTextBox1.AppendText("Bin" + item.Bin + "未在检测台中找到定义方法");
                }
            }

            //richTextBox1.AppendText("各瑕疵占其种类的瑕疵占比：" + "\r\n");
            //foreach (BinResult item in binResults)
            //{
            //    meth = mainInspectPlat.GetMethByBin(item.Bin);
            //    if (meth != null)
            //    {
            //        if (meth.GetMethAnalyzeShowMes(out analyzeMes, out workMes, out classFlag))
            //        {
            //            if (dic_classNum.ContainsKey(classFlag))
            //            {
            //                double classNum = dic_classNum[classFlag];

            //                richTextBox1.SelectionColor = item.Color;
            //                richTextBox1.AppendText(item.Bin + ":" + analyzeMes + item.Num + "(" + ((item.Num / classNum) * 100).ToString("f2") + "%" + ")-种类_" + classFlag + "\r\n");
            //            }
            //            else
            //            {
            //                richTextBox1.SelectionColor = Color.Black;
            //                richTextBox1.AppendText(analyzeMes + "中未寻找到对应种类" + classFlag + "\r\n");

            //            }
            //        }
            //        else
            //        {
            //            richTextBox1.AppendText("获取Bin" + item.Bin + "方法分析描述失败:" + workMes);
            //        }
            //    }
            //    else
            //    {
            //        richTextBox1.SelectionColor = Color.Black;
            //        richTextBox1.AppendText("Bin" + item.Bin + "未在检测台中找到定义方法");
            //    }
            //}



            //try
            //{
            //    richTextBox1.SaveFile("D:\\1111111.rtf", RichTextBoxStreamType.RichText);
            //}
            //catch (Exception ex)
            //{


            //}


        }
    }


    public class BinResult
    {
        public BinResult(string bin,Color  color)
        {
            this.Bin = bin;
            this.Color = color;
            Num++;
        }
        public string Bin = "0";
        public int Num = 0;
        public Color Color = Color.White;

    }
 
}
