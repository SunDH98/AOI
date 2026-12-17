using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;
using System.Collections.Concurrent;
using System.Threading;
using InspectionSystem;

namespace CryDefectReview
{
    public partial class FormDeepInspect : Form
    {

        string CryDataPath = "D:\\Data\\DefeaultCasset&AOI";
        Task[] task_inspect;

        List<CancellationTokenSource> tokens = new List<CancellationTokenSource>();
        List<DeepClassicMeth> DeepClassicMeths = new List<DeepClassicMeth>();

        int reviewCount = 0;

        ConcurrentQueue<ReviewData> InspectQueue = new ConcurrentQueue<ReviewData>();
        /// <summary>
        /// 瑕疵数据
        /// </summary>
        public BindingList<DefectCategory> DefectCategorys = new BindingList<DefectCategory>();
        int inspectItemCount = 0;
        WaferInspectMesCol globalWaferInspectMesCol;
        CryDefectReviewHelperParam globalParam;
        public FormDeepInspect(CryDefectReviewHelperParam param,string cryDataPath,int inspectCount, WaferInspectMesCol WaferInspectMesCol)
        {
            InitializeComponent();
            this.inspectItemCount = inspectCount;
            this.CryDataPath = cryDataPath;
            this.globalParam = param;
            task_inspect = new Task[param.ReviewThreadNum];
            for (int i = 0; i < param.ReviewThreadNum; i++)
            {

                CancellationTokenSource token = new CancellationTokenSource();
                tokens.Add(token);
                task_inspect[i] = new Task(new Action(() => ReviewProecssNo(i, token.Token)), token.Token);
                task_inspect[i].Start();
                Thread.Sleep(100);

                DeepClassicMeth obj = new DeepClassicMeth();
                if (param.ModelFilePath!="")
                {
                    obj.InitDeepParam(param.ModelFilePath);
                }
                DeepClassicMeths.Add(obj);
            }
            txt_modelName.Text = param.ModelFilePath;
            nud_confidence.Value = Convert.ToDecimal(param.ConfidenceScore);
            DefectCategorys = globalParam.DefectCategorys;
            this.globalWaferInspectMesCol = WaferInspectMesCol;
        }
        public void StartDeepInspect(WaferInspectMesCol globalWaferInspectMesCol)
        {
    
            foreach (CryRecordData item in globalWaferInspectMesCol.CryDefectRecordDatas)
            {
                ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow == item.WaferRow && s.m_wafercol == item.WaferCol);
                ReviewData reviewDatas = new ReviewData(chip, item, inspectItemCount);
                InspectQueue.Enqueue(reviewDatas);
            }

            do
            {
                Log.Info("复判进行中！！！待复检:" + InspectQueue.Count);
                Thread.Sleep(3000);
            } while (reviewCount != globalWaferInspectMesCol.CryDefectRecordDatas.Count);
          
