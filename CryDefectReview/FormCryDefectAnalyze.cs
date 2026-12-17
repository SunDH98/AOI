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
using PublicFuctionMeth;
using InspectionSystem;
using HalconDotNet;
using DataStructureBase;
using DataStructure;

namespace CryDefectReview
{
    public partial class FormCryDefectAnalyze : Form
    {
        public FormCryDefectAnalyze(CryDefectReviewHelper helper)
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.OptimizedDoubleBuffer //双缓冲
                | ControlStyles.ResizeRedraw
               | ControlStyles.AllPaintingInWmPaint, //不擦除背景，减少闪烁
                true);
            this.UpdateStyles();

            this.KeyPreview = true;
            this.helper = helper;
            Init();

            RecipePath = helper.cryDefectReviewHelperParam.RecipeParamPath;
            DataPath = helper.cryDefectReviewHelperParam.OriPath;

        }
        CryDefectReviewHelper helper;
        string RecipePath = "E:\\RecipeParam";
        string DataPath = "D:\\Data";
        string CryDataPath = "D:\\Data\\DefaultCasset$AOI";
        string ImagePath = "T:\\Image";
        string RecipeModelPath = "";
        WaferInspectMesCol globalWaferInspectMesCol;

        BindingList<CryDefectData> DefectDatas;
        BindingList<CryDefectData> OriDefectDatas;

        List<HObject> Imgs = new List<HObject>();
        HObject DefecImage = new HObject();
        HObject DefectRegion = new HObject();
        HObject Img = new HObject();
        
        List<HObject> DefectCryImages = new List<HObject>();
        HObject DefectRecRegion = new HObject();

        FormChipDatas chipDataForm;

        DataGridViewRow SelectDefectRow;
        CryRecordData SelectDefectRecordData=new CryRecordData ();//sunDH
        CryDefectData SelectDefectData;

        #region 量测

        BindingList<CMeasureItemResultData> measureResultDatas;
        BindingList<CMeasureItemResultData> oriMeasureResultDatas;
        BindingList<CMeasureItemResultData> tranMeasureResultDatas;

        DataGridViewRow SelectMeasureRow;
        CMeasureItemResultData SelectMeasureData;
        #endregion

        /// <summary>
        /// 选择显示的光控道次
        /// </summary>
        int SelectLightIndex = 0;


        public Action<WaferInspectMesCol> Recombine;
        public Action<WaferInspectMesCol> MeasureResultOut;

        void Init()
        {
            //helper = new CryDefectReviewHelper();

            wfg_map.SetMapConfig(helper.cryDefectReviewHelperParam.mMapFormatSettingAOI);
            wfg_map.SelectedChipChanged += WaferDetailFontShow;
            dtgv_defectCategory.DataSource = helper.cryDefectReviewHelperParam.DefectCategorys;
            dtgv_defectCategory.CellPainting += Dtgv_defectCategory_CellPainting;
            dtgv_measureItem.CellPainting += Dtgv_measureItem_CellPainting;
        }

        private void Dtgv_measureItem_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex != -1)
            {
                DataGridView view = sender as DataGridView;

                if (view.Columns[e.ColumnIndex].Name == "ResultState")
                {
                    if (e.RowIndex != -1)
                    {
                        if (view.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString() == "OK")
                        {
                            view.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.Green;
                        }
                        else if (view.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString() == "NG")
                        {
                            view.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.DarkRed;
                        }
                        else
                        {
                            view.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.LightBlue;
                        }

                    }
                }
            }
        }

        /// <summary>
        /// 晶粒选中
        /// </summary>
        /// <param name="dIndex"></param>
        private void WaferDetailFontShow(TwoDIndex dIndex)
        {
            //显示正检图片            
            //获取晶粒信息
            if (!(globalWaferInspectMesCol.InspectMap != null && globalWaferInspectMesCol.InspectMap.Count > 1))
            {
                return;
            }
            ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col);

            if (chip != null)
            {
                CryDefectData data = DefectDatas.FirstOrDefault(s => s.WaferRow.Equals(chip.m_waferrow) && s.WaferColumn.Equals(chip.m_wafercol));
                if (data != null)
                {
                    dtgv_defectList.ClearSelection();
                    int index = DefectDatas.IndexOf(data);
                    dtgv_defectList.CurrentCell = dtgv_defectList.Rows[index].Cells["DefectName"];
                }
                if (FindNGCryImg(chip, CryDataPath + "\\CryNGImg\\", data))
                {

                }
                if (cbx_inspect.Checked)
                {
                    if (File.Exists(chip.ImagePath))
                    {
                        List<string> imgPaths = new List<string>();
                        List<HObject> imgs = new List<HObject>();
                        string imgdir = chip.ImagePath.Substring(0, chip.ImagePath.LastIndexOf("\\"));
                        string format = chip.ImagePath.Substring(chip.ImagePath.LastIndexOf('.'));
                        if (format == ".raw")
                        {
                            for (int i = 0; i < globalWaferInspectMesCol.lightCount; i++)
                            {
                                string imgPath = imgdir + "\\" + chip.m_RowIndex.ToString() + "_" + chip.m_ColIndex.ToString() + "_" + 0 + "_" + i.ToString() + format;
                                imgPaths.Add(imgPath);
                                //读图
                                byte[] bytes = null;
                                int nLength = 0;
                                string errMsg = string.Empty;

                                if (!ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, imgPath, out errMsg))
                                {
                                    MessageBox.Show("读取图像失败::" + errMsg);
                                    return;
                                }
                                HObject img;
                                try
                                {
                                    int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                                    int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                                    if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, bytes, ImgWidth, ImgHeight, out img, out errMsg))
                                    {
                                        MessageBox.Show("图像转码失败::" + errMsg);
                                        return;
                                    }
                                    imgs.Add(img);
                                }
                                catch (Exception)
                                {
                                    MessageBox.Show("图像转码出现异常,请检查转码配置参数是否正确或图像数据是否为空" + imgPath);
                                }
                            }
                        }
                        else if (format == ".bmp" || format == "hobj")
                        {
                            for (int i = 0; i < globalWaferInspectMesCol.lightCount; i++)
                            {
                                string imgPath = imgdir + "\\" + chip.m_RowIndex.ToString() + "_" + chip.m_ColIndex.ToString() + "_" + 0 + "_" + i.ToString() + format;
                                imgPaths.Add(imgPath);
                                HObject img;
                                HOperatorSet.ReadImage(out img, imgPath);
                                imgs.Add(img);
                            }
                        }

                        if (globalWaferInspectMesCol.globalInspectPlat != null)
                        {
                            globalWaferInspectMesCol.globalInspectPlat.DisposeData();
                        }
                        globalWaferInspectMesCol.globalInspectPlat = new InspectionSystem.VisionInspectPlat(RecipePath, SelectDefectRecordData.RecipeName, InspectionSystem.InspectPlatType.正检);

                        string mes;
                        if (!globalWaferInspectMesCol.globalInspectPlat.IsInitFinish(out mes))
                        {
                            MessageBox.Show("初始化失败:" + mes.ToString());

                            return;
                        }

                        PlayBackTest InspectTestForm = new PlayBackTest(globalWaferInspectMesCol.globalInspectPlat, imgPaths,null, chip.m_row_Image, chip.m_col_Image);
                        InspectTestForm.ShowDialog();
                        InspectTestForm.Dispose();
                        InspectTestForm = null;

                        foreach (HObject item in imgs)
                        {
                            item.Dispose();
                        }
                        imgs.Clear();
                    }
                    else
                    {
                        Log.Debug("未找到原图数据！！" + chip.ImagePath);
                    }
                }

            }
        }
        void ShowDefect()
        {
            if (SelectDefectRecordData != null && SelectDefectData != null)
            {
                string fileName = SelectDefectRecordData.ShotRow + "_" + SelectDefectRecordData.ShotColumn;
                DirectoryInfo dir = new DirectoryInfo(ImagePath + "\\" + globalWaferInspectMesCol.WaferID + "\\Front");
                if (dir.Exists)
                {

                    #region 瑕疵道次

                    fileName = SelectDefectRecordData.ShotRow + "_" + SelectDefectRecordData.ShotColumn + "_" + SelectDefectRecordData.cameraIndexs[SelectDefectData.LightIndex] + "_" + SelectDefectData.LightIndex;
                    FileInfo file = dir.GetFiles().ToList().FirstOrDefault(s => s.Name.Split('.').First().Equals(fileName));
                    if (file != null)
                    {
                        if (file.Extension == ".raw")
                        {
                            //读图
                            byte[] bytes = null;
                            int nLength = 0;
                            string errMsg = string.Empty;
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, file.FullName, out errMsg))
                            {
                                MessageBox.Show(errMsg);
                                return;
                            }

                            int index = SelectDefectRecordData.cameraIndexs[SelectDefectData.LightIndex];
                            int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(index).ImgWidth;
                            int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(index).ImgHeight;
                            Img.Dispose();
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(index, bytes, ImgWidth, ImgHeight, out Img, out errMsg))
                            {
                                MessageBox.Show(errMsg);
                                return;
                            }
                        }
                    }
                    #endregion
                    ShowDefectRegion();
                }
                else
                {
                    MessageBox.Show("检测原图未找到");
                }
            }
        }
        private bool FindNGCryImg(ChipInfo chipInfo, string ImgDir, CryDefectData defectData)
        {
            foreach (HObject item in DefectCryImages)
            {
                item.Dispose();
            }
            DefectCryImages.Clear();
            if (Directory.Exists(ImgDir))
            {
                SearchCryImg(chipInfo, ImgDir, out DefectCryImages);

                if (SelectDefectData != null)
                {
                    ShowSingleCryDefectRegion();

                    ShowReviewImage();
                }

                return true;
            }
            else
            {
                Log.Error("图像文件夹不存在:" + ImgDir);
                return false;
            }
        }
        void SearchCryImg(ChipInfo chipInfo, string ImgDir, out List<HObject> imgs)
        {
            imgs = new List<HObject>();

            DirectoryInfo cryNGDirInfo = new DirectoryInfo(ImgDir);
            FileInfo[] cryNGFileInfos = cryNGDirInfo.GetFiles("*.jpg");

            List<FileInfo> files = cryNGFileInfos.ToList().FindAll(s => s.Name.Contains(chipInfo.m_RowIndex.ToString() + "_" + chipInfo.m_ColIndex.ToString() + "_" + ((int)chipInfo.m_row_Image).ToString() + "_" + ((int)chipInfo.m_col_Image).ToString()));
            FileInfo file;
            for (int i = 0; i < globalWaferInspectMesCol.globalInspectPlat.InspectItems.Count; i++)
            {
                if (!globalWaferInspectMesCol.globalInspectPlat.InspectItems[i].inspectItemParam.UseToInspect)
                {
                    continue;
                }
                file = files.Find(s => s.Name.Split('_')[4] == i.ToString());
                if (file != null)
                {
                    HObject img;
                    HOperatorSet.ReadImage(out img, file.FullName);
                    imgs.Add(img);
                }
                else
                {
                    Log.Error("晶粒NG文件夹不存在:" + chipInfo.m_RowIndex.ToString() + "_" + chipInfo.m_ColIndex.ToString() + "_" + ((int)chipInfo.m_row_Image).ToString() + "_" + ((int)chipInfo.m_col_Image));
                }
            }

        }
        void ShowDefectRegion()
        {
            if (SelectDefectData != null && Imgs.Count > 0)
            {
                HObject tran;
                HObject defectRec;
                HObject dispImageRec;
                HTuple width;
                HTuple height;

                HOperatorSet.GenRectangle2(out dispImageRec, SelectDefectData.CenterRow, SelectDefectData.CenterColumn, 0, (SelectDefectData.DefectWidth / 2) + 100, (SelectDefectData.DefectHeight / 2) + 100);

                HOperatorSet.ReduceDomain(Img, dispImageRec, out tran);
                DefecImage.Dispose();
                HOperatorSet.CropDomain(tran, out DefecImage);
                HOperatorSet.GetImageSize(DefecImage, out width, out height);

                HOperatorSet.GenRectangle2(out defectRec, height / 2, width / 2, 0, (SelectDefectData.DefectWidth / 2) + 5, (SelectDefectData.DefectHeight / 2) + 5);

                hw_defectImageShow.DispImage(DefecImage);
                hw_defectImageShow.DispObj(defectRec);
                string mes = "瑕疵宽度:" + SelectDefectData.DefectWidth + "\r\n瑕疵高度:" + SelectDefectData.DefectHeight + "\r\n瑕疵面积:" + SelectDefectData.DefectArea;
                hw_defectImageShow.DispText(mes, "image", "red", 1, 1, 15, "mono", "true", "false", true);


                width.Dispose();
                height.Dispose();
                tran.Dispose();
                defectRec.Dispose();
                dispImageRec.Dispose();

            }
        }
        void ShowSingleCryDefectRegion()
        {
            if (SelectDefectData != null && SelectDefectRecordData != null)
            {
                hw_defectImageShow.ClearWindow();
                hWindow_Final2.ClearWindow();
                //hw_defectImageShow.DispImage(DefectCryImg);
                int area = Convert.ToInt16(nud_defectArea.Value.ToString());

                if (helper.cryDefectReviewHelperParam.ZoomDefectArea)
                {
                    HOperatorSet.SetPart(hw_defectImageShow.HalconWindow, SelectDefectData.CryCenterRow - area, SelectDefectData.CryCenterColumn - area, SelectDefectData.CryCenterRow + area, SelectDefectData.CryCenterColumn + area);
                }
             
                try
                {
                    if (DefectCryImages.Count > SelectLightIndex)
                    {
                        hw_defectImageShow.DispImage(DefectCryImages[SelectDefectData.LightIndex]);
                    }
                    else
                    {
                        MessageBox.Show("未存在对应道次瑕疵图片:" + SelectDefectData.LightIndex);
                    }
                }
                catch (Exception)
                {

                    Log.Error("对应道次NG图未找到，请确认检测是否保存所有道次图像");
                }


                DefectRecRegion.Dispose();
                HOperatorSet.GenRectangle2(out DefectRecRegion, SelectDefectData.CryCenterRow, SelectDefectData.CryCenterColumn, 0, (SelectDefectData.DefectWidth / 2) + 10, (SelectDefectData.DefectHeight / 2) + 10);
                hw_defectImageShow.DispObj(DefectRecRegion);
                string mes = "瑕疵宽度:" + SelectDefectData.DefectWidth + "\r\n瑕疵高度:" + SelectDefectData.DefectHeight + "\r\n瑕疵面积:" + SelectDefectData.DefectArea;
                //hw_defectImageShow.DispText(mes, "image", "red", SelectDefectData.CryCenterRow - 150, SelectDefectData.CryCenterColumn - 150, 15, "mono", "true", "false", true);

                string variaPath = RecipePath + "\\" + SelectDefectRecordData.RecipeName + "\\Products\\正检\\" + SelectDefectData.LightIndexName + "\\VariationModelParam\\";
                if (Directory.Exists(variaPath))
                {
                    DirectoryInfo dir = new DirectoryInfo(variaPath);
                    DirectoryInfo[] dirItem = dir.GetDirectories();
                    DirectoryInfo item = dirItem.FirstOrDefault();
                    FileInfo[] files = item.GetFiles("VariationMeanImage.bmp");
                    FileInfo file = files.FirstOrDefault();
                    if (file != null)
                    {
                        if (helper.cryDefectReviewHelperParam.ZoomDefectArea)
                        {
                            HOperatorSet.SetPart(hWindow_Final2.HalconWindow, SelectDefectData.CryCenterRow - 150, SelectDefectData.CryCenterColumn - 150, SelectDefectData.CryCenterRow + 150, SelectDefectData.CryCenterColumn + 150);
                        }
                     
                        HObject modelImg;
                        HOperatorSet.ReadImage(out modelImg, file.FullName);
                        hWindow_Final2.DispImage(modelImg);

                        hWindow_Final2.DispObj(DefectRecRegion);

                        System.Threading.Thread.Sleep(100);
                    }
                }

            }
        }
        void ShowReviewImage()
        {
            if (SelectDefectData != null && SelectDefectRecordData != null)
            {
                string cryReviewImgDir = CryDataPath + "\\DefectDataImg\\" + SelectDefectRecordData.ShotRow + "_" + SelectDefectRecordData.ShotColumn + "_" + SelectDefectRecordData.WaferImageRow + "_" + SelectDefectRecordData.WaferImageCol + "\\";

                if (Directory.Exists(cryReviewImgDir))
                {
                    if (File.Exists(cryReviewImgDir + "\\" + SelectDefectData.CenterRow + "_" + SelectDefectData.CenterColumn + ".bmp"))
                    {
                        HOperatorSet.ReadImage(out HObject img, cryReviewImgDir + "\\" + SelectDefectData.CenterRow + "_" + SelectDefectData.CenterColumn + ".bmp");
                        hw_reviewImage.DispImage(img);
                        string mes = "瑕疵宽度:" + SelectDefectData.DefectWidth + "\r\n瑕疵高度:" + SelectDefectData.DefectHeight + "\r\n瑕疵面积:" + SelectDefectData.DefectArea;
                        hw_reviewImage.DispText(mes, "image", "red", 10,10, 15, "mono", "true", "false", true);


                        HOperatorSet.GetImageSize(img, out HTuple width, out HTuple height);
                        HOperatorSet.GenRectangle2(out HObject DefectRec, height/2, width/2, 0, width / 4 , height/4);
                        hw_reviewImage.DispObj(DefectRec);

                        img.Dispose();
                        width.Dispose();
                        height.Dispose();
                        DefectRec.Dispose();
                    }
                }
            }
        }
        public void LoadData(WaferInspectMesCol waferMesCol)
        {
            try
            {
                if (globalWaferInspectMesCol != null)
                {
                    globalWaferInspectMesCol.DisposeData();
                }
                #region 检测相关复判
                bool haveReview = false;
                globalWaferInspectMesCol = waferMesCol;
                ImagePath += "\\" + globalWaferInspectMesCol.WaferID;
                CryDataPath = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\";
                this.Text = globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID;
                if (!globalWaferInspectMesCol.UnAllowInspect)
                {
                    string chipFilePath = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\ReviewChipInfo.csv";
                    if (!File.Exists(chipFilePath))
                    {
                        haveReview = false;
                        Log.Info("未进行复判流程" + globalWaferInspectMesCol.WaferID);
                        #region 未进行复判
                        string path = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\AOIFontChipInfo.csv";
                        PublicFuctionMeths.ReadChipInfoList(path, out globalWaferInspectMesCol.InspectAOIMap);

                        switch (helper.cryDefectReviewHelperParam.ReviewMapType)
                        {
                            case ReviewMapType.AOI:
                                {
                                    chipFilePath = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\AOIFontChipInfo.csv";
                                    if (!File.Exists(chipFilePath))
                                    {
                                        MessageBox.Show("未找到已检测Map数据");
                                    }
                                }
                                break;
                            case ReviewMapType.AOICombine:
                                {
                                    chipFilePath = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\AOICombineStateChipInfo.csv";
                                    if (!File.Exists(chipFilePath))
                                    {
                                        MessageBox.Show("未找到已进行合档后的Map数据");
                                    }
                                }
                                break;
                            default:
                                break;
                        }

                        PublicFuctionMeths.ReadChipInfoList(chipFilePath, out globalWaferInspectMesCol.InspectMap);
                        #endregion
                    }
                    else
                    {
                        #region 已有复判数据
                        haveReview = true;
                        Log.Info("曾进行复判流程||" + globalWaferInspectMesCol.WaferID);
                        string path = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\AOIReviewChipInfo.csv";
                        PublicFuctionMeths.ReadReviewChipInfoList(path, out globalWaferInspectMesCol.InspectAOIMap);

                        PublicFuctionMeths.ReadReviewChipInfoList(chipFilePath, out globalWaferInspectMesCol.InspectMap);
                        #endregion
                    }



                    foreach (ChipInfo item in globalWaferInspectMesCol.InspectMap)
                    {
                        if (item is ChipInfoBase)
                        {
                            globalWaferInspectMesCol.InspectBaseMap.Add(item);
                        }
                    }
                    wfg_map.UpdateMap(globalWaferInspectMesCol.InspectBaseMap);

                    globalWaferInspectMesCol.globalInspectPlat = new VisionInspectPlat(RecipePath, globalWaferInspectMesCol.RecipeName, InspectionSystem.InspectPlatType.正检);
                    string mes;
                    if (!globalWaferInspectMesCol.globalInspectPlat.IsInitFinish(out mes))
                    {
                        MessageBox.Show(mes);
                    }
                    pnl_light.Controls.Clear();
                    for (int i = 0; i < globalWaferInspectMesCol.globalInspectPlat.InspectItems.Count; i++)
                    {
                        if (globalWaferInspectMesCol.globalInspectPlat.InspectItems[i].inspectItemParam.UseToInspect)
                        {
                            RadioButton rb = new RadioButton();
                            rb.Text = i.ToString();
                            rb.Width = 40;
                            rb.Location = new Point(10 + rb.Width * i, 10);
                            rb.CheckedChanged += Rb_ShowImgCheckedChanged;
                            rb.TabIndex = i;
                            if (i == 0)
                            {
                                rb.Checked = true;
                            }
                            pnl_light.Controls.Add(rb);
                        }
                      
                    }

                    CalChipBinData(globalWaferInspectMesCol.ChipsMes, globalWaferInspectMesCol.InspectMap);

                    if (Directory.Exists(DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\DefectData"))
                    {
                     
                        DirectoryInfo defectInfo = new DirectoryInfo(CryDataPath + "\\DefectData");
                        FileInfo[] defectFiles = defectInfo.GetFiles("*.xml");

                        foreach (ChipInfo item in globalWaferInspectMesCol.InspectMap)
                        {
                            if (helper.cryDefectReviewHelperParam.ReviewBin.Contains(item.m_Bin.ToString()) || item.IsReview)
                            {
                                FileInfo file = defectFiles.FirstOrDefault(s => s.Name.Equals(item.m_RowIndex + "_" + item.m_ColIndex + "_" + item.m_row_Image + "_" + item.m_col_Image + ".xml"));
                                if (file != null)
                                {
                                    CryRecordData cryData = XmlSerializer<CryRecordData>.Load(file.FullName);
                                    if (cryData != null)
                                    {
                                        cryData.SetWaferPoint(item.m_waferrow, item.m_wafercol);
                                        cryData.SetWaferImagePoint(item.m_row_Image, item.m_col_Image);

                                        foreach (CryDefectData data in cryData.DefectDatas)
                                        {
                                            if (!haveReview)
                                            {
                                                data.IsCheck = false;
                                                data.DefectName = "NG";
                                            }
                                            DefectCategory cate = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.DefectName == data.DefectName);
                                            if (cate != null)
                                            {
                                                cryData.ColorPrioritys.Add(new CryRecordData.ColorPriority(cate.DefectColor.ToArgb(), cate.Priority, cate.Bin, cate.DefectName));
                                            }
                                            else
                                            {
                                                Log.Error("获取不到对应瑕疵名称:" + data.DefectName);
                                            }
                                        }

                                        cryData.DefectDataDeal(helper.cryDefectReviewHelperParam.DisPlayNum, helper.cryDefectReviewHelperParam.SortType);
                                        globalWaferInspectMesCol.CryDefectRecordDatas.Add(cryData);
                                    }
                                    else
                                    {
                                        Log.Error("加载晶粒瑕疵数据失败:" + file.FullName);
                                    }
                                }
                                else
                                {
                                    Log.Error("瑕疵文件夹中:" + CryDataPath + "\\DefectData||找不到晶粒瑕疵文件:" + item.m_RowIndex + "_" + item.m_ColIndex + "_" + item.m_row_Image + "_" + item.m_col_Image + ".xml");
                                }
                            }
                        }
                        if (DefectDatas!=null)
                        {
                            DefectDatas.Clear();
                            DefectDatas = null;
                        }
                        DefectDatas = new BindingList<CryDefectData>();
                        DefectDatas.ListChanged += DefectDatas_ListChanged;
                        OriDefectDatas = new BindingList<CryDefectData>();
                        dtgv_defectList.DataSource = DefectDatas;


                        globalWaferInspectMesCol.GetAllCryDefectData(DefectDatas, OriDefectDatas);


                        chipDataForm = new FormChipDatas(globalWaferInspectMesCol.ChipsMes, helper.cryDefectReviewHelperParam.DefectCategorys);
                        chipDataForm.Dock = DockStyle.Fill;
                        chipDataForm.TopLevel = false;
                        chipDataForm.Show();
                        tableLayoutPanel1.Controls.Add(chipDataForm, 0, 0);

                        dtgv_defectList.Columns["WaferRow"].SortMode = DataGridViewColumnSortMode.Automatic;
                        dtgv_defectList.Columns["WaferColumn"].SortMode = DataGridViewColumnSortMode.Automatic;

                        dtgv_defectList.Columns["WaferRow"].Width = 50;
                        dtgv_defectList.Columns["WaferColumn"].Width = 50;
                        dtgv_defectList.Columns["IsCheck"].Width = 30;

                        clbx_category.Items.Clear();

                        foreach (var item in helper.cryDefectReviewHelperParam.DefectCategorys)
                        {
                            clbx_category.Items.Add(item.DefectName);
                        }

                    }
                    else
                    {
                        Log.Error("未找到瑕疵信息文件夹,请确认是否设置保留瑕疵文件" + DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\DefectData");
                    }
                }
               
                #endregion

                #region 量测相关复判
                string measureFilePath = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\MeasureResult.xml";
                if (File.Exists(measureFilePath))
                {
                    globalWaferInspectMesCol.resultdata = PublicFuctionMeth.XmlSerializer<CMeasureResult>.Load(measureFilePath);

                    measureResultDatas = new BindingList<CMeasureItemResultData>();

                    oriMeasureResultDatas = new BindingList<CMeasureItemResultData>();
                    clbx_cry.Items.Clear();
                 
                    foreach (var item in globalWaferInspectMesCol.resultdata.cryResult)
                    {
                        foreach (var meaData in item.itemResults)
                        {
                            measureResultDatas.Add(meaData);
                            oriMeasureResultDatas.Add(meaData);
                        }

                        clbx_cry.Items.Add("晶粒|" + item.nRow + "_" + item.nCol);
                    }
                    dtgv_measureItem.DataSource = measureResultDatas;
                    dtgv_measureItem.Columns["nRow"].SortMode = DataGridViewColumnSortMode.Automatic;
                    dtgv_measureItem.Columns["nCol"].SortMode = DataGridViewColumnSortMode.Automatic;
                }

                #endregion

            }
            catch (Exception ex)
            {
                Log.Error("加载瑕疵数据出现异常" + ex.Message);
                Log.Exception(ex);
            }
        }

        private void DefectDatas_ListChanged(object sender, ListChangedEventArgs e)
        {
            switch (e.ListChangedType)
            {
                case ListChangedType.Reset:
                    break;
                case ListChangedType.ItemAdded:
                    break;
                case ListChangedType.ItemDeleted:
                    break;
                case ListChangedType.ItemMoved:
                    break;
                case ListChangedType.ItemChanged:
                    {
                        if (e.PropertyDescriptor.Name=="DefectName")
                        {
                            DefectCategory defec = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.DefectName == DefectDatas[e.NewIndex].DefectName);
                            if (defec != null)
                            {
                                dtgv_defectList.Rows[e.NewIndex].Cells["DefectName"].Style.BackColor = Color.FromArgb(defec.mColor);
                            }
                            else
                            {
                                dtgv_defectList.Rows[e.NewIndex].Cells["DefectName"].Style.BackColor = Color.DarkRed;
                            }
                        }
                        else
                        {

                        }

                     
                    }
                    break;
                case ListChangedType.PropertyDescriptorAdded:
                    break;
                case ListChangedType.PropertyDescriptorDeleted:
                    break;
                case ListChangedType.PropertyDescriptorChanged:
                    break;
                default:
                    break;
            }
        }

        public void CalChipBinData(ChipsMesCol chipMes, List<ChipInfo> Chips)
        {
            chipMes.AllNum = Chips.Count;

            foreach (ChipInfo item in Chips)
            {
                if (helper.cryDefectReviewHelperParam.ReviewBin.Contains(item.m_Bin.ToString()))
                {
                    chipMes.NGNum++;
                }
                else
                {
                    chipMes.OKNum++;
                }
                ChipBinRecord chip = chipMes.ChipsBinRecord.FirstOrDefault(s => s.Bin == item.m_Bin.ToString());
                if (chip != null)
                {
                    chip.Num++;
                }
                else
                {
                    chipMes.ChipsBinRecord.Add(new ChipBinRecord(item.m_Bin.ToString(), 1));
                }
            }

            chipMes.Ration = ((chipMes.OKNum / chipMes.AllNum) * 100).ToString("f4");
            foreach (var item in chipMes.ChipsBinRecord)
            {
                item.CalRation(chipMes.AllNum);
            }
        }
        public void FindCryRecord(CryDefectData defect)
        {
            SelectDefectRecordData = globalWaferInspectMesCol.CryDefectRecordDatas.FirstOrDefault(s => s.DefectDatas.Contains(defect));
            ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow == SelectDefectRecordData.WaferRow && s.m_wafercol == SelectDefectRecordData.WaferCol);
            if (chip != null)
            {
                wfg_map.DrawBlockShow(chip.m_waferrow, chip.m_wafercol);
                if (FindNGCryImg(chip, CryDataPath + "\\CryNGImg\\", defect))
                {

                }
                else
                {
                    ShowDefect();
                }
            }
        }

        public void FindMeasureRecord(CMeasureItemResultData data)
        {
            string measureDealImg = CryDataPath + "\\MeasureImg\\";
            string measureImg = ImagePath + "\\Measure\\";

            DirectoryInfo measureDeadImgsInfo = new DirectoryInfo(measureDealImg);
            if (Directory.Exists(measureDealImg))
            {

            }
            if (measureDeadImgsInfo.Exists)
            {
                FileInfo[] fileInfos = measureDeadImgsInfo.GetFiles();
                FileInfo info = fileInfos.FirstOrDefault(s => s.Name.Contains(data.nRow.ToString() + "_" + data.nCol.ToString() + "_" + data.strPosIndexName.ToString()));
                if (info != null)
                {
                    HObject img;
                    HTuple width,height;
                    HOperatorSet.ReadImage(out img, info.FullName);
                    HOperatorSet.GetImageSize(img, out width, out height);
                    if (data.AreaLocaRow>0&& data.AreaLocaCol>0)
                    {
                        //hw_measureDown.SetBounds(Convert.ToInt32(data.AreaLocaRow), Convert.ToInt32(data.AreaLocaCol), helper.cryDefectReviewHelperParam.screenImageShowSize, helper.cryDefectReviewHelperParam.screenImageShowSize);

                        double ROW1 = (data.AreaLocaRow - helper.cryDefectReviewHelperParam.screenImageShowSize);
                        if (ROW1 < 0)
                        {
                            ROW1 = 0;
                        }
                        else if (ROW1 > height.D)
                        {
                            ROW1 = height.D - 1;
                        }
                        double COL1 = data.AreaLocaCol - helper.cryDefectReviewHelperParam.screenImageShowSize;
                        if (COL1 < 0)
                        {
                            COL1 = 0;
                        }
                        else if (COL1 > width.D)
                        {
                            COL1 = width.D - 1;
                        }
                        double ROW2 = data.AreaLocaRow + helper.cryDefectReviewHelperParam.screenImageShowSize;
                        if (ROW2 < 0)
                        {
                            ROW2 = 0;
                        }
                        else if (ROW2 > height.D)
                        {
                            ROW2 = height.D - 1;
                        }
                        double COL2 = data.AreaLocaCol + helper.cryDefectReviewHelperParam.screenImageShowSize;
                        if (COL2 < 0)
                        {
                            COL2 = 0;
                        }
                        else if (COL2 > width.D)
                        {
                            COL2 = width.D - 1;
                        }
                        HOperatorSet.SetPart(hw_measureDown.HalconWindow, ROW1, COL1, ROW2, COL2);

                    }
                    hw_measureDown.DispImage(img);
                    img.Dispose();
                    width.Dispose();
                    height.Dispose();
                }
            }
            DirectoryInfo measureImgsInfo = new DirectoryInfo(measureImg);
            if (measureImgsInfo.Exists)
            {
             
                FileInfo[] fileInfos = measureImgsInfo.GetFiles();
                FileInfo info = fileInfos.FirstOrDefault(s => s.Name.Contains(data.nRow.ToString() + "_" + data.nCol.ToString() + "_1_" + data.strPosIndexName.ToString()));
                if (info != null)
                {
                    HObject img;
                    HTuple width, height;
                    HOperatorSet.ReadImage(out img, info.FullName);
                    HOperatorSet.GetImageSize(img, out width, out height);
                    if (data.AreaLocaRow > 0 && data.AreaLocaCol > 0)
                    {

                        double ROW1 = (data.AreaLocaRow - helper.cryDefectReviewHelperParam.screenImageShowSize);
                        if (ROW1 < 0)
                        {
                            ROW1 = 0;
                        }
                        else if (ROW1 > height.D)
                        {
                            ROW1 = height.D - 1;
                        }
                        double COL1 = data.AreaLocaCol - helper.cryDefectReviewHelperParam.screenImageShowSize;
                        if (COL1 < 0)
                        {
                            COL1 = 0;
                        }
                        else if (COL1 > width.D)
                        {
                            COL1 = width.D - 1;
                        }
                        double ROW2 = data.AreaLocaRow + helper.cryDefectReviewHelperParam.screenImageShowSize;
                        if (ROW2 < 0)
                        {
                            ROW2 = 0;
                        }
                        else if (ROW2 > height.D)
                        {
                            ROW2 = height.D - 1;
                        }
                        double COL2 = data.AreaLocaCol + helper.cryDefectReviewHelperParam.screenImageShowSize;
                        if (COL2 < 0)
                        {
                            COL2 = 0;
                        }
                        else if (COL2 > width.D)
                        {
                            COL2 = width.D - 1;
                        }
                        HOperatorSet.SetPart(hw_measureImg.HalconWindow, ROW1, COL1, ROW2, COL2);
                    }
                    hw_measureImg.DispImage(img);

                    img.Dispose();
                    width.Dispose();
                    height.Dispose();
                }
            }
        }

        #region 按键事件
        public void ProcessKey(Keys keyData)
        {
            if (keyData == Keys.Down)
            {
                int rowIndex = 0;
                if (dtgv_defectList.CurrentRow.Index < dtgv_defectList.Rows.Count - 1)
                {
                    rowIndex = dtgv_defectList.CurrentRow.Index;

                    DataGridViewCell curcell = dtgv_defectList.Rows[rowIndex + 1].Cells[0];
                    dtgv_defectList.ClearSelection();
                    dtgv_defectList.Rows[rowIndex + 1].Selected = true;
                    dtgv_defectList.CurrentCell = curcell;
                }
            }
            else if (keyData == Keys.Up)
            {
                int rowIndex = 0;
                if (dtgv_defectList.CurrentRow.Index < dtgv_defectList.Rows.Count)
                {
                    rowIndex = dtgv_defectList.CurrentRow.Index;
                    if (rowIndex > 0)
                    {
                        DataGridViewCell curcell = dtgv_defectList.Rows[rowIndex - 1].Cells[0];
                        dtgv_defectList.ClearSelection();
                        dtgv_defectList.Rows[rowIndex - 1].Selected = true;
                        dtgv_defectList.CurrentCell = curcell;
                    }
                }
            }
            else
            {
                DefectCategory cate = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.KeyValue.Equals(keyData));
                if (cate != null)
                {
                    if (cbx_reviewAllCry.Checked)
                    {
                        if (SelectDefectRecordData != null)
                        {
                            List<CryDefectData> defects = SelectDefectRecordData.DefectDatas;
                            foreach (CryDefectData item in defects)
                            {
                                ReviewDefect(cate, item);
                            }
                            int rowIndex = SelectDefectRow.Index;
                            DataGridViewRow nextCryRow = null;
                            while (rowIndex < dtgv_defectList.Rows.Count - 1)
                            {
                                nextCryRow = dtgv_defectList.Rows[rowIndex + 1];
                                if (!(nextCryRow.Cells["WaferRow"].Value.ToString() == SelectDefectData.WaferRow.ToString() &&
                                    nextCryRow.Cells["WaferColumn"].Value.ToString() == SelectDefectData.WaferColumn.ToString()))
                                {
                                    break;
                                }
                                rowIndex++;
                            }
                            if (nextCryRow != null)
                            {
                                dtgv_defectList.ClearSelection();
                                dtgv_defectList.Rows[nextCryRow.Index].Selected = true;
                                dtgv_defectList.CurrentCell = nextCryRow.Cells[0];
                            }
                        }
                    }
                    else
                    {
                        ReviewDefect(cate, SelectDefectData);
                        int rowIndex = 0;
                        if (SelectDefectRow.Index < dtgv_defectList.Rows.Count - 1)
                        {
                            rowIndex = SelectDefectRow.Index;

                            DataGridViewCell curcell = dtgv_defectList.Rows[rowIndex + 1].Cells[0];
                            dtgv_defectList.ClearSelection();
                            dtgv_defectList.Rows[rowIndex + 1].Selected = true;
                            dtgv_defectList.CurrentCell = curcell;
                        }

                    }

                }
            }
            return;
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Down)
            {
                if (dtgv_defectList.CurrentRow!=null)
                {
                    int rowIndex = 0;
                    if (dtgv_defectList.CurrentRow.Index < dtgv_defectList.Rows.Count - 1)
                    {
                        rowIndex = dtgv_defectList.CurrentRow.Index;

                        DataGridViewCell curcell = dtgv_defectList.Rows[rowIndex + 1].Cells[0];
                        dtgv_defectList.ClearSelection();
                        dtgv_defectList.Rows[rowIndex + 1].Selected = true;
                        dtgv_defectList.CurrentCell = curcell;
                    }
                }
            
            }
            else if (keyData == Keys.Up)
            {
                if (dtgv_defectList.CurrentRow!=null)
                {
                    int rowIndex = 0;
                    if (dtgv_defectList.CurrentRow.Index < dtgv_defectList.Rows.Count)
                    {
                        rowIndex = dtgv_defectList.CurrentRow.Index;
                        if (rowIndex > 0)
                        {
                            DataGridViewCell curcell = dtgv_defectList.Rows[rowIndex - 1].Cells[0];
                            dtgv_defectList.ClearSelection();
                            dtgv_defectList.Rows[rowIndex - 1].Selected = true;
                            dtgv_defectList.CurrentCell = curcell;
                        }
                    }
                }
              
            }
            else
            {
                DefectCategory cate = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.KeyValue.Equals(keyData));
                if (cate != null)
                {
                    if (cbx_reviewAllCry.Checked)
                    {
                        if (SelectDefectRecordData!=null)
                        {
                            List<CryDefectData> defects = SelectDefectRecordData.DefectDatas;
                            foreach (CryDefectData item in defects)
                            {
                                ReviewDefect(cate, item);
                            }
                            int rowIndex = SelectDefectRow.Index;
                            DataGridViewRow nextCryRow=null;
                            while (rowIndex< dtgv_defectList.Rows.Count - 1)
                            {
                                nextCryRow = dtgv_defectList.Rows[rowIndex + 1];
                                if (!(nextCryRow.Cells["WaferRow"].Value.ToString() == SelectDefectData.WaferRow.ToString() &&
                                    nextCryRow.Cells["WaferColumn"].Value.ToString() == SelectDefectData.WaferColumn.ToString()))
                                {
                                    break;
                                }
                                rowIndex++;
                            }
                            if (nextCryRow!=null)
                            {
                                dtgv_defectList.ClearSelection();
                                dtgv_defectList.Rows[nextCryRow.Index].Selected = true;
                                dtgv_defectList.CurrentCell = nextCryRow.Cells[0];
                            }
                        }
                    }
                    else
                    {
                        ReviewDefect(cate, SelectDefectData);
                        int rowIndex = 0;
                        if (SelectDefectRow.Index < dtgv_defectList.Rows.Count - 1)
                        {
                            rowIndex = SelectDefectRow.Index;

                            DataGridViewCell curcell = dtgv_defectList.Rows[rowIndex + 1].Cells[0];
                            dtgv_defectList.ClearSelection();
                            dtgv_defectList.Rows[rowIndex + 1].Selected = true;
                            dtgv_defectList.CurrentCell = curcell;
                        }

                    }

                }
            }
            return true;
        }

        public void ReviewDefect(DefectCategory cate, CryDefectData reviewData)
        {
            if (SelectDefectRecordData!=null)
            {
                ChipDefectRecord defect = globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord.FirstOrDefault(s => s.Name.Equals(reviewData.DefectName));
                if (defect != null)
                {
                    defect.Num--;
                    defect.CalRation(globalWaferInspectMesCol.ChipsMes.DefectNum);
                }
                DefectCategory defectCate = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.DefectName.Equals(reviewData.DefectName));
                SelectDefectRecordData.RemovePriorityColor(defectCate.DefectColor.ToArgb());

                reviewData.DefectName = cate.DefectName;
                reviewData.IsCheck = true;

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

                SelectDefectRecordData.AddPriorityColor(cate.DefectColor.ToArgb(), cate.Priority, cate.Bin, cate.DefectName);

                ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow.Equals(SelectDefectData.WaferRow) && s.m_wafercol.Equals(SelectDefectData.WaferColumn));
                ChipInfo AOIchip = null;

                switch (helper.cryDefectReviewHelperParam.ReviewMapType)
                {
                    case ReviewMapType.AOI:
                        {
                            AOIchip = globalWaferInspectMesCol.InspectAOIMap.Find(s => s.m_waferrow.Equals(SelectDefectData.WaferRow) && s.m_wafercol.Equals(SelectDefectData.WaferColumn));
                        }
                        break;
                    case ReviewMapType.AOICombine:
                        {
                            int rotateRow = SelectDefectData.WaferRow + globalWaferInspectMesCol.MainCombineRow;
                            int rotateCol = SelectDefectData.WaferColumn + globalWaferInspectMesCol.MainCombineColumn;
                            int oriRow, oriColumn;
                            AngleRotate.ReturnAngRotatePoint(globalWaferInspectMesCol.RotateType, rotateRow, rotateCol, out oriRow, out oriColumn);

                            AOIchip = globalWaferInspectMesCol.InspectAOIMap.FirstOrDefault(s => s.m_waferrow.Equals(oriRow) && s.m_wafercol.Equals(oriColumn));
                        }
                        break;
                    default:
                        break;
                }
                if (chip != null)
                {
                    CryRecordData.ColorPriority color = SelectDefectRecordData.SetPriorityColor();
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
                        if (cate.DefectName == "OK")
                        {
                            globalWaferInspectMesCol.ChipsMes.DefectNum--;
                        }
                        chip.NGRegionColor = color.Color;
                        chip.m_Bin = Convert.ToInt32(color.Bin);
                        chip.IsReview = true;
                        if (AOIchip != null)
                        {
                            AOIchip.NGRegionColor = color.Color;
                            AOIchip.m_Bin = Convert.ToInt32(color.Bin);
                            AOIchip.IsReview = true;
                        }
                        wfg_map.UpdateMap();
                    }

                }
            }
        }
        #endregion

        #region 控件事件
        private void tsbtn_setParam_Click(object sender, EventArgs e)
        {
            FormDefectCateGoryManager form = new FormDefectCateGoryManager(helper.cryDefectReviewHelperParam);
            form.Show();
        }
        private void tsbtn_saveParam_Click(object sender, EventArgs e)
        {
            helper.SaveParam();
        }
        private void tsbtn_saveReviewParam_Click(object sender, EventArgs e)
        {
            string saveDefectPath = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\DefectData\\";
            string filename = "";
            foreach (var item in globalWaferInspectMesCol.CryDefectRecordDatas)
            {
                filename = item.ShotRow + "_" + item.ShotColumn + "_" + item.WaferImageRow + "_" + item.WaferImageCol + ".xml";
                item.FileName = filename;
                XMLSerializer<CryRecordData>.Save(item, saveDefectPath + item.FileName);
            }

            PublicFuctionMeths.WriteReviewChipInfoList(globalWaferInspectMesCol.InspectMap, DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\ReviewChipInfo.csv");
            PublicFuctionMeths.WriteReviewChipInfoList(globalWaferInspectMesCol.InspectAOIMap, DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\AOIReviewChipInfo.csv");

            string measureFilePath = DataPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\MeasureResult.xml";

            XmlSerializer<CMeasureResult>.Save(globalWaferInspectMesCol.resultdata, measureFilePath);

        }
        private void tsbtn_reviewCombine_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex==0)
            {
                if (Recombine != null)
                {
                    Log.Info("开始导出检测结果··");
                    Recombine(globalWaferInspectMesCol);
                }
            }
            else
            {
                if (MeasureResultOut != null)
                {
                    Log.Info("开始导出量测结果··");
                    MeasureResultOut(globalWaferInspectMesCol);
                }
            }
           
        }
        private void btn_deepJudge_Click(object sender, EventArgs e)
        {
            #region old
            //Task.Run(new Action(() =>
            //{

            //try
            //{
            //    int selectIndex = 0;
            //    int lightIndex = Convert.ToInt16(nud_inspectIndex.Value);
            //    bool constIndex = cbx_ConstIndex.Checked;
            //    bool judgeConfidence = cbx_judgeConfindence.Checked;
            //    double JudgeScore = Convert.ToDouble(nud_confindenceValue.Value.ToString());

            //    HObject defectRectangle = new HObject();
            //    HObject tran = new HObject();
            //    HObject defectAreaImg = new HObject();
            //    int defectArea = Convert.ToInt16(nud_defectArea.Value.ToString());

            //    dtgv_defectList.Enabled = false;
            //    wfg_map.Enabled = false;

            //    foreach (CryDefectData item in DefectDatas)
            //    {
            //        this.Invoke(new Action(() =>
            //        {
            //            dtgv_defectList.ClearSelection();
            //            dtgv_defectList.Rows[selectIndex].Selected = true;
            //        }));
            //        try
            //        {
            //            if (constIndex)
            //            {
            //                if (item.LightIndex != lightIndex)
            //                {
            //                    selectIndex++;
            //                    continue;
            //                }
            //            }

            //            SelectDefectData = item;
            //            FindCryRecord(SelectDefectData);
            //            if (DefectCryImages.Count < lightIndex)
            //            {
            //                Log.Error("复判时找不到:R:" + item.WaferRow + "_C:" + item.WaferColumn + "的NG图片");
            //            }

            //            defectRectangle.Dispose();
            //            HOperatorSet.GenRectangle2(out defectRectangle, item.CryCenterRow, item.CryCenterColumn, 0, (item.DefectWidth / 2) + defectArea, (item.DefectHeight / 2) + defectArea);
            //            tran.Dispose();
            //            HOperatorSet.ReduceDomain(DefectCryImages[item.LightIndex], defectRectangle, out tran);
            //            defectAreaImg.Dispose();
            //            HOperatorSet.CropDomain(tran, out defectAreaImg);

            //            string DefectName = "";
            //            double score = 0;
            //            helper.DeepClassicMeth.Inspect(defectAreaImg, out DefectName, out score);
            //            DefectCategory cate;
            //            if (score > JudgeScore)
            //            {
            //                cate = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.DefectName.Equals(DefectName));
            //            }
            //            else
            //            {
            //                cate = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.DefectName.Equals("NG"));
            //            }
            //            if (cate != null)
            //            {
            //                ChipDefectRecord defect = globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord.FirstOrDefault(s => s.Name.Equals(SelectDefectData.DefectName));
            //                if (defect != null)
            //                {
            //                    defect.Num--;
            //                    defect.CalRation(globalWaferInspectMesCol.ChipsMes.DefectNum);
            //                }

            //                if (SelectDefectRecordData != null)
            //                {
            //                    SelectDefectRecordData.RemovePriorityColor(SelectDefectRow.Cells["DefectName"].Style.BackColor.ToArgb());
            //                }
            //                SelectDefectRow.Cells["DefectName"].Value = cate.DefectName;
            //                SelectDefectRow.Cells["DefectName"].Style.BackColor = cate.DefectColor;
            //                SelectDefectRow.Cells["IsCheck"].Value = true;

            //                defect = globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord.FirstOrDefault(s => s.Name.Equals(cate.DefectName));
            //                if (defect != null)
            //                {
            //                    defect.Num++;
            //                    defect.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
            //                }
            //                else
            //                {
            //                    defect = new ChipDefectRecord(cate.DefectName, 1);
            //                    defect.CalRation(globalWaferInspectMesCol.ChipsMes.DefectNum);
            //                    this.Invoke(new Action(() => { globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord.Add(defect); }));
            //                }

            //                if (SelectDefectRecordData != null)
            //                {
            //                    SelectDefectRecordData.AddPriorityColor(cate.DefectColor.ToArgb(), cate.Priority, cate.Bin, cate.DefectName);
            //                }
            //                ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow.Equals(SelectDefectData.WaferRow) && s.m_wafercol.Equals(SelectDefectData.WaferColumn));
            //                if (chip != null)
            //                {
            //                    CryRecordData.ColorPriority color = SelectDefectRecordData.SetPriorityColor();
            //                    if (color != null)
            //                    {
            //                        ChipBinRecord bin = globalWaferInspectMesCol.ChipsMes.ChipsBinRecord.FirstOrDefault(s => s.Bin.Equals(chip.m_Bin));
            //                        if (bin != null)
            //                        {
            //                            bin.Num--;
            //                            bin.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
            //                        }
            //                        bin = globalWaferInspectMesCol.ChipsMes.ChipsBinRecord.FirstOrDefault(s => s.Bin.Equals(color.Bin));
            //                        if (bin != null)
            //                        {
            //                            bin.Num++;
            //                            bin.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
            //                        }
            //                        else
            //                        {
            //                            bin = new ChipBinRecord(color.Bin, 1);
            //                            bin.CalRation(globalWaferInspectMesCol.ChipsMes.AllNum);
            //                            this.Invoke(new Action(() => { globalWaferInspectMesCol.ChipsMes.ChipsBinRecord.Add(bin); }));
            //                        }
            //                        if (bin.Bin == "1")
            //                        {
            //                            if (chip.m_Bin != "1")
            //                            {
            //                                globalWaferInspectMesCol.ChipsMes.OKNum++;
            //                                globalWaferInspectMesCol.ChipsMes.NGNum--;
            //                            }
            //                        }
            //                        else
            //                        {
            //                            if (chip.m_Bin == "1")
            //                            {
            //                                globalWaferInspectMesCol.ChipsMes.OKNum--;
            //                                globalWaferInspectMesCol.ChipsMes.NGNum++;
            //                            }
            //                        }
            //                        chip.NGRegionColor = color.Color;
            //                        chip.m_Bin = color.Bin;
            //                        wfg_map.UpdateMap();
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                Log.Error("复判时无法修改类型为:" + DefectName + ",请检查是否存在该瑕疵类型");
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            Log.Error("复判时出现异常:R:" + item.WaferRow + "_C:" + item.WaferColumn);
            //            Log.Exception(ex);
            //        }
            //        selectIndex++;
            //    }
            //    defectRectangle.Dispose();
            //    tran.Dispose();
            //    defectAreaImg.Dispose();
            //}
            //catch (Exception ex)
            //{
            //    Log.Error("复判过程出现异常:" + ex.Message);
            //    Log.Exception(ex);
            //}
            //dtgv_defectList.Enabled = true;
            //wfg_map.Enabled = true;
            //MessageBox.Show("复判结束");


            //}));
            #endregion

            #region
            this.BeginInvoke(new Action(() =>
            {
         
                chipDataForm.RegisterDtgvList();

                FormDeepInspect inspectForm = new FormDeepInspect(helper.cryDefectReviewHelperParam, CryDataPath, globalWaferInspectMesCol.lightCount, globalWaferInspectMesCol);
                inspectForm.ShowDialog();

                chipDataForm.SetDtgvList(globalWaferInspectMesCol.ChipsMes.ChipsBinRecord, globalWaferInspectMesCol.ChipsMes.ChipsDefectRecord);

                List<CryDefectData> datas = new List<CryDefectData>();

                datas.AddRange(OriDefectDatas.Where(s => s.IsCheck == true));
                
                DefectDatas.Clear();
                foreach (CryDefectData item in datas)
                {
                    DefectDatas.Add(item);
                }

                wfg_map.UpdateMap();

               
            }));
       
            #endregion
        }
        private void btn_showAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbx_category.Items.Count; i++)
            {
                clbx_category.SetItemChecked(i, false);
            }
            DefectDatas.Clear();
            foreach (CryDefectData item in OriDefectDatas)
            {
                DefectDatas.Add(item);
            }
        }
        private void btn_showFilter_Click(object sender, EventArgs e)
        {
            List<string> checkItems = new List<string>();

            for (int i = 0; i < clbx_category.Items.Count; i++)
            {
                if (clbx_category.GetItemCheckState(i) == CheckState.Checked)
                {
                    checkItems.Add(clbx_category.Items[i].ToString());
                }
            }

            List<CryDefectData> datas = new List<CryDefectData>();
            foreach (var item in checkItems)
            {
                datas.AddRange(OriDefectDatas.Where(s => s.DefectName.Equals(item)));
            }
            DefectDatas.Clear();
            foreach (CryDefectData item in datas)
            {
                DefectDatas.Add(item);
            }

        }
        private void btn_saveByCategory_Click(object sender, EventArgs e)
        {
            if (globalWaferInspectMesCol.CryDefectRecordDatas != null)
            {
                List<HObject> imgs = new List<HObject>();
                string basePath = txt_path.Text;
                string dieImgPath = "";
                int saveImgIndex = Convert.ToInt16(nud_saveImgIndex.Value);
                int count = 0;
                foreach (CryRecordData item in globalWaferInspectMesCol.CryDefectRecordDatas)
                {
                    CryRecordData.ColorPriority colr = item.SetPriorityColor();
                    if (!Directory.Exists(txt_path.Text + "\\" + colr.DefectName))
                    {
                        Directory.CreateDirectory(txt_path.Text + "\\" + colr.DefectName);
                    }


                    ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow == item.WaferRow && s.m_wafercol == item.WaferCol);
                    foreach (HObject img in imgs)
                    {
                        img.Dispose();
                    }
                    SearchCryImg(chip, CryDataPath + "\\CryNGImg\\", out imgs);
                    if (imgs.Count > saveImgIndex)
                    {
                        dieImgPath = basePath + "\\" + colr.DefectName + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + count + ".jpg";

                        HOperatorSet.WriteImage(imgs[saveImgIndex], "jpeg", 0, dieImgPath);
                    }
                    count++;
                }
            }
        }
        private void btn_saveDefectImg_Click(object sender, EventArgs e)
        {
            List<HObject> imgs = new List<HObject>();
            HObject defectRectangle = new HObject();
            int defectArea = Convert.ToInt16(nud_defectArea.Value);
            HObject defectAreaImg = new HObject();
            HObject tran = new HObject();
            string dieImgPath = "";
            string basePath = txt_path.Text;
            int count = 0;
            foreach (CryDefectData item in DefectDatas)
            {
                CryRecordData crydata = globalWaferInspectMesCol.CryDefectRecordDatas.FirstOrDefault(s => s.DefectDatas.Contains(item));
                ChipInfo chip = globalWaferInspectMesCol.InspectMap.Find(s => s.m_waferrow == crydata.WaferRow && s.m_wafercol == crydata.WaferCol);
                if (chip != null)
                {
                    foreach (HObject img in imgs)
                    {
                        img.Dispose();
                    }
                    SearchCryImg(chip, CryDataPath + "\\CryNGImg\\", out imgs);

                    defectRectangle.Dispose();
                    HOperatorSet.GenRectangle2(out defectRectangle, item.CryCenterRow, item.CryCenterColumn, 0, (item.DefectWidth / 2) + defectArea, (item.DefectHeight / 2) + defectArea);
                    tran.Dispose();
                    HOperatorSet.ReduceDomain(imgs[item.LightIndex], defectRectangle, out tran);
                    defectAreaImg.Dispose();
                    HOperatorSet.CropDomain(tran, out defectAreaImg);
                    if (!Directory.Exists(txt_path.Text + "\\" + item.DefectName))
                    {
                        Directory.CreateDirectory(txt_path.Text + "\\" + item.DefectName);
                    }

                    dieImgPath = basePath + "\\" + item.DefectName + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + count + ".jpg";
                    HOperatorSet.WriteImage(defectAreaImg, "jpeg", 0, dieImgPath);
                }
                count++;
            }
            foreach (HObject item in imgs)
            {
                item.Dispose();
            }
            imgs.Clear();
            defectRectangle.Dispose();
            defectAreaImg.Dispose();
            tran.Dispose();
        }
        private void Dtgv_defectCategory_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex != -1)
            {
                DataGridView view = sender as DataGridView;

                if (view.Columns[e.ColumnIndex].HeaderText == "瑕疵名称")
                {
                    if (e.RowIndex != -1)
                    {
                        if (helper.cryDefectReviewHelperParam.DefectCategorys.Count > e.RowIndex)
                        {
                            view.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.FromArgb(helper.cryDefectReviewHelperParam.DefectCategorys[e.RowIndex].mColor);
                        }

                    }
                }
            }
        }
        private void FormCryDefectAnalyze_FormClosing(object sender, FormClosingEventArgs e)
        {
            helper.SaveParam();
            if (DialogResult.Yes == MessageBox.Show("是否保存复检数据??", "tips", MessageBoxButtons.YesNo))
            {
                tsbtn_saveReviewParam_Click(null, null);
            }
        }
        private void dtgv_defectList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView view = (DataGridView)sender;
            DefectCategory defec = helper.cryDefectReviewHelperParam.DefectCategorys.FirstOrDefault(s => s.DefectName == view.Rows[e.RowIndex].Cells["DefectName"].Value.ToString());
            if (defec != null)
            {
                view.Rows[e.RowIndex].Cells["DefectName"].Style.BackColor = Color.FromArgb(defec.mColor);
            }
            else
            {
                view.Rows[e.RowIndex].Cells["DefectName"].Style.BackColor = Color.DarkRed;
            }
        }
        private void Rb_ShowImgCheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            if (rb.Checked)
            {
                SelectLightIndex = rb.TabIndex;
                if (DefectCryImages.Count > SelectLightIndex)
                {
                    hw_defectImageShow.DispImage(DefectCryImages[SelectLightIndex]);
                    hw_defectImageShow.DispObj(DefectRecRegion);
                    hWindow_Final2.DispObj(DefectRecRegion);
                }
            }
        }
        private void Dtgv_defectList_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgv_defectList.SelectedRows.Count > 0)
            {
                SelectDefectRow = dtgv_defectList.SelectedRows[0];
                SelectDefectData = DefectDatas[SelectDefectRow.Index];
                FindCryRecord(SelectDefectData);
            }
        }
        #endregion
        private void dtgv_measureItem_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgv_measureItem.SelectedRows.Count > 0)
            {
                SelectMeasureRow = dtgv_measureItem.SelectedRows[0];
                SelectMeasureData = measureResultDatas[SelectMeasureRow.Index];
                nud_resultData.Value = Convert.ToDecimal(SelectMeasureData.ResultData);
                FindMeasureRecord(SelectMeasureData);
            }
        }
        private void btn_showResult_Click(object sender, EventArgs e)
        {
            //Measurement.InspectSystemParam sysParam = new Measurement.InspectSystemParam();

            //sysParam.CamerePixRatio = helper.cryDefectReviewHelperParam.CamerePixRatio;
            //sysParam.MeasureSystemScale = helper.cryDefectReviewHelperParam.MeasureSystemScale;
            //Measurement.VisionInspectPlat InspectPlat = new Measurement.VisionInspectPlat(RecipePath, globalWaferInspectMesCol.RecipeName, Measurement.InspectPlatType.量测, SelectMeasureData.strPosIndexName);
            //InspectPlat.SetSystemParam(sysParam);
            //Measurement.MeasureMent_Main formMeasure = new Measurement.MeasureMent_Main(ref InspectPlat);
            //formMeasure.ShowDialog();
            //formMeasure.Dispose();
        }
        private void tsbtn_upLocationFile_Click(object sender, EventArgs e)
        {
            string fileDir = helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "\\";
            if (!Directory.Exists(helper.cryDefectReviewHelperParam.RecipeModelPath+"\\"+ globalWaferInspectMesCol.RecipeModelName))
            {
                Log.Error("配方模版文件夹不存在,请检查设置的配方模版路径是否正确！！" + helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + globalWaferInspectMesCol.RecipeModelName);
                return;
            }
            UpLoadDataFileParam upLoadDataFileParam = null;
            string mes = "";
            if (UpLoadDataFileParam.Load(helper.cryDefectReviewHelperParam.RecipeModelPath + "\\" + globalWaferInspectMesCol.RecipeModelName, out upLoadDataFileParam, out mes)) 
            {
                bool isComplete = false;
                int fileFindNum = 0;
                if (Directory.Exists(fileDir))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(fileDir);
                    do
                    {
                        isComplete = true;
                        fileFindNum++;
                        FileInfo[] fileInfos1 = directoryInfo.GetFiles();
                        //判断是否包含对应文件
                        foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in upLoadDataFileParam.NeedFiles)
                        {
                            if (item.NeedUpload)
                            {
                                if (item.CanExitSkip)
                                {
                                    if (globalWaferInspectMesCol.IsAlign)
                                    {
                                        if (fileInfos1.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.FileFlag)) == null)
                                        {
                                            Log.Error("第" + fileFindNum + "次文件不完整,缺失量测文件" + item.FileFlag + "||" + globalWaferInspectMesCol.WaferID );
                                            isComplete = false;
                                        }
                                    }
                                }
                                else
                                {
                                    if (fileInfos1.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.FileFlag)) == null)
                                    {
                                        Log.Error("第" + fileFindNum + "次文件不完整,缺失" + item.FileFlag + "||" + globalWaferInspectMesCol.WaferID);
                                        isComplete = false;
                                    }
                                }

                            }
                        }
                        System.Threading.Thread.Sleep(100);
                    } while (!isComplete && fileFindNum < upLoadDataFileParam.UploadFileFindCount);
                    if (!isComplete)
                    {
                        Log.Error("文件夹中缺失需上传文件:" + directoryInfo.FullName);
                        return ; 
                    }

                    FileInfo[] fileInfos = directoryInfo.GetFiles();
                    foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in upLoadDataFileParam.NeedFiles)
                    {
                        if (item.NeedUpload)
                        {
                            FileInfo fileInfo = fileInfos.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.FileFlag));

                            if (fileInfo != null)
                            {
                                switch (item.FileType)
                                {
                                    case PublicFuctionMeth.FileType.Report:
                                        UploadReport(fileInfo, item);
                                        break;
                                    case PublicFuctionMeth.FileType.Probe:
                                        UploadProbe(fileInfo, item);
                                        break;
                                    case PublicFuctionMeth.FileType.AOIMapImg:
                                        UploadMapImg(fileInfo, item);
                                        break;
                                    case PublicFuctionMeth.FileType.CombineMapImg:
                                        UploadMapImg(fileInfo, item);
                                        break;
                                    case PublicFuctionMeth.FileType.OCRImg:
                                        break;
                                    case PublicFuctionMeth.FileType.Measure:
                                        UploadMeasureReport(fileInfo, item);
                                        break;
                                    case PublicFuctionMeth.FileType.MeasureReoprt:
                                        UploadMeasureReport(fileInfo, item);
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                    }
                }
                else
                {
                    Log.Error("文件夹不存在" + fileDir);
                    return ;
                }
            }

            Log.Info(globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + globalWaferInspectMesCol.WaferID + "文件上传完成");
        }
        #region 上传文件
        private void UploadReport(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile)
        {
            #region 报表
            try
            {
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");
                Encoding encoding = Encoding.Default;
                switch (needFile.UploadFileEncodingTypes)
                {
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF7:
                        encoding = Encoding.UTF7;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.BigEndianUnicode:
                        encoding = Encoding.BigEndianUnicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Unicode:
                        encoding = Encoding.Unicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Default:
                        encoding = Encoding.Default;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.ASCII:
                        encoding = Encoding.ASCII;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8:
                        encoding = Encoding.UTF8;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8_BOM:
                        encoding = new UTF8Encoding(true);
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF32:
                        encoding = Encoding.UTF32;
                        break;
                    default:
                        break;
                }


                if (needFile.SaveOnSameFile)//若要保存一批片子跑完再上,则先保存到一个过渡的文件中
                {
                    string HeadTextdata = "";
                    List<string> Valuedata = new List<string>();
                    using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                    {
                        HeadTextdata = sr.ReadLine();//读标题
                        while (!sr.EndOfStream)
                        {
                            Valuedata.Add(sr.ReadLine());//数据
                        }

                        sr.Close();
                    }
                    string colfileName = "#SameFile" + needFile.FileFlag + "#" + name;
                    if (File.Exists(helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName))
                    {
                        using (StreamWriter sw = new StreamWriter(helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName, true, encoding))
                        {
                            foreach (string data in Valuedata)
                            {
                                sw.WriteLine(data);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    else
                    {

                        using (StreamWriter sw = new StreamWriter(helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName, true, encoding))
                        {
                            sw.WriteLine(HeadTextdata);
                            foreach (string data in Valuedata)
                            {
                                sw.WriteLine(data);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }

                }
                else
                {
                    string HeadTextdata = "";
                    List<string> Valuedata = new List<string>();
                    //读取出文件
                    using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                    {
                        HeadTextdata = sr.ReadLine();//读标题
                        while (!sr.EndOfStream)
                        {
                            Valuedata.Add(sr.ReadLine());
                        }
                        sr.Close();
                    }
                    if (needFile.AppendTofile)
                    {
                        #region 添加进文件中
                        foreach (var uploadPath in needFile.UploadPaths)
                        {
                            string path;
                            if (uploadPath.AddDayTime)
                            {
                                if (uploadPath.appTypes.Count > 0)
                                {
                                    path = uploadPath.UploadPath + "\\";
                                    foreach (var item in uploadPath.appTypes)
                                    {
                                        switch (item)
                                        {
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                                path += globalWaferInspectMesCol.WaferID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                                path += globalWaferInspectMesCol.WaferID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                                path += globalWaferInspectMesCol.RecipeName + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                                path += globalWaferInspectMesCol.CassetID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                                path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                                path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                                path += globalWaferInspectMesCol.MachineID + "\\";
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                }

                            }
                            else
                            {
                                path = uploadPath.UploadPath;
                            }


                            if (File.Exists(path + "\\" + name))
                            {
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                            else
                            {
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    sw.WriteLine(HeadTextdata);
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                        }

                        #endregion
                    }
                    else
                    {
                        foreach (var uploadPath in needFile.UploadPaths)
                        {
                            string path;
                            if (uploadPath.AddDayTime)
                            {
                                if (uploadPath.appTypes.Count > 0)
                                {
                                    path = uploadPath.UploadPath + "\\";
                                    foreach (var item in uploadPath.appTypes)
                                    {
                                        switch (item)
                                        {
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                                path += globalWaferInspectMesCol.WaferID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                                path += globalWaferInspectMesCol.Station + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                                path += globalWaferInspectMesCol.RecipeName + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                                path += globalWaferInspectMesCol.CassetID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                                path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                                path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                                path += globalWaferInspectMesCol.MachineID + "\\";
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                }
                            }
                            else
                            {
                                path = uploadPath.UploadPath;
                            }
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }
                            //using (File.Create(uploadPath.UploadPath + "\\" + name)) { }
                            //File.Copy(fileInfo.FullName, uploadPath.UploadPath + "\\" + name, true);
                            using (StreamWriter sw = new StreamWriter(path + "\\" + name, false, encoding))
                            {
                                sw.WriteLine(HeadTextdata);
                                foreach (string data in Valuedata)
                                {
                                    sw.WriteLine(data);
                                }
                                sw.Flush();
                                sw.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("上传报表文件异常" + fileInfo.FullName);
                Log.Exception(ex);
            }


            #endregion
        }
        private void UploadProbe(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile)
        {
            try
            {
                #region 点测文件
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");


                if (File.Exists(fileInfo.FullName))
                {
                    Encoding encoding = Encoding.Default;
                    switch (needFile.UploadFileEncodingTypes)
                    {
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF7:
                            encoding = Encoding.UTF7;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.BigEndianUnicode:
                            encoding = Encoding.BigEndianUnicode;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Unicode:
                            encoding = Encoding.Unicode;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Default:
                            encoding = Encoding.Default;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.ASCII:
                            encoding = Encoding.ASCII;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8:
                            encoding = Encoding.UTF8;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8_BOM:
                            encoding = new UTF8Encoding(true);
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF32:
                            encoding = Encoding.UTF32;
                            break;
                        default:
                            break;
                    }

                    List<string> Valuedata = new List<string>();
                    //读取出文件
                    using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                    {
                        while (!sr.EndOfStream)
                        {
                            Valuedata.Add(sr.ReadLine());
                        }
                        sr.Close();
                    }


                    foreach (var uploadPath in needFile.UploadPaths)
                    {
                        string path;
                        if (uploadPath.AddDayTime)
                        {
                            if (uploadPath.appTypes.Count > 0)
                            {
                                path = uploadPath.UploadPath + "\\";
                                foreach (var item in uploadPath.appTypes)
                                {
                                    switch (item)
                                    {
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                            path += globalWaferInspectMesCol.WaferID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                            path += globalWaferInspectMesCol.Station + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                            path += globalWaferInspectMesCol.RecipeName + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                            path += globalWaferInspectMesCol.CassetID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                            path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                            path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                            path += globalWaferInspectMesCol.MachineID + "\\";
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                            }

                        }
                        else
                        {
                            path = uploadPath.UploadPath;
                        }

                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        //using (File.Create(uploadPath.UploadPath + "\\" + name)) { }
                        //File.Copy(fileInfo.FullName, uploadPath.UploadPath + "\\" + name, true);

                        using (StreamWriter sw = new StreamWriter(path + "\\" + name, false, encoding))
                        {
                            foreach (string data in Valuedata)
                            {
                                sw.WriteLine(data);
                            }
                            sw.Flush();
                            sw.Close();
                        }

                    }

                }
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("上传点测文件异常" + fileInfo.FullName);
                Log.Exception(ex);
            }

        }
        private void UploadMeasureReport(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile)
        {
            #region 量测文件
            try
            {
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");
                Encoding encoding = Encoding.Default;
                switch (needFile.UploadFileEncodingTypes)
                {
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF7:
                        encoding = Encoding.UTF7;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.BigEndianUnicode:
                        encoding = Encoding.BigEndianUnicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Unicode:
                        encoding = Encoding.Unicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Default:
                        encoding = Encoding.Default;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.ASCII:
                        encoding = Encoding.ASCII;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8:
                        encoding = Encoding.UTF8;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8_BOM:
                        encoding = new UTF8Encoding(true);
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF32:
                        encoding = Encoding.UTF32;
                        break;
                    default:
                        break;
                }
                string HeadTextdata = "";
                List<string> Valuedata = new List<string>();
                using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                {
                    HeadTextdata = sr.ReadLine();//读标题
                    while (!sr.EndOfStream)
                    {
                        Valuedata.Add(sr.ReadLine());//数据
                    }

                    sr.Close();
                }
                if (needFile.SaveOnSameFile)
                {

                    string colfileName = "#SameFile" + needFile.FileFlag + "#" + name;
                    if (File.Exists(helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName))
                    {
                        using (StreamWriter sw = new StreamWriter(helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName, true, encoding))
                        {
                            foreach (string item in Valuedata)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    else
                    {
                        using (StreamWriter sw = new StreamWriter(helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName, true, encoding))
                        {
                            sw.WriteLine(HeadTextdata);
                            foreach (string item in Valuedata)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }

                }
                else
                {
                    foreach (var uploadPath in needFile.UploadPaths)
                    {
                        string path = "";


                        if (uploadPath.AddDayTime)
                        {
                            if (uploadPath.appTypes.Count > 0)
                            {
                                path = uploadPath.UploadPath + "\\";
                                foreach (var item in uploadPath.appTypes)
                                {
                                    switch (item)
                                    {
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                            path += globalWaferInspectMesCol.WaferID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                            path += globalWaferInspectMesCol.WaferID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                            path += globalWaferInspectMesCol.RecipeName + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                            path += globalWaferInspectMesCol.CassetID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                            path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                            path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                            path += globalWaferInspectMesCol.MachineID + "\\";
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                            }
                        }
                        else
                        {
                            path = uploadPath.UploadPath;
                        }
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        try
                        {
                            if (File.Exists(path + "\\" + name))
                            {
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                            else
                            {
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    sw.WriteLine(HeadTextdata);
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                        }
                        catch (Exception)
                        {
                            FileStream str = File.Create(path + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + "副本" + name);
                            str.Close();
                            using (StreamWriter sw = new StreamWriter(path + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + "副本" + name, true, encoding))
                            {
                                sw.WriteLine(HeadTextdata);
                                foreach (string data in Valuedata)
                                {
                                    sw.WriteLine(data);
                                }
                                sw.Flush();
                                sw.Close();
                            }
                            Log.Info("已创建副本");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("上传量测报表文件异常" + fileInfo.FullName);
                Log.Exception(ex);
            }

            #endregion
        }
        private void UploadMapImg(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile)
        {
            try
            {
                #region MapImg
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");
                if (File.Exists(fileInfo.FullName))
                {
                    foreach (var uploadPath in needFile.UploadPaths)
                    {
                        string path;
                        if (uploadPath.AddDayTime)
                        {
                            if (uploadPath.appTypes.Count > 0)
                            {
                                path = uploadPath.UploadPath + "\\";
                                foreach (var item in uploadPath.appTypes)
                                {
                                    switch (item)
                                    {
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                            path += globalWaferInspectMesCol.WaferID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                            path += globalWaferInspectMesCol.Station + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                            path += globalWaferInspectMesCol.RecipeName + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                            path += globalWaferInspectMesCol.CassetID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                            path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                            path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                            path += globalWaferInspectMesCol.MachineID + "\\";
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                            }
                        }
                        else
                        {
                            path = uploadPath.UploadPath;
                        }
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        using (File.Create(path + "\\" + name)) { }
                        File.Copy(fileInfo.FullName, path + "\\" + name, true);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("上传Map文件异常" + fileInfo.FullName);
                Log.Exception(ex);
            }

        }
        #endregion
        private void btn_line_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectMeasureData!=null)
                {
                    HTuple hwindow = hw_measureImg.HalconWindow;
                    //使显示窗体获取焦点
                    this.hw_measureImg.Focus();

                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "fill");
                
                    //图像移动和缩放功能失效

                    hw_measureImg.DrawModel = true;
                    HTuple row1, col1, row2, col2;
                    HOperatorSet.DrawLine(hwindow, out row1, out col1, out row2, out col2);

                    hw_measureImg.DrawModel = false;

                    HObject tran;
                    HOperatorSet.GenContourPolygonXld(out tran, new HTuple(row1.D).TupleConcat(row2.D), new HTuple(col1.D).TupleConcat(col2.D));

                    HTuple leng;
                    HOperatorSet.LengthXld(tran, out leng);

                    double value = leng.D * SelectMeasureData.PixelValue;
                    nud_resultData.Value = Convert.ToDecimal(value);

                    hw_measureImg.DispObj(tran, Color.Red);

                    leng.Dispose();
                    row1.Dispose();
                    col1.Dispose();
                    row2.Dispose();
                    col2.Dispose();
                    tran.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btn_circle_Click(object sender, EventArgs e)
        {
            try
            {

                HTuple hwindow = hw_measureImg.HalconWindow;
                //使显示窗体获取焦点
                this.hw_measureImg.Focus();

                HOperatorSet.SetColor(hwindow, "red");
                HOperatorSet.SetDraw(hwindow, "fill");


                HTuple row1, col1, radius;
                //图像移动和缩放功能失效

                hw_measureImg.DrawModel = true;
                HOperatorSet.DrawCircle(hwindow, out row1, out col1, out radius);

                hw_measureImg.DrawModel = false;

                HObject tran;
                HOperatorSet.GenCircleContourXld(out tran, row1, col1, radius, 0, 6.28318, "positive", 1);
                HOperatorSet.SmallestCircleXld(tran,out row1,out col1,out radius);

                double value = radius.D * SelectMeasureData.PixelValue;
                nud_resultData.Value = Convert.ToDecimal(value * 2);

                hw_measureImg.DispObj(tran, Color.Red);

                row1.Dispose();
                col1.Dispose();
                radius.Dispose();
                tran.Dispose();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btn_setData_Click(object sender, EventArgs e)
        {
            if (SelectMeasureData != null)
            {
                SelectMeasureData.ResultData = nud_resultData.Value.ToString();
                SelectMeasureData.ResultDiffData = Math.Abs(Convert.ToDouble(nud_resultData.Value) - SelectMeasureData.StandardValue).ToString();
                SelectMeasureRow.Cells["ResultState"].Value = "OK";
                SelectMeasureRow.Cells["ResultState"].Style.BackColor = Color.Green;

                if (dtgv_measureItem.RowCount-1>SelectMeasureRow.Index)
                {
                    dtgv_measureItem.CurrentCell = dtgv_measureItem.Rows[SelectMeasureRow.Index + 1].Cells[0];
                }
              
            }
        }
        private void dtgv_measureItem_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex==9||e.RowIndex==17)
            {

            }
            if (dtgv_measureItem.Rows[e.RowIndex].Cells["ResultState"].Value.ToString() == "OK")
            {
                dtgv_measureItem.Rows[e.RowIndex].Cells["ResultState"].Style.BackColor = Color.Green;
            }
            else if (dtgv_measureItem.Rows[e.RowIndex].Cells["ResultState"].Value.ToString() == "NG")
            {
                dtgv_measureItem.Rows[e.RowIndex].Cells["ResultState"].Style.BackColor = Color.Red;
            }
            else
            {
                dtgv_measureItem.Rows[e.RowIndex].Cells["ResultState"].Style.BackColor = Color.AliceBlue;
            }
        }
        private void cbx_selectNG_CheckedChanged(object sender, EventArgs e)
        {
            measureResultDatas.Clear();
          
            if (cbx_selectNG.Checked)
            {
                foreach (var item in oriMeasureResultDatas)
                {
                    if (item.ResultState == "NG")
                    {
                        measureResultDatas.Add(item);
                    }
                }
            }
            else
            {
                clbx_cry.ClearSelected();
                foreach (var item in oriMeasureResultDatas)
                {
                    measureResultDatas.Add(item);
                }
            }
        }

        private void clbx_cry_ItemCheck(object sender, ItemCheckEventArgs e)
        {
         
        

        }

        private void clbx_cry_SelectedValueChanged(object sender, EventArgs e)
        {

            List<string> checkItems = new List<string>();


            for (int i = 0; i < clbx_cry.Items.Count; i++)
            {
                if (clbx_cry.GetItemCheckState(i) == CheckState.Checked)
                {
                    checkItems.Add(clbx_cry.Items[i].ToString());
                }
            }
            measureResultDatas.Clear();
            if (checkItems.Count>0)
            {

                foreach (var item in checkItems)
                {
                    string mes = item.Split('|').Last();
                    string r = mes.Split('_').First();
                    string c = mes.Split('_').Last();
                    IEnumerable<CMeasureItemResultData> data = oriMeasureResultDatas.Where(s => s.nRow == Convert.ToInt32(r) && s.nCol == Convert.ToInt32(c));
                    foreach (var item1 in data)
                    {
                        measureResultDatas.Add(item1);
                    }
                }
            }
            else
            {
                foreach (var item in oriMeasureResultDatas)
                {
                    measureResultDatas.Add(item);
                }
            }
        
          
        }
    }
}
