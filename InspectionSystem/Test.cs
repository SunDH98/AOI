using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;
using System.Xml;
using System.Text.RegularExpressions;
using Inspection_COT;
using Wly_ViewROI;

namespace Inspection_COT
{
    public partial class Test : Form
    {
        public Test()
        {
            InitializeComponent();
            Init();
        }
        private HTuple hv_StartFovTime = 0;
        private HTuple hv_EndFovTime = 0;
        private HTuple hv_SecondsFOV = 0;

        private static bool LocationFlag = false;   //将定位和检测显示结果分开
        private bool MoveFlag = true;

        private static HTuple DieWidth = 0;    //一颗晶粒的原始长和宽
        private static HTuple DieHeight = 0;
        private HObject ho_DieRectangle = null;

        private HObject ho_Image = null;
        private HWndCtrl viewController;
        private ROIController roiController;
        //private int state = -1;
        private Point clickPos;

        private static int PanelWidth = 0;       //图像显示控件所在容器的原始大小
        private static int PanelHeight = 0;
        private static int ImageInfoPanelWidth = 0;   //图像信息控件原始大小
        private static int ImageInfoPanelHeight = 0;
        private static int GroupBox1Width = 0;   //功能设置部分原始大小
        private static int GroupBox1Height = 0;

        //更新显示界面的配置文件路径
        public string ConfigPath = Application.StartupPath + "\\Config\\config.xml";
        public string ConfigFolderPath = Application.StartupPath + "\\Config\\";
        AppConfig appConfig = new AppConfig();

        //当选定工程文件时，这里应该传入相应的地址和工程名称

        public static string sProductSetPath = @"C:\Products\";
        public static string iProductID = "96";

        private static int iCaptureIndex = 1;

        Inspection_COT.InspProduct inspProduct = new Inspection_COT.InspProduct();
        List<Inspection_COT.InspCriteria> ListInspCriteria = new List<Inspection_COT.InspCriteria>();
        List<Inspection_COT.InspImage> ListInspImage = new List<Inspection_COT.InspImage>();
        Inspection_COT.InspCriteria inspCriteria = new InspCriteria();
        Inspection_COT.InspImage inspImage  = new Inspection_COT.InspImage();
        Inspection_COT.InspectionFlow cotflow = new Inspection_COT.InspectionFlow();
        Inspection_COT.InspectionFlow.InspResult inspResult = new Inspection_COT.InspectionFlow.InspResult();

        string strLogPath = "C:\\Products\\Log\\";    //保存的文件地址，更新到对应的inspProduct中，可以在外层定义更改保存地址
        string hv_casepath = "C:\\Products\\Log\\";   //保存文件地址



        private void Init()
        {
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_DieRectangle);

            PanelWidth = panel1.Width;
            PanelHeight = panel1.Height;
            ImageInfoPanelWidth = ImageInfo_Panel.Width;
            ImageInfoPanelHeight = ImageInfo_Panel.Height;
            GroupBox1Width = groupBox1.Width;
            GroupBox1Height = groupBox1.Height;

            radioButton1.Checked = true;

            AppConfig.SaveLoadAppConfigXML(ConfigFolderPath, false, ref appConfig);
            sProductSetPath = appConfig.ConfigFile.FileFolder + "\\";
            iProductID = appConfig.ConfigFile.ProductID;

            //XmlDocument xmldoc = new XmlDocument();
            //xmldoc.Load(ConfigPath);

            //XmlElement Elem = xmldoc.DocumentElement;

            //XmlNodeList nodelist = xmldoc.GetElementsByTagName("AppSet");
            //XmlNodeList childnodelist = nodelist[0].ChildNodes;
            //foreach (XmlNode node in childnodelist)
            //{
            //    if ("FileFolder" == node.Name)
            //    {
            //        sProductSetPath = node.InnerText + "\\";
            //    }
            //    if ("ProductID" == node.Name)
            //    {
            //        iProductID = Convert.ToInt32(node.InnerText);
            //    }
            //}

            Product_TextBox.Text = sProductSetPath + iProductID.ToString() + "\\";

            viewController = new HWndCtrl(this.hWind);
            roiController = new ROIController();
            viewController.useROIController(roiController);
            viewController.setViewState(HWndCtrl.MODE_VIEW_ZOOM);
            viewController.setViewState(HWndCtrl.MODE_VIEW_MOVE);
            //state = HWndCtrl.MODE_VIEW_NONE;

            this.hWind.SizeChanged += (s, e) =>
            {
                this.viewController.repaint();
            };
            this.hWind.MouseDown += (s, e) =>
            {
                clickPos.X = e.X;
                clickPos.Y = e.Y;
            };
            //鼠标点击图像显示控件并松开之后，重绘定位结果（如果有）
            this.hWind.MouseUp += (s, e) =>
            {
                if (LocationFlag && inspImage != null)
                {
                    dev_display_shape_matching_results(inspImage.hv_ModelID, "red", inspResult.RowList, inspResult.ColList, inspResult.AngleList, 1, 1, 0, hWind.HalconWindow);
                    dev_display_shape_matching_results(inspImage.hv_MarkModelID, "red", inspResult.ResultMarkInfo.dAlignedMarkRow, inspResult.ResultMarkInfo.dAlignedMarkCol, inspResult.ResultMarkInfo.dAlignedMarkAngle, inspResult.ResultMarkInfo.dAlignedMarkScore, 1, 1, 0, hWind.HalconWindow);
                }
                else
                {
                    ShowResult(ref inspResult.ho_AllResult, hWind.HalconWindow);
                    HObject ho_EmptyObj = null;
                    HTuple hv_IsEqual = null;
                    HOperatorSet.GenEmptyObj(out ho_EmptyObj);
                    HOperatorSet.TestEqualObj(ho_DieRectangle, ho_EmptyObj, out hv_IsEqual);
                    if (hv_IsEqual != 1)
                    {
                        HOperatorSet.DispObj(ho_DieRectangle, hWind.HalconWindow);
                    }
                }
                
            };
            //滚轮缩放之后，重绘显示图像
            this.hWind.MouseWheel += (s, e) =>
            {
                var obj = s as Control;
                if (e.X > obj.Location.X && e.X < obj.Location.X + obj.Width
                    && e.Y > obj.Location.Y && e.Y < obj.Location.Y + obj.Height)
                {
                    this.viewController.repaint();
                    if (LocationFlag && inspImage != null)
                    {
                        dev_display_shape_matching_results(inspImage.hv_ModelID, "red", inspResult.RowList, inspResult.ColList, inspResult.AngleList, 1, 1, 0, hWind.HalconWindow);
                        dev_display_shape_matching_results(inspImage.hv_MarkModelID, "red", inspResult.ResultMarkInfo.dAlignedMarkRow, inspResult.ResultMarkInfo.dAlignedMarkCol, inspResult.ResultMarkInfo.dAlignedMarkAngle, inspResult.ResultMarkInfo.dAlignedMarkScore, 1, 1, 0, hWind.HalconWindow);
                    }
                    else
                    {
                        ShowResult(ref inspResult.ho_AllResult, hWind.HalconWindow);
                        HObject ho_EmptyObj = null;
                        HTuple hv_IsEqual = null;
                        HOperatorSet.GenEmptyObj(out ho_EmptyObj);
                        HOperatorSet.TestEqualObj(ho_DieRectangle,ho_EmptyObj,out hv_IsEqual);
                        if (hv_IsEqual != 1)
                        {
                            HOperatorSet.DispObj(ho_DieRectangle, hWind.HalconWindow);
                        }
                    }
                }
            };
        }