            foreach (CryRecordData cryData in globalWaferInspectMesCol.CryDefectRecordDatas)
            {
                foreach (CryDefectData defectData in cryData.DefectDatas)
                {
                    DefectCategory cate = DefectCategorys.FirstOrDefault(s => s.DefectName.Equals(defectData.ClassifyDefectName));
                    DefectCategory oriCate = DefectCategorys.FirstOrDefault(s => s.DefectName.Equals(defectData.DefectName));
                    if (oriCate != null&&cate!=null)
                    {
                        ChipDefectRecord defect = globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord.FirstOrDefault(s => s.Name.Equals(defectData.DefectName));
                        if (defect != null)
                        {
                            defect.Num--;
                            defect.CalRation(globalWaferInspectMesCol.ChipsMes.DefectNum);
                        }

                        if (cryData != null)
                        {
                            cryData.RemovePriorityColor(oriCate.DefectColor.ToArgb());
                        }

                        defectData.IsCheck = true;
                        defectData.DefectName = cate.DefectName;

                        defect = globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord.FirstOrDefault(s => s.Name.Equals(cate.DefectName));
                        if (defect != null)
                        {
                            defect.Num++;
                            defect.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
                        }
                        else
                        {
                            defect = new ChipDefectRecord(cate.DefectName, 1);
                            defect.CalRation(globalWaferInspectMesCol.ChipsMes.DefectNum);
                            globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord.Add(defect);
                        }

                        if (cryData != null)
                        {
                            cryData.AddPriorityColor(cate.DefectColor.ToArgb(), cate.Priority, cate.Bin, cate.DefectName);
                        }
                        ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow.Equals(defectData.WaferRow) && s.m_wafercol.Equals(defectData.WaferColumn));
                        if (chip != null)
                        {
                            CryRecordData.ColorPriority color = cryData.SetPriorityColor();
                            if (color != null)
                            {
                                ChipBinRecord bin = globalWaferInspectMesCol.ChipsMes.ChipsBinRecord.FirstOrDefault(s => s.Bin.Equals(chip.m_Bin));
                                if (bin != null)
                                {
                                    bin.Num--;
                                    bin.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
                                }
                                bin = globalWaferInspectMesCol.ChipsMes.ChipsBinRecord.FirstOrDefault(s => s.Bin.Equals(color.Bin));
                                if (bin != null)
                                {
                                    bin.Num++;
                                    bin.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
                                }
                                else
                                {
                                    bin = new ChipBinRecord(color.Bin, 1);
                                    bin.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
                                    globalWaferInspectMesCol.ChipsMes.ChipsBinRecord.Add(bin);
                                }
                                if (bin.Bin == "1")
                                {
                                    if (chip.m_Bin != 1)
                                    {
                                        globalWaferInspectMesCol.ChipsMes.OKNum++;
                                        globalWaferInspectMesCol.ChipsMes.NGNum--;
                                    }
                                }
                                else
                                {
                                    if (chip.m_Bin == 1)
                                    {
                                        globalWaferInspectMesCol.ChipsMes.OKNum--;
                                        globalWaferInspectMesCol.ChipsMes.NGNum++;
                                    }
                                }
                                chip.NGRegionColor = color.Color;
                                chip.m_Bin = Convert.ToInt32(color.Bin);
                            }
                        }
                    }
                    else
                    {
                        Log.Error("复判时无法修改类型为:" + defectData.DefectName + ",请检查是否存在该瑕疵类型");
                    }
                }
            }
        }
        public void ReviewProecssNo(int i,CancellationToken token)
        {
            ReviewData reviewData;
            while (true && !token.IsCancellationRequested)
            {
                if (InspectQueue.TryDequeue(out reviewData))
                {
                    InspectDefect(reviewData, i);
                    Interlocked.Add(ref reviewCount, 1);
                }
                Thread.Sleep(100);
            }
        }
        public void InspectDefect(ReviewData reviewData, int threadIndex)
        {
            List<HObject> cryImgs = new List<HObject>();
            string imgPath = CryDataPath + "\\CryNGImg\\";

            HObject defectRectangle;
            HObject tran;
            HObject defectAreaImg;

            HOperatorSet.GenEmptyObj(out defectRectangle);
            HOperatorSet.GenEmptyObj(out tran);
            HOperatorSet.GenEmptyObj(out defectAreaImg);

            if (Directory.Exists(imgPath))
            {
                DirectoryInfo cryNGDirInfo = new DirectoryInfo(imgPath);
                FileInfo[] cryNGFileInfos = cryNGDirInfo.GetFiles("*.jpg");

                List<FileInfo> files = cryNGFileInfos.ToList().FindAll(s => s.Name.Contains(reviewData.chip.m_RowIndex.ToString() + "_" + reviewData.chip.m_ColIndex.ToString() + "_" + ((int)reviewData.chip.m_row_Image).ToString() + "_" + ((int)reviewData.chip.m_col_Image).ToString()));
                FileInfo file;
                for (int i = 0; i < inspectItemCount; i++)
                {
                    file = files.Find(s => s.Name.Split('_')[4] == i.ToString());
                    if (file != null)
                    {
                        HObject img;
                        HOperatorSet.ReadImage(out img, file.FullName);
                        cryImgs.Add(img);
                    }
                    else
                    {
                        Log.Error("晶粒NG文件夹不存在:" + reviewData.chip.m_RowIndex.ToString() + "_" + reviewData.chip.m_ColIndex.ToString() + "_" + ((int)reviewData.chip.m_row_Image).ToString() + "_" + ((int)reviewData.chip.m_col_Image));
                    }
                }
                if (cryImgs.Count != inspectItemCount)
                {
                    Log.Error("晶粒NG图像缺失，无法进行复判:" + reviewData.chip.m_RowIndex.ToString() + "_" + reviewData.chip.m_ColIndex.ToString() + "_" + ((int)reviewData.chip.m_row_Image).ToString() + "_" + ((int)reviewData.chip.m_col_Image));
                    return;
                }
                foreach (InspectionSystem.CryDefectData item in reviewData.cryData.DefectDatas)
                {
                    defectRectangle.Dispose();
                    HOperatorSet.GenRectangle2(out defectRectangle, item.CryCenterRow, item.CryCenterColumn, 0, (item.DefectWidth / 2) + 100, (item.DefectHeight / 2) + 100);
                    tran.Dispose();
                    HOperatorSet.ReduceDomain(cryImgs[item.LightIndex], defectRectangle, out tran);
                    defectAreaImg.Dispose();
                    HOperatorSet.CropDomain(tran, out defectAreaImg);
                    //HOperatorSet.WriteImage(defectAreaImg, "bmp", 0, "C:\\1.jpg");
                    string DefectName = "";
                    double score = 0;
                    DeepClassicMeths[threadIndex].Inspect(defectAreaImg, out DefectName, out score);
                    if (score < globalParam.ConfidenceScore && cbx_judgeConfidence.Checked)
                    {
                        item.ClassifyDefectName = "LowConfidence";
                    }
                    else
                    {
                        item.ClassifyDefectName = DefectName;
                    }
                }
            }
            else
            {
                Log.Error("未找到晶粒NG图像文件夹，无法进行复判" + imgPath);
            }
            defectAreaImg.Dispose();
            tran.Dispose();
            defectRectangle.Dispose();
        }
        private void FormDeepInspect_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (DeepClassicMeth item in DeepClassicMeths)
            {
                item.Dispose();
            }
            DeepClassicMeths.Clear();
            foreach (CancellationTokenSource item in tokens)
            {
                item.Cancel();
            }
            Thread.Sleep(1000);
            foreach (Task item in task_inspect)
            {
                item.Dispose();
            }
            task_inspect = null;
        }
        private void btn_selectModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "模型文件hdl|*.hdl";
            //ofd.InitialDirectory = Environment.CurrentDirectory;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (DeepClassicMeth item in DeepClassicMeths)
                {
                    item.InitDeepParam(ofd.FileName);
                }
                txt_modelName.Text = ofd.FileName;
                globalParam.ModelFilePath = ofd.FileName;
                MessageBox.Show("加载完成");
            }
        }

        private void btn_deepJudge_Click(object sender, EventArgs e)
        {
            pgb_reviewProcess.Maximum = globalWaferInspectMesCol.CryDefectRecordDatas.Count;
            pgb_reviewProcess.Value = 1;
            reviewCount = 0;
            foreach (var item in DeepClassicMeths)
            {
                if (!item.IsInitParam())
                {
                    MessageBox.Show("未加载模型数据,请加载模型！！");
                }
            }
            Task.Run(new Action(() =>
            {
                while (reviewCount != pgb_reviewProcess.Maximum)
                {
                    if (pgb_reviewProcess.InvokeRequired)
                    {
                        pgb_reviewProcess.Invoke(new Action(() => { pgb_reviewProcess.Value = reviewCount; }));
                    }
                    else
                    {
                        pgb_reviewProcess.Value = reviewCount;
                    }
                }
                if (pgb_reviewProcess.InvokeRequired)
                {
                    pgb_reviewProcess.Invoke(new Action(() => { pgb_reviewProcess.Value = reviewCount; }));
                }
                else
                {
                    pgb_reviewProcess.Value = reviewCount;
                }
            }));

            Task.Run(new Action(() =>
            {
                StartDeepInspect(globalWaferInspectMesCol);
                MessageBox.Show("复判完成");
            }));
         
        }

        private void nud_confidence_ValueChanged(object sender, EventArgs e)
        {
            globalParam.ConfidenceScore = Convert.ToDouble(nud_confidence.Value);
        }
    }
    public class ReviewData
    {
        public ReviewData() { }
        public ReviewData(ChipInfo chip,InspectionSystem.CryRecordData cryData,int inspectItemCount)
        {
            this.chip = chip;
            this.cryData = cryData;
            this.inspectItemCount = inspectItemCount;
        }
        public ChipInfo chip;
        public InspectionSystem.CryRecordData cryData;
        public int inspectItemCount;
    }
}