        private bool InitInspectPara()
        {
            try
            {
                //先清除List数据，防止之前文件的干扰
                ListInspImage.Clear();
                ListInspCriteria.Clear();

                //读入Product配置文件内容
                inspProduct.strLogPath = strLogPath;    //如果保存文件的话，保存的地址为这里定义的地址
                InspProduct.SaveLoadInspProduct(sProductSetPath + iProductID.ToString() + "\\", false, ref inspProduct);
                inspProduct.strSource = sProductSetPath + iProductID.ToString() + "\\";

                //当选择处理的是第2,3,4张图片时，自动将配置文件读入
                inspProduct.iNumImagesPerFOV = iCaptureIndex;

                //多张图片读入配置文件情况
                for (int i = 0; i < inspProduct.iNumImagesPerFOV; i++)
                {
                    InspCriteria inspCriteria1 = new Inspection_COT.InspCriteria();
                    InspCriteria.SaveLoadInspCriteria(sProductSetPath + iProductID.ToString() + "\\", false, inspProduct.iListCaptureIndex[i], ref inspCriteria1);
                    //InspCriteria.SaveLoadInspCriteria(hv_casepath, true, inspCriteria.iCaptureIndex, ref inspCriteria);
                    ListInspCriteria.Add(inspCriteria1);

                    InspImage inspImage1 = new Inspection_COT.InspImage();
                    InspImage.SaveLoadInspImage(sProductSetPath + iProductID.ToString() + "\\", false, inspProduct.iListCaptureIndex[i], ref inspImage1);
                    //InspImage.SaveLoadInspImage(hv_casepath, true, inspImage.iCaptureIndex, ref inspImage);
                    ListInspImage.Add(inspImage1);
                }
                //HTuple hv_RowTemp = null,hv_ColTemp = null,hv_PhiTemp = null;
                //HTuple Length1 = null,Length2 = null;
                //HOperatorSet.SmallestRectangle2(inspImage.HoRegionList[0], out hv_RowTemp, out hv_ColTemp, out hv_PhiTemp, out Length1, out Length2);
                //DieWidth = Length1 * 2;
                //DieHeight = Length2 * 2;
                inspImage = ListInspImage[0];
                HTuple hv_RowTemp1 = null,hv_ColTemp1 = null,hv_RowTemp2 = null,hv_ColTemp2 = null;
                HOperatorSet.SmallestRectangle1(inspImage.HoRegionList[0], out hv_RowTemp1, out hv_ColTemp1, out hv_RowTemp2, out hv_ColTemp2);
                DieWidth = (hv_ColTemp2 - hv_ColTemp1);
                DieHeight = (hv_RowTemp2 - hv_RowTemp1);
     
                return true;
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                HTuple hv_ModelID = null;
                HObject ho_ModelContours = null;
                OpenFileDialog ModelFileDialog = new OpenFileDialog();
                //ModelFileDialog.Filter = "模板(*.bmp)|*.bmp";
                ModelFileDialog.Title = "选择要进行匹配测试的模板";

                if (ModelFileDialog.ShowDialog() == DialogResult.OK)
                {
                    HOperatorSet.ReadShapeModel(ModelFileDialog.FileName, out hv_ModelID);
                    HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);


                    HTuple Wind_Row = null, Wind_Col = null, Wind_Width = null, Wind_Height = null;
                    HTuple hv_homMat2D = null;
                    HOperatorSet.GetWindowExtents(hWind.HalconWindow, out Wind_Row, out Wind_Col, out Wind_Width, out Wind_Height);

                    HObject ho_temp = null;
                    //HOperatorSet.SetShapeModelOrigin(hv_ModelID, 200, 0);
                    //HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);
                    HOperatorSet.VectorAngleToRigid(0, 0, 0, Wind_Height / 2, Wind_Width / 2, 0, out hv_homMat2D);
                    //HOperatorSet.GenRegionContourXld(ho_ModelContours, out ho_ModelContours, "margin");
                    //HOperatorSet.AffineTransRegion(ho_ModelContours, out ho_ModelContours, hv_homMat2D, "nearest_neighbor");
                    //HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_temp, hv_homMat2D);
                    HOperatorSet.GenRegionContourXld(ho_ModelContours, out ho_ModelContours, "margin");
                    HOperatorSet.Union1(ho_ModelContours, out ho_ModelContours);
                    //HOperatorSet.Connection(ho_ModelContours, out ho_ModelContours);
                    HTuple width = null, height = null;
                    HOperatorSet.RegionFeatures(ho_ModelContours, "width", out width);
                    HOperatorSet.RegionFeatures(ho_ModelContours, "height", out height);
                    HObject ho_Image = null;
                    HOperatorSet.GenImageConst(out ho_Image, "byte", width, height);
                    HOperatorSet.PaintRegion(ho_ModelContours, ho_Image, out ho_Image, 255, "fill");
                    HOperatorSet.DispObj(ho_Image, hWind.HalconWindow);

                    ho_ModelContours.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_ModelContours);
                }

                return;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("读入模板" + ex.Message);
            }
        }

        private void Test_Resize(object sender, EventArgs e)
        {
            int width = this.Width;

            panel1.Width = width - GroupBox1Width - 10;
            ImageInfo_Panel.Height = ImageInfoPanelHeight;

            groupBox1.Left = panel1.Right + 5;
            if (LocationFlag)
            {
                dev_display_shape_matching_results(inspImage.hv_ModelID, "red", inspResult.RowList, inspResult.ColList, inspResult.AngleList, 1, 1, 0, hWind.HalconWindow);
                dev_display_shape_matching_results(inspImage.hv_MarkModelID, "red", inspResult.ResultMarkInfo.dAlignedMarkRow, inspResult.ResultMarkInfo.dAlignedMarkCol, inspResult.ResultMarkInfo.dAlignedMarkAngle, inspResult.ResultMarkInfo.dAlignedMarkScore, 1, 1, 0, hWind.HalconWindow);
            }
            else
            {
                ShowResult(ref inspResult.ho_AllResult, hWind.HalconWindow);
            }
            
        }


        private void InspImage_Button_Click(object sender, EventArgs e)
        {
            try
            { 
                int iCaptureIndex = 1;
                if (radioButton2.Checked == true)
                {
                    iCaptureIndex = 2;
                }
                else if (radioButton3.Checked == true)
                {
                    iCaptureIndex = 3;
                }
                else if (radioButton4.Checked == true)
                {
                    iCaptureIndex = 4;
                }

                if (!Directory.Exists(Product_TextBox.Text))
                {
                    MessageBox.Show("配置文件路径不存在");
                }

                DirectoryInfo dinfo = new DirectoryInfo(Product_TextBox.Text);
                //获取最后一个文件夹的名称
                string LastFolderName = dinfo.Name;
                sProductSetPath = dinfo.Parent.FullName + "\\";
                //配置文件的最后一层文件夹必须为数字
                //if (!IsInt(LastFolderName))
                //{
                //    MessageBox.Show("确保配置文件路径的正确,配置文件一般为数字结尾的文件夹下");
                //    return;
                //}
                //else
                {
                    iProductID = LastFolderName;
                    if(!File.Exists(Product_TextBox.Text + "\\" + "InspImage" + iCaptureIndex.ToString() + ".xml"))
                    {
                        MessageBox.Show("确保存在对应的inspImage配置文件");
                        return;
                    }
                    DefectInspImage DefectInspImage = new DefectInspImage(sProductSetPath, iProductID, iCaptureIndex);
                    DefectInspImage.ShowDialog();
                }
            }
            catch(SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /// <summary>
        /// 判断字符串是否为数字
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool IsInt(string value)
        {
            return Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        private void Analyse_Button_Click(object sender, EventArgs e)
        {
            try
            {
                int iCaptureIndex = 1;
                if (radioButton2.Checked == true)
                {
                    iCaptureIndex = 2;
                }
                else if (radioButton3.Checked == true)
                {
                    iCaptureIndex = 3;
                }
                else if (radioButton4.Checked == true)
                {
                    iCaptureIndex = 4;
                }

                if (!Directory.Exists(Product_TextBox.Text))
                {
                    MessageBox.Show("配置文件路径不存在");
                }

                DirectoryInfo dinfo = new DirectoryInfo(Product_TextBox.Text);
                //获取最后一个文件夹的名称
                string LastFolderName = dinfo.Name;
                sProductSetPath = dinfo.Parent.FullName + "\\";
                //配置文件的最后一层文件夹必须为数字
                //if (!IsInt(LastFolderName))
                //{
                //    MessageBox.Show("确保配置文件路径的正确,配置文件一般为数字结尾的文件夹下");
                //    return;
                //}
                //else
                {
                    iProductID = LastFolderName;
                    if (!File.Exists(Product_TextBox.Text + "\\" + "InspCriteria" + iCaptureIndex.ToString() + ".xml"))
                    {
                        MessageBox.Show("确保存在对应的inspCriteria配置文件");
                        return;
                    }
                    DefectAnalyse DefectAnalyse = new DefectAnalyse(sProductSetPath, iProductID, iCaptureIndex);
                    DefectAnalyse.ShowDialog();
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Inspection_Button_Click(object sender, EventArgs e)
        {
            try
            {
                LocationFlag = false;
                sProductSetPath = Product_TextBox.Text;
                DirectoryInfo dinfo = new DirectoryInfo(Product_TextBox.Text);
                //获取最后一个文件夹的名称
                string LastFolderName = dinfo.Name;
                sProductSetPath = dinfo.Parent.FullName + "\\";
                //配置文件的最后一层文件夹必须为数字
                //if (!IsInt(LastFolderName))
                //{
                //    MessageBox.Show("确保配置文件路径的正确,配置文件一般为数字结尾的文件夹下");
                //    return;
                //}
                //else
                {
                    iProductID = LastFolderName;
                }

                if (!File.Exists(Product_TextBox.Text + "\\" + "inspProduct" + ".xml"))
                {
                    MessageBox.Show("对应配置文件目录下不存在inspProduct文件");
                    return;
                }
                if (!File.Exists(Product_TextBox.Text + "\\" + "InspImage" + iCaptureIndex.ToString() + ".xml"))
                {
                    MessageBox.Show("对应配置文件目录下不存在inspImage文件");
                    return;
                }
                if (!File.Exists(Product_TextBox.Text + "\\" + "InspCriteria" + iCaptureIndex.ToString() + ".xml"))
                {
                    MessageBox.Show("对应配置文件目录下不存在inspCriteria文件");
                    return;
                }

                if (ho_Image != null)
                {
                    HTuple hv_IsEqual = null;
                    HObject ho_EmptyObj = null;
                    HOperatorSet.GenEmptyObj(out ho_EmptyObj);
                    HOperatorSet.TestEqualObj(ho_Image, ho_EmptyObj, out hv_IsEqual);
                    if(hv_IsEqual != 1)
                    {
                        if (InitInspectPara())
                        {
                            //设置debugmode = 0,不保存任何文件
                            inspProduct.iDebugMode = 0;

                            switch (iCaptureIndex)
                            { 
                                case 1:
                                    inspImage = ListInspImage[0];
                                    inspCriteria = ListInspCriteria[0];
                                    break;
                                case 2:
                                    OpenFileDialog FirstImageDialog = new OpenFileDialog();
                                    FirstImageDialog.Filter = "图像(*.bmp)|*.bmp";
                                    FirstImageDialog.Title = "选择要进行定位的图像";
                                    if (FirstImageDialog.ShowDialog() == DialogResult.OK)
                                    {
                                        inspImage = ListInspImage[0];
                                        inspCriteria = ListInspCriteria[0];

                                        HObject ho_ImageTemp = null;
                                        HOperatorSet.GenEmptyObj(out ho_ImageTemp);
                                        HOperatorSet.ReadImage(out ho_ImageTemp, FirstImageDialog.FileName);

                                        inspResult.ho_AllResult.Dispose();
                                        HOperatorSet.GenEmptyObj(out inspResult.ho_AllResult);
                                        inspResult = new Inspection_COT.InspectionFlow.InspResult();

                                        inspImage.HoImageList.Add(ho_ImageTemp);
                                        inspImage.bAlignOnlyFlag = true;
                                        cotflow.action(inspProduct, inspImage, inspCriteria, inspResult);
                                        inspImage.bAlignOnlyFlag = false;
                                        ho_ImageTemp.Dispose();
                                        inspImage.HoImageList.RemoveAt(0);
                                    }
                                    else
                                    {
                                        return;
                                    }
                                    inspImage = ListInspImage[1];
                                    inspCriteria = ListInspCriteria[1];
                                    break;
                                case 3:
                                    inspImage = ListInspImage[2];
                                    inspCriteria = ListInspCriteria[2];
                                    break;
                                case 4:
                                    inspImage = ListInspImage[3];
                                    inspCriteria = ListInspCriteria[3];
                                    break;
                                default:
                                    break;
                            }

                            inspResult.ho_AllResult.Dispose();
                            HOperatorSet.GenEmptyObj(out inspResult.ho_AllResult);

                            if (iCaptureIndex == 1)
                            {
                                inspResult = new Inspection_COT.InspectionFlow.InspResult();
                            }
                            
                            inspImage.HoImageList.Add(ho_Image);

                            //保存缺陷数据，便于界面显示缺陷图像
                            inspImage.bShowResultFlag = true;
                            inspImage.iGrabRow = 0;
                            inspImage.iGrabCol = 0;

                            inspImage.bJudgeAllConditionFlag = true;

                            this.viewController.repaint();
                            HOperatorSet.CountSeconds(out hv_StartFovTime);
                            cotflow.action(inspProduct, inspImage, inspCriteria, inspResult);
                            HOperatorSet.CountSeconds(out hv_EndFovTime);
                            hv_SecondsFOV = hv_EndFovTime - hv_StartFovTime;
                            Time_Label.Text = "耗时：" + String.Format("{0:F3}", hv_SecondsFOV.D) + "S";
                            ShowResult(ref inspResult.ho_AllResult, hWind.HalconWindow);
                            inspImage.HoImageList.RemoveAt(0);
                            
                            inspImage.bShowResultFlag = false;

                            if (inspResult.ResultDataList.Count > 0)
                            { 
                                //固定一个保存数据文件的地址
                                string LogFilePath = Application.StartupPath + "\\Log\\";
                                if(!Directory.Exists(LogFilePath))
                                {
                                    Directory.CreateDirectory(LogFilePath);
                                }

                                FileInfo fi = new FileInfo(ImageInfo_TextBox.Text);

                                string FileName = fi.Name + '_' + DateTime.Now.ToString("mmssff");
                                //string FileName = DateTime.Now.ToString("mmssff");

                                LogRegister.WriteFileLog(LogFilePath + FileName, "Index,RegionIndex,DefectDarkMaxArea,DefectDarkCount,DefectDarkAreaRation,DefectLightMaxArea,DefectLightCount,DefectLightAreaRation,CrackNum,LocationRow,LocationCol", ReadWriteFileFormat.csv);
                                for (int i = 0; i < inspResult.ResultDataList.Count; i++ )
                                {
                                    for(int RegionIndex = 0; RegionIndex < inspResult.ResultDataList[i].DarkMaxAreaArray.Length; RegionIndex++)
                                    {
                                        LogRegister.WriteFileLog(LogFilePath + FileName, i.ToString() + "," + RegionIndex.ToString() + "," +
                                                                inspResult.ResultDataList[i].DarkMaxAreaArray[RegionIndex].ToString() + "," +
                                                                inspResult.ResultDataList[i].DarkNumArray[RegionIndex].ToString() + "," + 
                                                                inspResult.ResultDataList[i].DarkAreaRationArray[RegionIndex].ToString() + "," +
                                                                inspResult.ResultDataList[i].LightMaxAreaArray[RegionIndex].ToString() + "," +
                                                                inspResult.ResultDataList[i].LightNumArray[RegionIndex].ToString() + "," +
                                                                inspResult.ResultDataList[i].LightAreaRationArray[RegionIndex].ToString() + "," + 
                                                                inspResult.ResultDataList[i].CrackNum[RegionIndex].ToString() + "," +
                                                                inspResult.RowList[i].ToString() + "," + inspResult.ColList[i].ToString() + ","
                                                                , ReadWriteFileFormat.csv);
                                    }
                                    LogRegister.WriteFileLog(LogFilePath + FileName, i.ToString() + "," + "Status:" + inspResult.Status[i].ToString() + "," + "Bin值：" + inspResult.Bin[i].ToString(), ReadWriteFileFormat.csv);
                                }
                                //对所有条件进行判别
                                DataAnalyse DA = new DataAnalyse();
                                DA.JudgeAllRegionData(inspResult.ResultDataList, ref inspImage, ref inspCriteria, ref DA.dieResultInfo);
                                LogRegister.WriteFileLog(LogFilePath + FileName, "Fov_TotalDieNum:" + "," + inspResult.ResultDataList.Count.ToString() + "," + "Fov_OKDieNum:" + "," + DA.dieResultInfo.OK_Num.ToString() + "," + "FovNGDieNum:" + "," + DA.dieResultInfo.NG_Num.ToString(), ReadWriteFileFormat.csv);
                                for(int i = 0; i < DA.dieResultInfo.RegionNG_Num.Length; i++)
                                {
                                    LogRegister.WriteFileLog(LogFilePath + FileName, "Region" + (i + 1).ToString() + "_NG_Num:" + "," + DA.dieResultInfo.RegionNG_Num[i].ToString(), ReadWriteFileFormat.csv);
                                }
                            }
                        }
                    }
                }


            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /// <summary>
        /// 选择要处理的图像
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Image_Button_Click(object sender, EventArgs e)
        {
            try
            { 
                OpenFileDialog ImageFileDialog = new OpenFileDialog();
                ImageFileDialog.Filter = "图像(*.bmp)|*.bmp";
                ImageFileDialog.Title = "选择要进行处理的图像";

                if (ImageFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ImageInfo_TextBox.Text = ImageFileDialog.FileName;
                    HOperatorSet.ReadImage(out ho_Image, ImageFileDialog.FileName);
                    viewController.addIconicVar(ho_Image);
                    viewController.repaint();

                    ResetInspResultData(ref inspResult);
                }
            }
            catch(HalconException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// 切换图像之后，需要将之前和显示相关的数据清除掉，将需要清理的结果数据重置
        /// </summary>
        /// <param name="inspResult"></param>
        private void ResetInspResultData(ref InspectionFlow.InspResult inspResult)
        {
            try
            {
                //inspResult.ho_AllResult.Dispose();
                //HOperatorSet.GenEmptyObj(out inspResult.ho_AllResult);
                //inspResult.RowList.Clear();
                //inspResult.ColList.Clear();
                //inspResult.AngleList.Clear();
                ho_DieRectangle.Dispose();
                HOperatorSet.GenEmptyObj(out ho_DieRectangle);
                inspResult.ho_Result.Dispose();
                inspResult.ho_AllResult.Dispose();
                inspResult = new InspectionFlow.InspResult();
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        /// <summary>
        /// 将图片拖入到控件并显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hWind_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] strs = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (strs.Length > 0)
                    {
                        if (ho_Image != null) ho_Image.Dispose();
                        HOperatorSet.ReadImage(out ho_Image, strs[0]);
                        viewController.addIconicVar(ho_Image);
                        viewController.repaint();
                        ImageInfo_TextBox.Text = strs[0];

                        ResetInspResultData(ref inspResult);
                    }

                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void hWind_DragEnter(object sender, DragEventArgs e)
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

        /// <summary>
        /// 选择配置文件路径
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ProductSelect_Button_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog ProductFileDialog = new FolderBrowserDialog();
            ProductFileDialog.Description = "请选择配置文件文件夹";

            if (ProductFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            { 
                if(!string.IsNullOrEmpty(ProductFileDialog.SelectedPath))
                {
                    sProductSetPath = ProductFileDialog.SelectedPath + "\\";
                    Product_TextBox.Text = sProductSetPath;

                    //XmlDocument xmldoc = new XmlDocument();
                    //xmldoc.Load(ConfigPath);
                    // XmlNodeList nodelist = xmldoc.GetElementsByTagName("AppSet");
                    // XmlNodeList childnodelist = nodelist[0].ChildNodes;

                    // foreach (XmlNode node in childnodelist)
                    // {
                    //     if ("FileFolder" == node.Name)
                    //     {
                    //         node.InnerText = sProductSetPath;
                    //     }

                    // }
                    // xmldoc.Save(ConfigPath);
                }
            }
        }

        private void ShowResult(ref HObject ho_Result,HTuple hv_Wind)
        {
            try
            {
                if (ho_Result != null)
                {
                    HObject ho_EmptyObj = null;
                    HTuple hv_IsEqual = null;
                    HOperatorSet.GenEmptyObj(out ho_EmptyObj);
                    HOperatorSet.TestEqualObj(ho_Result, ho_EmptyObj, out hv_IsEqual);
                    if (hv_IsEqual != 1)
                    {
                        HOperatorSet.SetColor(hv_Wind, "red");
                        HOperatorSet.DispObj(ho_Result, hv_Wind);
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// 显示图像灰度信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hWind_HMouseMove(object sender, HMouseEventArgs e)
        {
            HTuple row = 0;
            HTuple col = 0;
            HTuple grayvalue = 0;
            HTuple button = 0;

            try
            {
                HOperatorSet.GetMposition(this.hWind.HalconWindow, out row, out col, out button);
                if (ho_Image != null)
                {
                    HOperatorSet.GetGrayval(ho_Image, row, col, out grayvalue);
                    ImageInfo_Label.Text = row.ToString() + "," + col.ToString() + "：" + grayvalue.ToString();
                }
                else
                {
                    ImageInfo_Label.Text = row.ToString() + "," + col.ToString();
                }
            }
            catch (System.Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// 显示图像的定位信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Location_Button_Click(object sender, EventArgs e)
        {
            try
            {
                LocationFlag = true;
                sProductSetPath = Product_TextBox.Text;
                DirectoryInfo dinfo = new DirectoryInfo(Product_TextBox.Text);
                //获取最后一个文件夹的名称
                string LastFolderName = dinfo.Name;
                sProductSetPath = dinfo.Parent.FullName + "\\";
                //配置文件的最后一层文件夹必须为数字
                //if (!IsInt(LastFolderName))
                //{
                //    MessageBox.Show("确保配置文件路径的正确,配置文件一般为数字结尾的文件夹下");
                //    return;
                //}
                //else
                {
                    iProductID = LastFolderName;
                }

                if (!File.Exists(Product_TextBox.Text + "\\" + "inspProduct" + ".xml"))
                {
                    MessageBox.Show("对应配置文件目录下不存在inspProduct文件");
                    return;
                }
                if (!File.Exists(Product_TextBox.Text + "\\" + "InspImage" + iCaptureIndex.ToString() + ".xml"))
                {
                    MessageBox.Show("对应配置文件目录下不存在inspImage文件");
                    return;
                }
                if (!File.Exists(Product_TextBox.Text + "\\" + "InspCriteria" + iCaptureIndex.ToString() + ".xml"))
                {
                    MessageBox.Show("对应配置文件目录下不存在inspCriteria文件");
                    return;
                }

                if (ho_Image != null)
                {
                    HTuple hv_IsEqual = null;
                    HObject ho_EmptyObj = null;
                    HOperatorSet.GenEmptyObj(out ho_EmptyObj);
                    HOperatorSet.TestEqualObj(ho_Image, ho_EmptyObj, out hv_IsEqual);
                    if (hv_IsEqual != 1)
                    {
                        if (InitInspectPara())
                        {
                            //设置debugmode = 0
                            inspProduct.iDebugMode = 0;
                            switch (iCaptureIndex)
                            {
                                case 1:
                                    inspImage = ListInspImage[0];
                                    inspCriteria = ListInspCriteria[0];
                                    break;
                                case 2:
                                    inspImage = ListInspImage[1];
                                    inspCriteria = ListInspCriteria[1];
                                    break;
                                case 3:
                                    inspImage = ListInspImage[2];
                                    inspCriteria = ListInspCriteria[2];
                                    break;
                                case 4:
                                    inspImage = ListInspImage[3];
                                    inspCriteria = ListInspCriteria[3];
                                    break;
                                default:
                                    break;
                            }

                            inspResult.ho_AllResult.Dispose();
                            HOperatorSet.GenEmptyObj(out inspResult.ho_AllResult);
                            inspResult = new Inspection_COT.InspectionFlow.InspResult();

                            inspImage.HoImageList.Add(ho_Image);

                            this.viewController.repaint();
                            inspImage.bAlignOnlyFlag = true;
                            HOperatorSet.CountSeconds(out hv_StartFovTime);
                            cotflow.action(inspProduct, inspImage, inspCriteria, inspResult);
                            HOperatorSet.CountSeconds(out hv_EndFovTime);
                            hv_SecondsFOV = hv_EndFovTime - hv_StartFovTime;
                            Time_Label.Text = "耗时：" + String.Format("{0:F3}", hv_SecondsFOV.D) + "S";
                            dev_display_shape_matching_results(inspImage.hv_ModelID, "red", inspResult.RowList, inspResult.ColList, inspResult.AngleList, 1, 1, 0, hWind.HalconWindow);
                            dev_display_shape_matching_results(inspImage.hv_MarkModelID, "red", inspResult.ResultMarkInfo.dAlignedMarkRow, inspResult.ResultMarkInfo.dAlignedMarkCol, inspResult.ResultMarkInfo.dAlignedMarkAngle,inspResult.ResultMarkInfo.dAlignedMarkScore, 1, 1, 0, hWind.HalconWindow);
                            inspImage.bAlignOnlyFlag = false;
                            //ShowResult(ref inspResult.ho_AllResult, hWind.HalconWindow);
                            inspImage.HoImageList.RemoveAt(0);

                            //将定位到的坐标数据进行保存
                            if (inspResult.RowList.Count > 0)
                            {
                                //固定一个保存数据文件的地址
                                string LogFilePath = Application.StartupPath + "\\Log\\";
                                if (!Directory.Exists(LogFilePath))
                                {
                                    Directory.CreateDirectory(LogFilePath);
                                }
                                FileInfo fi = new FileInfo(ImageInfo_TextBox.Text);

                                string FileName = "LocationDataInfo_" + fi.Name + '_' + DateTime.Now.ToString("mmssff");

                                LogRegister.WriteFileLog(LogFilePath + FileName, "Index,AlignRow,AlignCol,AlignAngle", ReadWriteFileFormat.csv);
                                for (int i = 0; i < inspResult.RowList.Count; i++)
                                {
                                    LogRegister.WriteFileLog(LogFilePath + FileName, i.ToString() + "," + inspResult.RowList[i].ToString() + "," + inspResult.ColList[i].ToString() + "," + inspResult.AngleList[i].ToString(), ReadWriteFileFormat.csv);
                                }
                            }

                        }
                    }
                }


            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        /// <summary>
        /// 显示所有的定位结果
        /// </summary>
        /// <param name="hv_ModelID"></param>模板ID
        /// <param name="hv_Color"></param>显示的颜色
        /// <param name="hv_Row"></param>定位到的行数据
        /// <param name="hv_Column"></param>定位到的列数据
        /// <param name="hv_Angle"></param>定位到的角度数据
        /// <param name="hv_ScaleR"></param>1
        /// <param name="hv_ScaleC"></param>1
        /// <param name="hv_Model"></param>0
        /// <param name="windHandle"></param>显示的窗体句柄
        public void dev_display_shape_matching_results(HTuple hv_ModelID, HTuple hv_Color,
                            List<double> hv_Row, List<double> hv_Column, List<double> hv_Angle, HTuple hv_ScaleR, HTuple hv_ScaleC,
                            HTuple hv_Model, HTuple windHandle)
        {

            // Local iconic variables 

            HObject ho_ModelContours = null, ho_ContoursAffinTrans = null;

            // Local control variables 
            HTuple hv_NumMatches = null, hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DScale = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = hv_Model.Clone();
            HTuple hv_ScaleC_COPY_INP_TMP = hv_ScaleC.Clone();
            HTuple hv_ScaleR_COPY_INP_TMP = hv_ScaleR.Clone();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            try
            {
                //This procedure displays the results of Shape-Based Matching.
                //
                if (hv_Row != null && hv_Row.Count > 0)
                {
                    hv_NumMatches = new HTuple(hv_Row.Count());
                }
                else
                {
                    hv_NumMatches = 0;
                }
                if ((int)(new HTuple(hv_NumMatches.TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple((new HTuple(hv_ScaleR_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleR_COPY_INP_TMP, out hv_ScaleR_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_ScaleC_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleC_COPY_INP_TMP, out hv_ScaleC_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(0))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, 0, out hv_Model_COPY_INP_TMP);
                    }
                    else if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_Model_COPY_INP_TMP, out hv_Model_COPY_INP_TMP);
                    }
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_ModelID.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        ho_ModelContours.Dispose();
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID.TupleSelect(hv_Index), 1);

                        HOperatorSet.SetColor(windHandle, hv_Color.TupleSelect(hv_Index % (new HTuple(hv_Color.TupleLength()))));

                        HTuple end_val18 = hv_NumMatches - 1;
                        HTuple step_val18 = 1;
                        for (hv_Match = 0; hv_Match.Continue(end_val18, step_val18); hv_Match = hv_Match.TupleAdd(step_val18))
                        {
                            if ((int)(new HTuple(hv_Index.TupleEqual(hv_Model_COPY_INP_TMP.TupleSelect(hv_Match)))) != 0)
                            {
                                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                                HOperatorSet.HomMat2dScale(hv_HomMat2DIdentity, hv_ScaleR_COPY_INP_TMP.TupleSelect(
                                    hv_Match), hv_ScaleC_COPY_INP_TMP.TupleSelect(hv_Match), 0, 0,
                                    out hv_HomMat2DScale);
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DScale, hv_Angle[hv_Match], 0, 0, out hv_HomMat2DRotate);
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row[hv_Match], hv_Column[hv_Match], out hv_HomMat2DTranslate);
                                ho_ContoursAffinTrans.Dispose();
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans,
                                    hv_HomMat2DTranslate);

                                HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

                            }
                        }
                    }
                }
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                throw HDevExpDefaultException;
            }
        }


        /// <summary>
        /// 显示所有的定位结果
        /// </summary>
        /// <param name="hv_ModelID"></param>模板ID
        /// <param name="hv_Color"></param>显示的颜色
        /// <param name="hv_Row"></param>定位到的行数据
        /// <param name="hv_Column"></param>定位到的列数据
        /// <param name="hv_Angle"></param>定位到的角度数据
        /// <param name="hv_Score"></param>定位到的分数数据
        /// <param name="hv_ScaleR"></param>1
        /// <param name="hv_ScaleC"></param>1
        /// <param name="hv_Model"></param>0
        /// <param name="windHandle"></param>显示的窗体句柄
        public void dev_display_shape_matching_results(HTuple hv_ModelID, HTuple hv_Color,
                            HTuple hv_Row, HTuple hv_Column, HTuple hv_Angle, HTuple hv_Score, HTuple hv_ScaleR, HTuple hv_ScaleC,
                            HTuple hv_Model, HTuple windHandle)
        {

            // Local iconic variables 

            HObject ho_ModelContours = null, ho_ContoursAffinTrans = null;

            // Local control variables 

            HTuple hv_NumMatches = null, hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DScale = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = hv_Model.Clone();
            HTuple hv_ScaleC_COPY_INP_TMP = hv_ScaleC.Clone();
            HTuple hv_ScaleR_COPY_INP_TMP = hv_ScaleR.Clone();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            try
            {
                //This procedure displays the results of Shape-Based Matching.
                //
                if (hv_Row != null && hv_Row.Length > 0 && hv_Score > 0)
                {
                    hv_NumMatches = new HTuple(hv_Row.TupleLength());
                }
                else
                {
                    hv_NumMatches = 0;
                }
                if ((int)(new HTuple(hv_NumMatches.TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple((new HTuple(hv_ScaleR_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleR_COPY_INP_TMP, out hv_ScaleR_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_ScaleC_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleC_COPY_INP_TMP, out hv_ScaleC_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(0))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, 0, out hv_Model_COPY_INP_TMP);
                    }
                    else if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_Model_COPY_INP_TMP, out hv_Model_COPY_INP_TMP);
                    }
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_ModelID.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        ho_ModelContours.Dispose();
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID.TupleSelect(hv_Index), 1);

                        HOperatorSet.SetColor(windHandle, hv_Color.TupleSelect(hv_Index % (new HTuple(hv_Color.TupleLength()))));

                        HTuple end_val18 = hv_NumMatches - 1;
                        HTuple step_val18 = 1;
                        for (hv_Match = 0; hv_Match.Continue(end_val18, step_val18); hv_Match = hv_Match.TupleAdd(step_val18))
                        {
                            if ((int)(new HTuple(hv_Index.TupleEqual(hv_Model_COPY_INP_TMP.TupleSelect(hv_Match)))) != 0)
                            {
                                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                                HOperatorSet.HomMat2dScale(hv_HomMat2DIdentity, hv_ScaleR_COPY_INP_TMP.TupleSelect(
                                    hv_Match), hv_ScaleC_COPY_INP_TMP.TupleSelect(hv_Match), 0, 0,
                                    out hv_HomMat2DScale);
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DScale, hv_Angle.TupleSelect(
                                    hv_Match), 0, 0, out hv_HomMat2DRotate);
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row.TupleSelect(
                                    hv_Match), hv_Column.TupleSelect(hv_Match), out hv_HomMat2DTranslate);
                                ho_ContoursAffinTrans.Dispose();
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans,
                                    hv_HomMat2DTranslate);

                                HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

                                //disp_message(windHandle, "Score = " + hv_Score.TupleSelect(hv_Match), "image", hv_Row.TupleSelect(hv_Match), hv_Column.TupleSelect(hv_Match), "red", "true");
                            }
                        }
                    }
                }
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                throw HDevExpDefaultException;
            }
        }


        private void ResetImage_CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (ResetImage_CheckBox.Checked == true)
            {
                viewController.resetAll();
                viewController.repaint();
                //ResetImage_CheckBox.Checked = false;
                //if (inspImage.hv_ModelID != null)
                //{
                //    dev_display_shape_matching_results(inspImage.hv_ModelID, "red", inspResult.RowList, inspResult.ColList, inspResult.AngleList, 1, 1, 0, hWind.HalconWindow);
                //}
                ////inspImage.bAlignOnlyFlag = false;
                //ShowResult(ref inspResult.ho_AllResult, hWind.HalconWindow);

                //MoveFlag = false;
                //viewController.DisableMouseWheel();
            }
            else
            {
                //MoveFlag = true;
                //viewController.EnableMouseWheel();
            }

        }

        private void hWind_HMouseDown(object sender, HMouseEventArgs e)
        {
            if (System.Windows.Forms.MouseButtons.Left == e.Button && MoveFlag)
            {
                //viewController.setViewState(HWndCtrl.MODE_VIEW_NONE);
                viewController.setViewState(HWndCtrl.MODE_VIEW_MOVE);

                clickPos.X = (int)e.Y;
                clickPos.Y = (int)e.X;

                int RegionIndex = 0;
                GenRegionAndTestPoint(clickPos.X, clickPos.Y, inspResult.RowList, inspResult.ColList, inspResult.AngleList, out RegionIndex);

                if (RegionIndex != -1 && inspResult.ResultDataList.Count > 0)
                {
                    //foreach (Control mycontrol in DieInfo_Panel.Controls)
                    //{
                    //    if (mycontrol is System.Windows.Forms.Label)
                    //    {
                    //        int controlIndex = DieInfo_Panel.Controls.IndexOf(mycontrol);

                    //    }
                    //}
                    viewController.repaint();
                    ho_DieRectangle.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_DieRectangle);
                    //这里显示将和模板定位到的中心点有关，一旦选择的模板轮廓，定位是在物料的边缘，不靠近中心，则显示的矩形框也将偏移，所以要更改为下面的做法
                    //HOperatorSet.GenRectangle2(out ho_DieRectangle, inspResult.RowList[RegionIndex], inspResult.ColList[RegionIndex], inspResult.AngleList[RegionIndex], DieWidth / 2 + 10, DieHeight / 2 + 10);
                    //HOperatorSet.DispObj(ho_DieRectangle, hWind.HalconWindow);

                    //得到一个Die的外矩形框的中心的坐标，以此坐标去绘制矩形，排除模板轮廓的中心的影响
                    HTuple hv_DieRectHomMat2D = null;
                    HTuple hv_DieCenterX = null, hv_DieCenterY = null;

                    HOperatorSet.VectorAngleToRigid(inspImage.AlignObjPara.RowLrn, inspImage.AlignObjPara.ColLrn, inspImage.AlignObjPara.AngLrnRad, inspResult.RowList[RegionIndex], inspResult.ColList[RegionIndex], inspResult.AngleList[RegionIndex], out hv_DieRectHomMat2D);
                    HOperatorSet.AffineTransPoint2d(hv_DieRectHomMat2D, DieHeight / 2, DieWidth / 2, out hv_DieCenterX, out hv_DieCenterY);
                    HOperatorSet.GenRectangle2(out ho_DieRectangle, hv_DieCenterX, hv_DieCenterY, inspResult.AngleList[RegionIndex], DieWidth / 2 + 10, DieHeight / 2 + 10);


                    HOperatorSet.DispObj(ho_DieRectangle, hWind.HalconWindow);

                    //更新status状态信息显示标签
                    GetStatusInfo(inspResult.Bin[RegionIndex],inspResult.Status[RegionIndex]);

                    //更新对应区域的数据
                    for (int i = 0; i < inspResult.ResultDataList[RegionIndex].DarkAreaRationArray.Length; i++)
                    {
                        DieInfo_Panel.Controls[1 + 8 * i].Text = inspResult.ResultDataList[RegionIndex].DarkMaxAreaArray[i].ToString();
                        DieInfo_Panel.Controls[2 + 8 * i].Text = inspResult.ResultDataList[RegionIndex].DarkNumArray[i].ToString();
                        double sR = inspResult.ResultDataList[RegionIndex].DarkAreaRationArray[i];
                        DieInfo_Panel.Controls[3 + 8 * i].Text = string.Format("{0:P1}", sR);
                        DieInfo_Panel.Controls[4 + 8 * i].Text = inspResult.ResultDataList[RegionIndex].CrackNum[i].ToString();
                        DieInfo_Panel.Controls[5 + 8 * i].Text = inspResult.ResultDataList[RegionIndex].LightMaxAreaArray[i].ToString();
                        DieInfo_Panel.Controls[6 + 8 * i].Text = inspResult.ResultDataList[RegionIndex].LightNumArray[i].ToString();
                        sR = inspResult.ResultDataList[RegionIndex].LightAreaRationArray[i];
                        DieInfo_Panel.Controls[7 + 8 * i].Text = string.Format("{0:P1}", sR);
                    }
                    //更新单颗Die的Bin值并做相应标记
                    DieInfo_Panel.Controls["BinNumberLabel"].Text = inspResult.Bin[RegionIndex].ToString();

                    int Region_Label_X = 0;
                    int Region_Label_Y = 0;
                    int Region_Label_Width = 0;
                    int Region_Label_Height = 0;
                    Graphics g = DieInfo_Panel.CreateGraphics();
                    SolidBrush myBrush = new SolidBrush(Color.DarkRed);
                    Point Label_Point = LocationClient(DieInfo_Panel.Controls[0]);


                    //g.DrawRectangle(Pens.Red, 10, 10, 30, 30);
                    //g.FillRectangle(new SolidBrush(Color.Red), Region_Label_X - 4, Region_Label_Y - 4, Region_Label_Width + 8, Region_Label_Height + 8);
                    //this.Invalidate();

                    //清除之前的判别信息
                    SolidBrush myBrush_Temp = new SolidBrush(Color.White);
                    for (int i = 1; i <= inspResult.ResultDataList[RegionIndex].DarkAreaRationArray.Length; i++)
                    {
                        Region_Label_X = DieInfo_Panel.Controls["Region" + i.ToString() + "_Label"].Location.X;
                        Region_Label_Y = DieInfo_Panel.Controls["Region" + i.ToString() + "_Label"].Location.Y;
                        Region_Label_Width = DieInfo_Panel.Controls["Region" + i.ToString() + "_Label"].Width;
                        Region_Label_Height = DieInfo_Panel.Controls["Region" + i.ToString() + "_Label"].Height;
                        g.FillRectangle(myBrush_Temp, Region_Label_X - 4, Region_Label_Y - 4, Region_Label_Width + 8, Region_Label_Height + 8);
                    }
                    myBrush_Temp.Dispose();

                    Region_Label_X = 0;
                    Region_Label_Y = 0;
                    Region_Label_Width = 0;
                    Region_Label_Height = 0;

                    switch (inspResult.Bin[RegionIndex] % 100)
                    { 
                        case 1:
                        case 11:
                        case 21:
                        case 31:
                            Region_Label_X = DieInfo_Panel.Controls["Region1_Label"].Location.X;
                            Region_Label_Y = DieInfo_Panel.Controls["Region1_Label"].Location.Y;
                            Region_Label_Width = DieInfo_Panel.Controls["Region1_Label"].Width;
                            Region_Label_Height = DieInfo_Panel.Controls["Region1_Label"].Height;
                            break;
                        case 2:
                        case 12:
                        case 22:
                        case 32:
                            Region_Label_X = DieInfo_Panel.Controls["Region2_Label"].Location.X;
                            Region_Label_Y = DieInfo_Panel.Controls["Region2_Label"].Location.Y;
                            Region_Label_Width = DieInfo_Panel.Controls["Region2_Label"].Width;
                            Region_Label_Height = DieInfo_Panel.Controls["Region2_Label"].Height;
                            break;
                        case 3:
                        case 13:
                        case 23:
                        case 33:
                            Region_Label_X = DieInfo_Panel.Controls["Region3_Label"].Location.X;
                            Region_Label_Y = DieInfo_Panel.Controls["Region3_Label"].Location.Y;
                            Region_Label_Width = DieInfo_Panel.Controls["Region3_Label"].Width;
                            Region_Label_Height = DieInfo_Panel.Controls["Region3_Label"].Height;
                            break;
                        case 4:
                        case 14:
                        case 24:
                        case 34:
                            Region_Label_X = DieInfo_Panel.Controls["Region4_Label"].Location.X;
                            Region_Label_Y = DieInfo_Panel.Controls["Region4_Label"].Location.Y;
                            Region_Label_Width = DieInfo_Panel.Controls["Region4_Label"].Width;
                            Region_Label_Height = DieInfo_Panel.Controls["Region4_Label"].Height;
                            break;
                        case 5:
                        case 15:
                        case 25:
                        case 35:
                            Region_Label_X = DieInfo_Panel.Controls["Region5_Label"].Location.X;
                            Region_Label_Y = DieInfo_Panel.Controls["Region5_Label"].Location.Y;
                            Region_Label_Width = DieInfo_Panel.Controls["Region5_Label"].Width;
                            Region_Label_Height = DieInfo_Panel.Controls["Region5_Label"].Height;
                            break;
                        case 6:
                        case 16:
                        case 26:
                        case 36:
                            Region_Label_X = DieInfo_Panel.Controls["Region6_Label"].Location.X;
                            Region_Label_Y = DieInfo_Panel.Controls["Region6_Label"].Location.Y;
                            Region_Label_Width = DieInfo_Panel.Controls["Region6_Label"].Width;
                            Region_Label_Height = DieInfo_Panel.Controls["Region6_Label"].Height;
                            break;
                        case 7:
                        case 17:
                        case 27:
                        case 37:
                            Region_Label_X = DieInfo_Panel.Controls["Region7_Label"].Location.X;
                            Region_Label_Y = DieInfo_Panel.Controls["Region7_Label"].Location.Y;
                            Region_Label_Width = DieInfo_Panel.Controls["Region7_Label"].Width;
                            Region_Label_Height = DieInfo_Panel.Controls["Region7_Label"].Height;
                            break;
                        default:
                            break;
                    }
                    if (Region_Label_Width != 0)
                    {
                        g.FillRectangle(myBrush, Region_Label_X - 4, Region_Label_Y - 4, Region_Label_Width + 8, Region_Label_Height + 8);
                    }
                    myBrush.Dispose();
                    g.Dispose();
                }
            }
        }

        /// <summary>
        /// 获取控件在客户区的坐标，相对于顶级父容器的坐标
        /// </summary>
        /// <param name="c">控件</param>
        /// <returns>坐标点</returns>
        private static Point LocationClient(Control c)
        {
            var retval = new Point(0, 0);
            for(;c.Parent != null;c = c.Parent)
            {
                retval.Offset(c.Location);
            }
            return retval;
        }

        private void GenRegionAndTestPoint(HTuple hv_Row, HTuple hv_Col, List<double> RowList, List<double> ColList, List<double> AngleList, out int RegionIndex)
        {
            try
            {
                if (RowList != null && RowList.Count > 0 && DieWidth > 20)
                {

                    //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                    HOperatorSet.SetSystem("clip_region", "false");
                    HObject ho_Region = null;
                    HOperatorSet.GenEmptyRegion(out ho_Region);
                    HTuple hv_IsInside = null;
                    bool PointInRegionFlag = false;
                    int i = 0;
                    for (i = 0; i < RowList.Count; i++)
                    {
                        HOperatorSet.GenRectangle2(out ho_Region, RowList[i], ColList[i], AngleList[i], DieWidth / 2, DieHeight / 2);
                        HOperatorSet.TestRegionPoint(ho_Region, hv_Row, hv_Col, out hv_IsInside);
                        if (hv_IsInside == 1)
                        {
                            PointInRegionFlag = true;
                            goto CurrentPoint;
                        }
                    }
                    i = -1;
                CurrentPoint:
                    if (PointInRegionFlag)
                    {
                        RegionIndex = i;
                    }
                    else
                    {
                        RegionIndex = i;
                    }
                ho_Region.Dispose();
                }
                else
                {
                    RegionIndex = -1;
                }
               
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
                RegionIndex = -1;
            }
        }

        private void DieInfo_Panel_Paint(object sender, PaintEventArgs e)
        {
            //this.CreateGraphics().DrawRectangle(Pens.Red, 10, 10, 30, 30);
        }

        //选择第几张图片做处理
        private void iCaptureRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                iCaptureIndex = 1;
                Location_Button.Enabled = true;
            }
            else if (radioButton2.Checked == true)
            {
                iCaptureIndex = 2;
                Location_Button.Enabled = false;
            }
            else if (radioButton3.Checked == true)
            {
                iCaptureIndex = 3;
                Location_Button.Enabled = false;
            }
            else if (radioButton4.Checked == true)
            {
                iCaptureIndex = 4;
                Location_Button.Enabled = false;
            }
        }

        private void GetStatusInfo(int iBin,int iStatus)
        {
            if (iBin != 0)
            {
                StatusInfo_TextBox.Clear();
                //StatusInfo_TextBox.AppendText("Bin值：" + iBin.ToString() + ",");
                StatusInfo_TextBox.ForeColor = Color.Red;

                switch (iBin % 100)
                {
                    case 1:case 11:case 21:case 31:
                        StatusInfo_TextBox.AppendText("第一区NG:");
                        break;
                    case 2:case 12:case 22:case 32:
                        StatusInfo_TextBox.AppendText("第二区NG:");
                        break;
                    case 3:case 13:case 23:case 33:
                        StatusInfo_TextBox.AppendText("第三区NG:");
                        break;
                    case 4:case 14:case 24:case 34:
                        StatusInfo_TextBox.AppendText("第四区NG:");
                        break;
                    case 5:case 15:case 25:case 35:
                        StatusInfo_TextBox.AppendText("第五区NG:");
                        break;
                    case 6:case 16:case 26:case 36:
                        StatusInfo_TextBox.AppendText("第六区NG:");
                        break;
                    case 7:case 17:case 27:case 37:
                        StatusInfo_TextBox.AppendText("第七区NG:");
                        break;
                    case 8:case 18:case 28:case 38:
                        StatusInfo_TextBox.AppendText("第八区NG:");
                        break;
                    case 9:case 19:case 29:case 39:
                        StatusInfo_TextBox.AppendText("第九区NG:");
                        break;
                    case 10:case 20:case 30:case 40:
                        StatusInfo_TextBox.AppendText("第十区NG:");
                        break;
                }
                int iDarkAreaLarge = iStatus & 0x01;
                int iLightArea_Large = iStatus & 0x02;
                int iDarkAreaRationLarge = iStatus & 0x04;
                int iLightAreaRationLarge = iStatus & 0x08;
                int iDarkMinCount_Less = iStatus & 0x10;
                int iDarkMaxCount_Beyond = iStatus & 0x20;
                int iLightMinCount_Less = iStatus & 0x40;
                int iLightMaxCount_Beyond = iStatus & 0x80;
                int iBreakNum_Byond = iStatus & 0x100;
                int iCrackLength_Beyond = iStatus & 0x200;
                int iIncisionLength_Beyond = iStatus & 0x400;

                if (0x01 == iDarkAreaLarge)
                {
                    StatusInfo_TextBox.AppendText("暗缺陷面积过大,");
                }
                if (0x02 == iLightArea_Large)
                {
                    StatusInfo_TextBox.AppendText("亮缺陷面积过大,");
                }
                if (0x04 == iDarkAreaRationLarge)
                {
                    StatusInfo_TextBox.AppendText("暗缺陷面积比例过大,");
                }
                if (0x08 == iLightAreaRationLarge)
                {
                    StatusInfo_TextBox.AppendText("亮缺陷面积比例过大,");
                }
                if (0x10 == iDarkMinCount_Less)
                {
                    StatusInfo_TextBox.AppendText("暗缺陷数量小于最小数量设定值,");
                }
                if (0x20 == iDarkMaxCount_Beyond)
                {
                    StatusInfo_TextBox.AppendText("暗缺陷数量大于最大数量设定值,");
                }
                if (0x40 == iLightMinCount_Less)
                {
                    StatusInfo_TextBox.AppendText("亮缺陷数量小于最小数量设定值,");
                }
                if (0x80 == iLightMaxCount_Beyond)
                {
                    StatusInfo_TextBox.AppendText("亮缺陷数量大于最大数量设定值,");
                }
                if (0x100 == iBreakNum_Byond)
                {
                    StatusInfo_TextBox.AppendText("断开数量超过设定值,");
                }
                if (0x200 == iCrackLength_Beyond)
                {
                    StatusInfo_TextBox.AppendText("崩裂长度超过设定值,");
                }
                if (0x400 == iIncisionLength_Beyond)
                {
                    StatusInfo_TextBox.AppendText("多晶长度超过设定值,");
                }
            }
            else
            {
                StatusInfo_TextBox.Clear();
            }
        }

        private void Test_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (LocationFlag == true)
                {
                    LocationFlag = false;
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
