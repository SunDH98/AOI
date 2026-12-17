using DataStructure;
using DataStructureBase;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace D_AOISystem
{

    //量测管理
    [Serializable]
    public class MeasureParamManage
    {
        public MeasureParamManage()
        {
            //Init ();
        }
        public MeasureParamManage(string PlatPath, string PlatName, Measurement.InspectPlatType PlatType)
        {
            MeasurePlatPath = PlatPath;
            MeasurePlatName = PlatName;
            MeasurePlatType = PlatType;
            Init();
        }
        #region 用户数据

        //输出编辑晶粒信息,即移动点位信息，以及量测对象信息（分组,每组存在N个点，每个点的对焦参数和量测内容应该一致）
        //private List<List<CMeasureParam>> m_list_MeasureParam = new List<List<CMeasureParam>> ();
        //编辑晶粒信息-每组量测项参数
        //private List<CMeasureParam> list_MeasureParam = new List<CMeasureParam>();      
        ////量测相机参数配置
        //private MeasureParamSet m_MeasureCameraParamSet = new MeasureParamSet ();
        public Function.Measure.CMeasureManageParam m_measureManageParam = new Function.Measure.CMeasureManageParam();
        //public List<Function.Measure.CMeasureParam> list_MeasureParam = new List<Function.Measure.CMeasureParam> ();
        //结果不需要保存
        [XmlIgnore]
        public List<CMeasureResult> m_MeasureResult = new List<CMeasureResult>();
        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string MeasurePlatPath = "C:\\Products";

        /// <summary>
        /// 检测台名称,对应产品档,配方名
        /// </summary>
        public string MeasurePlatName = "1031X";

        /// <summary>
        /// 检测台参数文件名称
        /// </summary>
        public string MeasurePlatParamFileName = "MeasureManage.xml";

        public Measurement.InspectPlatType MeasurePlatType = Measurement.InspectPlatType.量测;

        //配方放在外面传入，暂时先使用
        RecipeLibrary.RecipeData recipedatas = null;

        //计时秒表
        Stopwatch measureStopWatch = new Stopwatch();
        /// <summary>
        /// 用于抽检的检测算法，
        /// </summary>
        InspectionSystem.VisionInspectPlat m_inspectPlat;
        #endregion
        bool Init(string strFileRootPath = null)
        {
            try
            {
                bool isRet = this.Load();

                if (m_inspectPlat == null)
                {
                    m_inspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, MeasurePlatName, InspectionSystem.InspectPlatType.正检);
                }
                else
                {
                    if (m_inspectPlat.InspectPlatName != MeasurePlatName)
                    {
                        m_inspectPlat.DisposeData();
                        m_inspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, MeasurePlatName, InspectionSystem.InspectPlatType.正检);
                    }
                }
                recipedatas = RecipeLibrary.RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath, MeasurePlatName);
                //HW.LogNet.WriteInfo ("量测加载配方参数" + MeasurePlatName);
                return isRet;
            }
            catch (Exception e)
            {
                return false;
                //加载异常
            }
            return true;
        }
        public bool SetSysParam(double cameraRate, double CameraDistX, double CameraDistY)
        {
            try
            {
                m_measureManageParam.pMeasureSysParam.pMeasurePixelRate = cameraRate;
                m_measureManageParam.pMeasureSysParam.pRowOffset = CameraDistX;
                m_measureManageParam.pMeasureSysParam.pColOffset = CameraDistY;
            }
            catch (Exception ex)
            {

            }
            return true;
        }
        public bool GetSysParam(ref double cameraRate, ref double CameraDistX, ref double CameraDistY)
        {
            try
            {
                cameraRate = m_measureManageParam.pMeasureSysParam.pMeasurePixelRate;
                CameraDistX = m_measureManageParam.pMeasureSysParam.pRowOffset;
                CameraDistY = m_measureManageParam.pMeasureSysParam.pColOffset;
            }
            catch (Exception ex)
            {

            }
            return true;
        }
        public bool RecipeChage(string platPath, string recipeName)
        {
            try
            {
                MeasurePlatPath = platPath;
                MeasurePlatName = recipeName;
                bool ret = Init();
                if (ret != true)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }


        //量测运动逻辑
        public int measureMotion(InspectDataSummary.WaferStatue curWafer = null, int cameraIndex = 1, double Xvel = 50, double Yvel = 50, double Zvel = 10, double Rvel = 5, bool isOK = false)
        {
            if (null == m_measureManageParam.pListMeasureParam)
            {
                //无设置的点位信息
                return -1;
            }
            if (0 == m_measureManageParam.pListMeasureParam.Count)
            {
                //无设置的点位信息
                return -1;
            }
            if (null == recipedatas)
            {
                //配方为NULL
                return -1;
            }
            if (curWafer == null)
                return -3;
            //加载配方,获取当前运行的配方参数          
            string curRecipeName = curWafer.RecipeName;
            //bool isNewCombineType = m_measureManageParam.pMeasureSysParam.pIsNewCombineType;
            int NewCombineTyep = m_measureManageParam.pMeasureSysParam.pNewCombineType;
            uint CombineTimeOut = m_measureManageParam.pMeasureSysParam.pCombineTimeOut;
            bool isSample = m_measureManageParam.IsSample;
            if (recipedatas.RecipeName != curWafer.RecipeName)
            {
                //recipedatas = XMLSerializer<RecipeData>.Load (HW.Instance.RecipeParam.SolutionBasePath + "\\" + curWafer.RecipeName + "\\config.xml");
                recipedatas = RecipeLibrary.RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath, curWafer.RecipeName);
                Log.Info("量测方案不同,进行切换:" + curWafer.RecipeName);
            }

            int lightTimes = recipedatas.lightConfig.GetLightCount(OPTC.LightGroupType.量测);//量测有多少道光

            //设置成长亮模式
            HW.Instance.lightConfig.SetWorkMode(1);
            HW.Instance.lightConfig.TurnOffAll();

            InspectDataSummary.WaferStatue wafer = curWafer;
            string waferID = wafer.WaferID;
            //直接使用正检的数据和原始档案的数据，计算正面数据与原始档案的偏差,使用矫正偏差后的队列来进行操作
            List<ChipInfo> list_FinishChip = new List<ChipInfo>();
            List<ChipInfo> list_OriChip = new List<ChipInfo>();
            if (isSample != true)
            {

                MapFileOperator.ReadMeasureChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, curRecipeName, out list_OriChip);//加载量测原始档
                if (wafer.m_stfinshChipInfo == null || wafer.m_stfinshChipInfo.arry_FontChipInfo.Length <= 0)
                {
                    Log.Error("未获取到检测的MAP数据,排查主检是否输出结果");  //没有检测后的合档Map点数据
                    return -2;
                }
                TwoDIndex TwoIndex = new TwoDIndex(0, 0);
                ChipInfo[,] array_Ori = ListConvertChipInfoArray(list_OriChip, ref TwoIndex);
                bool isCombineOk = PointCommon(array_Ori, wafer.m_stfinshChipInfo.arry_FontChipInfo, isSample, (int)CombineTimeOut, NewCombineTyep, out list_FinishChip);//和原始档合档后
                if (!isCombineOk)
                {
                    Log.Error("量测合档失败");
                }
                if (list_FinishChip.Count <= 0)
                {
                    //没有检测后可用的合档Map点数据
                    return -2;
                }

            }
            //使用合档后的Map坐标进行点位运算，按组
            DataStructure.CMeasureResult resultdata = new DataStructure.CMeasureResult();//记录所有晶粒结果

            DateTime startTime = DateTime.Now;//开始检测起始时间
            double fVel = Zvel;

            if (!isSample)
            {
                HW.Instance.mCard._Card.MoveAxisToAbsolute(2, recipedatas.recipeBasic.MeasureFocusPos, fVel);//提前移动到聚焦点位
            }

            bool isFirstCyc = true;
            List<List<ChipInfo>> list_FinalChip = new List<List<ChipInfo>>();
            for (int i = 0; i < m_measureManageParam.pListMeasureParam.Count; i++)//存在N组量测
            {
                List<ChipInfo> list_Chip = m_measureManageParam.pListMeasureParam[i].m_listChip;//当前组内的晶粒数量，
                bool isFirstGroupFocus = true;
                if (!isSample)//是否抽检
                {
                    #region
                    for (int j = 0; j < list_Chip.Count; j++)
                    {
                        //还需要对齐原点,或者直接获取合档后对应的行列坐标(使用合档后的数据信息，如果没有合档，则使用正检的信息)
                        ChipInfo SelectChip = list_FinishChip.Find(s => (s.m_waferrow == list_Chip[j].m_waferrow
                                           && s.m_wafercol == list_Chip[j].m_wafercol));
                        if (null == SelectChip)
                        {
                            Log.Debug("目标晶粒:R_" + list_Chip[j].m_waferrow + "||C_" + list_Chip[j].m_wafercol + "为空,替换附近晶粒");
                            //如果找不到则使用距离该点最近的一个点
                            bool ret = GetChipInfoNeighbor(list_FinishChip, list_Chip[j].m_waferrow, list_Chip[j].m_wafercol, 24, out SelectChip);//在附近的行列中找一颗晶粒
                            if (ret == false || SelectChip == null)
                            {
                                //附近不存在点信息
                                Log.Error("Error::该点晶粒不存在" + waferID);
                                continue;
                            }
                        }
                        //计算量测实际移动点位

                        double dAxisRow = SelectChip.m_AxisRowlocal;//当前晶粒的轴坐标                   
                        double dAxisCol = SelectChip.m_AxisCollocal;

                        int nretAxisPos = CalMapAxisPos(SelectChip, recipedatas, ref dAxisRow, ref dAxisCol, curWafer);//计算出


                        double dRow = (double)dAxisRow + m_measureManageParam.pMeasureSysParam.pRowOffset + m_measureManageParam.pMeasureSysParam.pRowCorrection + m_measureManageParam.pListMeasureParam[i].m_OffsetX;//移动距离
                        double dCol = (double)dAxisCol + m_measureManageParam.pMeasureSysParam.pColOffset + m_measureManageParam.pMeasureSysParam.pColCorrection + m_measureManageParam.pListMeasureParam[i].m_OffsetY;//移动距离
                        double dA = m_measureManageParam.pListMeasureParam[i].m_OffsetA;//角度偏移值

                        ChipInfo chip = SelectChip;
                        //移动到对应的拍照位
                        int moveXYVel = (int)Xvel;
                        int moveZVel = (int)Zvel;
                        int moveAVel = (int)Rvel;
                        HW.Instance.mCard._Card.MoveAxisToAbsolute(HW.Instance.mCard.ImageRowAxis, dRow, moveXYVel);
                        HW.Instance.mCard._Card.MoveAxisToAbsolute(HW.Instance.mCard.ImageColumnAxis, dCol, moveXYVel);
                        HW.Instance.mCard._Card.MoveAxisToReletive(3, dA, moveAVel);//轴已经转正，移动相对位置

                        bool isStop = HW.Instance.mCard._Card.WaitAllAxisStop(60000);
                        Thread.Sleep(100);//等待100ms等轴停稳定，这里不可能没停稳定

                        double curX = 0, curY = 0, curZ = 0, curA = 0;
                        HW.Instance.mCard._Card.GetAxisPosition(HW.Instance.mCard.ImageRowAxis, ref curX);
                        HW.Instance.mCard._Card.GetAxisPosition(HW.Instance.mCard.ImageColumnAxis, ref curY);
                        HW.Instance.mCard._Card.GetAxisPosition(2, ref curZ);
                        HW.Instance.mCard._Card.GetAxisPosition(3, ref curA);
                        Log.Info(waferID + "||目标晶粒：R_" + SelectChip.m_waferrow + "||C_" + SelectChip.m_wafercol + "\r\n" +
                           "系统偏移X::" + m_measureManageParam.pMeasureSysParam.pRowOffset.ToString() + "\r\n" +
                           "系统偏移Y::" + m_measureManageParam.pMeasureSysParam.pColOffset.ToString() + "\r\n" +
                           "修正值X::" + m_measureManageParam.pMeasureSysParam.pRowCorrection.ToString() + "\r\n" +
                           "修正值Y::" + m_measureManageParam.pMeasureSysParam.pColCorrection + "\r\n" +
                           "组偏移X::" + m_measureManageParam.pListMeasureParam[i].m_OffsetX + "\r\n" +
                           "组偏移Y::" + m_measureManageParam.pListMeasureParam[i].m_OffsetY + "\r\n" +
                           "移动坐标X::" + dRow + "_" + "移动坐标Y::" + dCol + "移动坐标A::" + dA +
                           "当前坐标X::" + curX + "_" + "当前坐标Y::" + curY + "当前坐标Z::" + curZ + "当前坐标A:" + curA);

                        //判断轴是否走到位
                        string mes = "";
                        if (!HW.Instance.mCard.CheckPosition(new int[] { HW.Instance.mCard.ImageRowAxis, HW.Instance.mCard.ImageColumnAxis }, new double[] { dRow, dCol }, ref mes))
                        {
                            //轴没走到位
                            //异常不再进行下步动作
                            Log.Error("量测ERROR::未移动到指定位置请检查驱动器是否报警_" + mes);
                            continue;
                        }
                        #region 对焦
                        //开始自动对焦
                        MeasureAutoFocusManage autoFocus = m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor;
                        if (autoFocus != null)
                        {
                            double focesStartPos = autoFocus.FocusParam.StartPointPosition;
                            if (autoFocus.FocusParam.IsUseLastStartPoint)
                            {
                                if (isFirstGroupFocus)
                                {
                                    if (autoFocus.FocusParam.StartPointPosition == 0)
                                    {
                                        focesStartPos = recipedatas.recipeBasic.MeasureFocusPos;
                                    }
                                    else
                                    {
                                        focesStartPos = autoFocus.FocusParam.StartPointPosition;
                                    }
                                    isFirstGroupFocus = false;
                                    Log.Info(waferID + "使用设置对焦起始点位开始对焦:" + focesStartPos);
                                }
                                else
                                {
                                    if (MeasureAutoFocusManage.FocusPosition == 0)
                                        focesStartPos = recipedatas.recipeBasic.MeasureFocusPos;
                                    else
                                        focesStartPos = MeasureAutoFocusManage.FocusPosition;
                                    Log.Info("使用上次对焦点位开始对焦:" + focesStartPos);
                                }
                            }
                            else
                            {
                                if (autoFocus.FocusParam.StartPointPosition == 0)
                                {
                                    focesStartPos = recipedatas.recipeBasic.MeasureFocusPos;
                                }
                                else
                                {
                                    focesStartPos = autoFocus.FocusParam.StartPointPosition;
                                }
                            }
                            autoFocus.AutoFocus(focesStartPos, recipedatas);//自动对焦
                                                                            //对焦完毕
                        }
                        #endregion

                        //设置的行和列,和当前走的行和列
                        int indexRset = list_Chip[j].m_waferrow;
                        int indexCset = list_Chip[j].m_wafercol;
                        int indexRMove = SelectChip.m_waferrow;
                        int indexCMove = SelectChip.m_wafercol;

                        bool isOffLine = false;
                        string imgfile = "";
                        HObject Image = null;
                        List<HObject> list_Image = new List<HObject>();
                        if (m_measureManageParam.pListMeasureParam[i].m_nEnableFunction == Function.Measure.CMeasureParam.MeasureFunctionModel.Measure)
                        {
                            Measurement.VisionInspectPlat Platobj = (Measurement.VisionInspectPlat)m_measureManageParam.pListMeasureParam[i].m_MeasureMethor;
                            for (int n = 0; n < Platobj.GetInspectLightTimeList().Count; n++)
                            {
                                List<int> lightTime = Platobj.GetInspectLightTimeList();

                                Image = GetImage(isOffLine, imgfile, lightTime[n]);
                                if (Image != null)
                                {
                                    list_Image.Add(Image);
                                }
                            }
                        }
                        else
                        {
                            for (int n = 0; n < recipedatas.lightConfig.GetLightCount(OPTC.LightGroupType.量测); n++)
                            {
                                Image = GetImage(isOffLine, imgfile, n + 1);
                                if (Image != null)
                                {
                                    list_Image.Add(Image);
                                }
                            }
                        }

                        //保存原图
                        #region 保存原图
                        bool isSaveImg = true;
                        int imgIndex = 0;
                        string strFilePath /*= HW.Instance.TcpServer.itcpServer.ImageSavePath + "\\" + waferID + "\\Measure\\"*/;
                        strFilePath = HW.Instance.systemParam.MeasureImgSavePath + "\\" + waferID + "\\Measure\\";
                        DateTime dateTime = DateTime.Now;

                        foreach (var item in list_Image)
                        {
                            imgIndex++;
                            string strFileFullPath = strFilePath + "MeasurePos_" + indexRMove.ToString() + "_" + indexCMove.ToString() + "_" + imgIndex.ToString() + "_" + m_measureManageParam.pListMeasureParam[i].m_strGroupName + "_" + curRecipeName + "_" + dateTime.ToString("yyMMddHHmmss") + ".bmp";
                            StorageImage(item, isSaveImg, strFileFullPath);
                        }
                        #endregion

                        List<DataStructure.CMeasureItemResultData> list_MethorItemValue = new List<CMeasureItemResultData>();
                        List<Cscreenshot> cscreenshots = new List<Cscreenshot>();//截图信息
                        string NGimgPath = HW.Instance.systemParam.ResultPath + "\\" + wafer.CassetID + "$" + wafer.WaferStation + "\\" + waferID + "\\MeasureImg\\";

                        if (m_measureManageParam.pListMeasureParam[i].m_nEnableFunction == Function.Measure.CMeasureParam.MeasureFunctionModel.Measure)
                        {
                            measureRun(list_Image, wafer, m_measureManageParam.pListMeasureParam[i], i + j, SelectChip, NGimgPath, ref list_MethorItemValue, ref cscreenshots);

                            if (list_MethorItemValue.Count > 0)
                            {
                                resultdata.list_MethorItemValue.AddRange(list_MethorItemValue);

                            }
                        }
                        else
                        {
                            InspectionSystem.InspectResult result;
                            List<DataStructure.CMeasureResult> resultdatastmp;
                            measureRun(list_Image, m_measureManageParam.pListMeasureParam[i], i + j, SelectChip, out result, out resultdatastmp);
                            for (int k = 0; k < resultdatastmp.Count; k++)
                            {
                                if (resultdatastmp[k].list_MethorItemValue.Count > 0)
                                {
                                    resultdata.list_MethorItemValue.AddRange(resultdatastmp[k].list_MethorItemValue);

                                }
                            }
                        }

                        foreach (var item in cscreenshots)
                        {

                            if (item != null)
                            {
                                item.screenImg.Dispose();
                            }
                        }

                        foreach (var item in list_Image)
                        {
                            if (item != null)
                            {
                                item.Dispose();
                            }
                        }
                    }
                    #endregion
                }
                else//抽检
                {
                    #region
                    int SampleNum = 1;//抽N个点,取所有晶粒行列中间的值
                    int regionNum = m_measureManageParam.pListMeasureParam[i].m_SampleAxisParams.Count;
                    //第一次遍历时进来计算完 所有的检测区域的晶粒值，后面就不在进入
                    if (isFirstCyc == true)
                    {
                        HW.Instance.lightConfig.SetWorkMode(2);
                        HW.Instance.lightConfig.TurnOffAll();
                        isFirstCyc = false;
                        double fVelMovePoint = 50;
                        for (int index = 0; index < m_measureManageParam.pListMeasureParam.Count; index++)
                        {
                            if (list_FinalChip.Count == 0 || !m_measureManageParam.AllGroup)
                            {
                                for (int j = 0; j < m_measureManageParam.pListMeasureParam[index].m_SampleAxisParams.Count; j++)
                                {
                                    double rowPointAxis = m_measureManageParam.pListMeasureParam[index].m_SampleAxisParams[j].AxisRow;
                                    double colPointAxis = m_measureManageParam.pListMeasureParam[index].m_SampleAxisParams[j].AxisCol;
                                    HW.Instance.mCard._Card.MoveAxisToAbsolute(2, recipedatas.recipeBasic.FocusPos, fVel);
                                    HW.Instance.mCard._Card.MoveMultiAxisToAbsolute(new int[] { HW.Instance.mCard.ImageRowAxis, HW.Instance.mCard.ImageColumnAxis }, new double[] { rowPointAxis, colPointAxis }, fVelMovePoint);
                                    HW.Instance.mCard._Card.WaitAllAxisStop(30000);
                                    string mes = "";
                                    bool pointState = HW.Instance.mCard.CheckPosition(new int[] { HW.Instance.mCard.ImageRowAxis, HW.Instance.mCard.ImageColumnAxis, 2 }, new double[] { rowPointAxis, colPointAxis, recipedatas.recipeBasic.FocusPos }, ref mes);
                                    if (pointState != true)
                                    {
                                        Log.Error("量测Error::未能到达抽检位置,请检查轴驱动器是否报警_" + mes);
                                        continue;
                                    }

                                    #region 主检检测
                                    Thread.Sleep(50);
                                    int TriggerTimes = wafer.LightCount;
                                    HW.Instance.mCard.TriggerCamera(0, TriggerTimes);
                                    Thread.Sleep(500);

                                    List<HObject> imgs = new List<HObject>();
                                    string imgMsg = "";
                                    Stopwatch watch = new Stopwatch();
                                    for (int m = 0; m < TriggerTimes; m++)
                                    {
                                        watch.Restart();
                                        HObject himg;
                                        while (true)
                                        {
                                            bool isGetImg = Common.ImageDataOperator.GenDataCenterImage(1, out himg, ref imgMsg);
                                            if (isGetImg == true && himg != null)
                                            {
                                                imgs.Add(himg);
                                                break;
                                            }
                                            if (watch.ElapsedMilliseconds > 5000)
                                            {
                                                Log.Error("量测抽检获取区域图片超时");
                                                break;
                                            }
                                        }
                                    }
                                    if (imgs.Count == 0 || imgs.Count != TriggerTimes)
                                    {
                                        Log.Error("量测Error::取图失败");
                                        continue;
                                    }
                                    if (m_inspectPlat == null)
                                    {
                                        m_inspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, MeasurePlatName, InspectionSystem.InspectPlatType.正检);
                                    }
                                    else
                                    {
                                        if (m_inspectPlat.InspectPlatName != MeasurePlatName)
                                        {
                                            m_inspectPlat.DisposeData();
                                            m_inspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, MeasurePlatName, InspectionSystem.InspectPlatType.正检);
                                        }
                                    }
                                    string ngImgPath = HW.Instance.systemParam.ResultPath + "\\" + wafer.CassetID + "$" + wafer.WaferStation + "\\" + waferID + "\\" + "MeasureSample\\";
                                    InspectionSystem.InspectResult inspectResult = new InspectionSystem.InspectResult();
                                    inspectResult = m_inspectPlat.StartAutoInspect(imgs, 0, index, ngImgPath);
                                    List<ChipInfo> ChipInfoListArray = new List<ChipInfo>();
                                    if (inspectResult.CryInspectMes.Count > 0)
                                    {
                                        double ImgHeightZoomFactor = 1;
                                        double ImgWidthZoomFactor = 1;
                                        if (ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgZoom)
                                        {
                                            ImgHeightZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeightZoomFactor;
                                            ImgWidthZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidthZoomFactor;
                                        }
                                        double ImgHeight = HW.Instance.CameraM.CameraList[0].config.ImageHeight;
                                        double ImgWidth = HW.Instance.CameraM.CameraList[0].config.ImageWidth;
                                        double PixelRate = HW.Instance.CameraM.CameraList[0].config.PixelRate;
                                        for (int m = 0; m < inspectResult.CryInspectMes.Count; m++)
                                        {
                                            try
                                            {
                                                ChipInfo chipinfo = new ChipInfo(0, 0);
                                                //应该有三张图的地址                                    
                                                chipinfo.m_RowIndex = 0;
                                                chipinfo.m_ColIndex = index;
                                                ImgHeightZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeightZoomFactor;
                                                ImgWidthZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidthZoomFactor;
                                                //chipinfo.m_row_Image = (int)(inspectResult.CryInspectMes[i].MatchRow / ImgHeightZoomFactor);
                                                //chipinfo.m_col_Image = (int)(inspectResult.CryInspectMes[i].MatchColumn / ImgWidthZoomFactor);
                                                chipinfo.m_row_Image = (int)(inspectResult.CryInspectMes[m].MatchRow / ImgHeightZoomFactor);
                                                chipinfo.m_col_Image = (int)(inspectResult.CryInspectMes[m].MatchColumn / ImgWidthZoomFactor);
                                                chipinfo.AngleValue = (int)inspectResult.CryInspectMes[m].MatchPhi; //加上角度
                                                chipinfo.m_Bin = inspectResult.CryInspectMes[m].Bin == "0" ? "1" : inspectResult.CryInspectMes[m].Bin;//后三位是bin值，前面的是缺陷类型
                                                chipinfo.WaferErrorLoca = inspectResult.CryInspectMes[m].CryNGLoca;
                                                chipinfo.WaferErrorReason = inspectResult.CryInspectMes[m].CryNGReason;
                                                chipinfo.NGRegionColor = inspectResult.CryInspectMes[m].NGRegionColor;

                                                //图像中心的偏移量
                                                double rowOffset = (chipinfo.m_row_Image - ImgHeight / 2) * PixelRate;
                                                double colOffset = (chipinfo.m_col_Image - ImgWidth / 2) * PixelRate;

                                                //机械位置
                                                chipinfo.m_AxisRowlocal = rowPointAxis + rowOffset;
                                                chipinfo.m_AxisCollocal = colPointAxis + colOffset;
                                                ChipInfoListArray.Add(chipinfo);
                                            }
                                            catch (Exception ex)
                                            {
                                                Log.Error("量测抽检定位异常!");
                                                Log.Exception(ex);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Log.Error("量测抽检未定位到晶粒");
                                    }
                                    list_FinalChip.Add(ChipInfoListArray);
                                    #region 存图
                                    try
                                    {
                                        int imgIndex = 0;
                                        foreach (HObject item in imgs)
                                        {
                                            if (item != null)
                                            {
                                                imgIndex++;
                                                string strFilePath = HW.Instance.systemParam.MeasureImgSavePath + "\\" + waferID + "\\MeasureSample\\";
                                                if (!Directory.Exists(strFilePath))
                                                {
                                                    Directory.CreateDirectory(strFilePath);
                                                }
                                                string strFileFullPath = strFilePath + "MeasurePos_" + rowPointAxis.ToString("f2") + "_" + colPointAxis.ToString("f2") + "_" + imgIndex.ToString() + ".bmp";
                                                HOperatorSet.WriteImage(item, "bmp", 0, strFileFullPath);
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("量测抽检存图异常");
                                        Log.Exception(ex);
                                    }
                                    #endregion
                                    foreach (HObject item in imgs)
                                    {
                                        if (item != null)
                                            item.Dispose();
                                    }
                                    inspectResult.DisposeData();
                                    #endregion
                                }

                            }
                        }

                        //设置成软触发模式，并触发一次
                        HW.Instance.lightConfig.SetWorkMode(1);
                        HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.量测, 1);
                        Thread.Sleep(100);
                        HW.Instance.lightConfig.TurnOffAll();
                    }
                    else
                    {
                        //移动到量测聚焦位
                        HW.Instance.mCard._Card.MoveAxisToAbsolute(2, recipedatas.recipeBasic.MeasureFocusPos, fVel);
                        HW.Instance.mCard._Card.WaitAllAxisStop(20000);
                    }

                    for (int j = 0; j < regionNum; j++)
                    {
                        List<ChipInfo> chipsSort = null;//sunDH
                        List<ChipInfo> regionChipInfos = null;
                        if (list_FinalChip.Count > j)
                        {
                            regionChipInfos = list_FinalChip[j];
                        }
                        else
                        {
                            if (list_FinalChip.Count > 0)
                            {
                                regionChipInfos = list_FinalChip[0];
                            }
                        }
                        if (regionChipInfos == null || regionChipInfos.Count == 0)
                        {
                            foreach (List<ChipInfo> item in list_FinalChip)
                            {
                                if (item != null && item.Count > 0)
                                {
                                    regionChipInfos = item;
                                    break;
                                }
                            }
                        }
                        if (regionChipInfos == null || regionChipInfos.Count == 0)
                        {
                            Log.Error("存在未定位的拍照区域");
                            continue;
                        }
                        SampleNum = m_measureManageParam.pListMeasureParam[i].m_SampleAxisParams[j].Num;



                        int imgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                        int imgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                        if (regionChipInfos.Count > 0)
                        {
                            chipsSort = regionChipInfos.OrderBy(a => PointToCenter
                             (a.m_row_Image, a.m_col_Image, imgHeight / 2, imgWidth / 2)).ToList();//按升序最近test
                        }
                        int Cyclecount = 0;



                        //取抽检的N颗晶粒
                        lable:
                        for (int m = 0; m < SampleNum; m++)
                        {
                            ChipInfo selectChip = null;
                            if (chipsSort.Count > m)
                            {
                                selectChip = chipsSort[Cyclecount];
                            }
                            else if (chipsSort.Count > 0)
                            {
                                selectChip = chipsSort[Cyclecount];
                            }
                            else
                            {
                                //不存在晶粒
                                Log.Error("不存在抽检晶粒");
                                continue;
                            }

                            Cyclecount++;



                            //计算抽检晶粒的坐标
                            double dAxisRow = selectChip.m_AxisRowlocal;//当前晶粒的轴坐标                   
                            double dAxisCol = selectChip.m_AxisCollocal;
                            CalMapAxisPosSample(selectChip, recipedatas, ref dAxisRow, ref dAxisCol);
                            double dRow = (double)dAxisRow + m_measureManageParam.pMeasureSysParam.pRowOffset + m_measureManageParam.pMeasureSysParam.pRowCorrection + m_measureManageParam.pListMeasureParam[i].m_OffsetX;//移动距离
                            double dCol = (double)dAxisCol + m_measureManageParam.pMeasureSysParam.pColOffset + m_measureManageParam.pMeasureSysParam.pColCorrection + m_measureManageParam.pListMeasureParam[i].m_OffsetY;//移动距离
                            double dA = m_measureManageParam.pListMeasureParam[i].m_OffsetA;//角度偏移值

                            ChipInfo chip = selectChip;
                            //移动到对应的拍照位
                            int moveXYVel = 50;
                            int moveZVel = 10;
                            int moveAVel = 5;
                            HW.Instance.mCard._Card.MoveAxisToAbsolute(HW.Instance.mCard.ImageRowAxis, dRow, moveXYVel);
                            HW.Instance.mCard._Card.MoveAxisToAbsolute(HW.Instance.mCard.ImageColumnAxis, dCol, moveXYVel);
                            HW.Instance.mCard._Card.MoveAxisToReletive(3, dA, moveAVel);//轴已经转正，移动相对位置

                            bool isStop = HW.Instance.mCard._Card.WaitAllAxisStop(60000);
                            Thread.Sleep(100);//等待100ms等轴停稳定，这里不可能没停稳定

                            double curX = 0, curY = 0;
                            HW.Instance.mCard._Card.GetAxisPosition(0, ref curX);
                            HW.Instance.mCard._Card.GetAxisPosition(1, ref curY);

                            Log.Info(waferID + "系统偏移X::" + m_measureManageParam.pMeasureSysParam.pRowOffset.ToString() + "_" +
                               "系统偏移Y::" + m_measureManageParam.pMeasureSysParam.pColOffset.ToString() + "_" +
                               "修正值X::" + m_measureManageParam.pMeasureSysParam.pRowCorrection.ToString() + "_" +
                               "修正值Y::" + m_measureManageParam.pMeasureSysParam.pColCorrection + "_" +
                               "组偏移X::" + m_measureManageParam.pListMeasureParam[i].m_OffsetX + "_" +
                               "组偏移Y::" + m_measureManageParam.pListMeasureParam[i].m_OffsetY + "_" +
                               "移动坐标X::" + dRow + "_" + "移动坐标Y::" + dCol + "移动坐标A::" + dA +
                               "当前坐标X::" + curX + "_" + "当前坐标Y::" + curY);
                            string mes = "";
                            //判断轴是否走到位
                            if (!HW.Instance.mCard.CheckPosition(new int[] { HW.Instance.mCard.ImageRowAxis, HW.Instance.mCard.ImageColumnAxis }, new double[] { dRow, dCol }, ref mes))
                            {
                                //轴没走到位
                                //异常不再进行下步动作
                                Log.Error("轴未到位,请检查驱动器是否报警_" + mes);
                                continue;
                            }
                            #region 对焦
                            //开始自动对焦
                            MeasureAutoFocusManage autoFocus = m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor;
                            if (autoFocus != null)
                            {
                                double focesStartPos = autoFocus.FocusParam.StartPointPosition;
                                if (autoFocus.FocusParam.IsUseLastStartPoint)
                                {
                                    if (isFirstGroupFocus)
                                    {
                                        if (autoFocus.FocusParam.StartPointPosition == 0)
                                        {
                                            focesStartPos = recipedatas.recipeBasic.MeasureFocusPos;
                                        }
                                        else
                                        {
                                            focesStartPos = autoFocus.FocusParam.StartPointPosition;
                                        }
                                        isFirstGroupFocus = false;
                                        Log.Info("使用设置对焦起始点位开始对焦:" + focesStartPos);
                                    }
                                    else
                                    {
                                        if (MeasureAutoFocusManage.FocusPosition == 0)
                                            focesStartPos = recipedatas.recipeBasic.MeasureFocusPos;
                                        else
                                            focesStartPos = MeasureAutoFocusManage.FocusPosition;
                                        Log.Info("使用上次对焦点位开始对焦:" + focesStartPos);
                                    }
                                }
                                else
                                {
                                    if (autoFocus.FocusParam.StartPointPosition == 0)
                                    {
                                        focesStartPos = recipedatas.recipeBasic.MeasureFocusPos;
                                    }
                                    else
                                    {
                                        focesStartPos = autoFocus.FocusParam.StartPointPosition;
                                    }
                                }
                                autoFocus.AutoFocus(focesStartPos, recipedatas);//自动对焦
                                                                                //对焦完毕
                            }
                            #endregion
                            //设置的行和列,和当前走的行和列
                            int indexRMove = j;
                            int indexCMove = m;
                            selectChip.m_waferrow = indexRMove;
                            selectChip.m_wafercol = indexCMove;

                            bool isOffLine = false;
                            string imgfile = "";
                            HObject Image = null;
                            List<HObject> list_Image = new List<HObject>();
                            if (m_measureManageParam.pListMeasureParam[i].m_nEnableFunction == Function.Measure.CMeasureParam.MeasureFunctionModel.Measure)
                            {
                                Measurement.VisionInspectPlat Platobj = (Measurement.VisionInspectPlat)m_measureManageParam.pListMeasureParam[i].m_MeasureMethor;
                                for (int n = 0; n < Platobj.GetInspectLightTimeList().Count; n++)
                                {
                                    List<int> lightTime = Platobj.GetInspectLightTimeList();

                                    Image = CameraGetImage();
                                    if (Image != null)
                                    {
                                        list_Image.Add(Image);
                                    }
                                }
                            }
                            else
                            {
                                for (int n = 0; n < recipedatas.lightConfig.GetLightCount(OPTC.LightGroupType.量测); n++)
                                {
                                    Image = GetImage(isOffLine, imgfile, n + 1);
                                    if (Image != null)
                                    {
                                        list_Image.Add(Image);
                                    }
                                }
                            }

                            //保存原图
                            bool isSaveImg = true;
                            int imgIndex = 0;
                            string strFilePath = HW.Instance.systemParam.MeasureImgSavePath + "\\" + waferID + "\\Measure\\";
                            foreach (var item in list_Image)
                            {
                                imgIndex++;
                                string strFileFullPath = strFilePath + "MeasurePos_" + indexRMove.ToString() + "_" + indexCMove.ToString() + "_" + imgIndex.ToString() + "_" + m_measureManageParam.pListMeasureParam[i].m_strGroupName + ".bmp";
                                StorageImage(item, isSaveImg, strFileFullPath);
                            }

                            List<DataStructure.CMeasureItemResultData> list_MethorItemValue = new List<CMeasureItemResultData>();
                            List<Cscreenshot> cscreenshots = new List<Cscreenshot>();//截图信息
                            string NGimgPath = HW.Instance.systemParam.ResultPath + "\\" + wafer.CassetID + "$" + wafer.WaferStation + "\\" + waferID + "\\MeasureImg\\";
                            isOK = !m_measureManageParam.pListMeasureParam[0].m_StandardIsOpen;
                            if (m_measureManageParam.pListMeasureParam[i].m_nEnableFunction == Function.Measure.CMeasureParam.MeasureFunctionModel.Measure)
                            {
                                measureRun(list_Image, wafer, m_measureManageParam.pListMeasureParam[i], i + j, selectChip, NGimgPath, ref list_MethorItemValue, ref cscreenshots);
                                if (list_MethorItemValue.Count > 0)
                                {
                                    resultdata.list_MethorItemValue.AddRange(list_MethorItemValue);

                                    CryMeasureResult cry = resultdata.cryResult.Find(s => s.nRow == indexRMove && s.nCol == indexCMove);
                                    isOK = Cyclecount >= m_measureManageParam.pListMeasureParam[i].m_StandardCount || Cyclecount >= chipsSort.Count() || isOK;

                                    #region //判断该晶粒是否OK并重新选点
                                    foreach (var item in list_MethorItemValue)
                                    {
                                        double DiffData = Convert.ToDouble(item.ResultData);
                                        isOK = (m_measureManageParam.pListMeasureParam[i].m_StandardMax >= DiffData &&
                                            DiffData >= m_measureManageParam.pListMeasureParam[i].m_StandardMin) || isOK;
                                    }
                                    if (!isOK)
                                    {
                                        goto lable;
                                    }
                                    #endregion

                                    if (cry == null)
                                    {
                                        cry = new CryMeasureResult(indexRMove, indexCMove);
                                        cry.itemResults.AddRange(list_MethorItemValue);
                                        resultdata.cryResult.Add(cry);
                                    }
                                    else
                                    {
                                        cry.itemResults.AddRange(list_MethorItemValue);
                                    }
                                }
                            }
                            else
                            {
                                InspectionSystem.InspectResult result;
                                List<CMeasureResult> resultdatastmp;
                                measureRun(list_Image, m_measureManageParam.pListMeasureParam[i], i + j, selectChip, out result, out resultdatastmp);
                                for (int k = 0; k < resultdatastmp.Count; k++)
                                {
                                    if (resultdatastmp[i].list_MethorItemValue.Count > 0)
                                    {
                                        resultdata.list_MethorItemValue.AddRange(resultdatastmp[i].list_MethorItemValue);
                                        CryMeasureResult cry = resultdata.cryResult.Find(s => s.nRow == indexRMove && s.nCol == indexCMove);
                                        #region //判断该晶粒是否OK并重新选点
                                        foreach (var item in list_MethorItemValue)//resultdata.list_MethorItemValue
                                        {
                                            double DiffData = Convert.ToDouble(item.ResultData);
                                            isOK = (m_measureManageParam.pListMeasureParam[i].m_StandardMax >= DiffData &&
                                                DiffData >= m_measureManageParam.pListMeasureParam[i].m_StandardMin) || isOK;
                                        }
                                        if (!isOK)
                                        {
                                            goto lable;
                                        }
                                        #endregion


                                        if (cry == null)
                                        {
                                            cry = new CryMeasureResult(indexRMove, indexCMove);
                                            cry.itemResults.AddRange(list_MethorItemValue);
                                            resultdata.cryResult.Add(cry);
                                        }
                                        else
                                        {
                                            cry.itemResults.AddRange(list_MethorItemValue);
                                        }
                                    }
                                }
                            }
                            foreach (var item in cscreenshots)
                            {

                                if (item != null)
                                {
                                    item.screenImg.Dispose();
                                }
                            }
                            foreach (var item in list_Image)
                            {
                                if (item != null)
                                {
                                    item.Dispose();
                                }
                            }
                        }
                    }
                    #endregion
                }
            }
            HW.Instance.lightConfig.TurnOffAll();

            DateTime endTime = DateTime.Now;//结束时间
            resultdata.InspectStartTime = startTime;
            resultdata.InspectEndTime = endTime;
            TimeSpan timeSpan = endTime - startTime;
            resultdata.InspectTime = timeSpan.TotalMilliseconds.ToString();
            resultdata.InspectedTime = timeSpan;
            resultdata.CassertteNo = wafer.CassertteNo;
            resultdata.CassetID = wafer.CassetID;
            resultdata.inspectMode = 2;
            resultdata.LayerNo = wafer.LayerNo;
            resultdata.RecipeName = wafer.RecipeName;
            resultdata.WaferID = wafer.WaferID;
            resultdata.WaferProcess = wafer.WaferProcess;
            resultdata.WaferStation = wafer.WaferStation;
            resultdata.OperatorName = wafer.OperatorID;
            resultdata.MachineName = wafer.MachineID;
            string resultbaseDir = HW.Instance.systemParam.ResultPath + "\\" + resultdata.CassetID + "$" + resultdata.WaferStation + "\\" + resultdata.WaferID + "\\MeasureResult.xml";

            PublicFuctionMeth.XmlSerializer<CMeasureResult>.Save(resultdata, resultbaseDir);






            OutResultFile(resultdata);
            if (wafer != null)
                wafer.Measureresultdata = resultdata;
            return 0;
        }

        //Function.Measure.CMeasureParam Cmeasure = new Function.Measure.CMeasureParam();
        public double PointToCenter(double pointRow, double pointCol, double centerRow, double centerCol)
        {
            double Row = pointRow - centerRow;
            double Col = pointCol - centerCol;
            return Math.Sqrt(Row * Row + Col * Col);
        }





        //量测检测函数      
        public int measureRun(List<HObject> image, InspectDataSummary.WaferStatue wafer, Function.Measure.CMeasureParam measureObj, int index, ChipInfo selectChip, string NGImgPath, ref List<DataStructure.CMeasureItemResultData> list_MethorItemValue, ref List<Cscreenshot> cscreenshots)
        {
            //执行后返回执行结果
            Measurement.InspectResult result = new Measurement.InspectResult();
            //resultdata = new List<Function.Measure.CMeasureResult> ();
            try
            {
                if (measureObj == null)
                    return -1;
                if (measureObj.m_MeasureMethor == null)
                    return -1;
                if (null == image)
                    return -2;
                if (0 == image.Count)
                    return -3;
                if (!(measureObj.m_MeasureMethor is Measurement.VisionInspectPlat))
                {
                    return -1;
                }

                Measurement.VisionInspectPlat obj = (Measurement.VisionInspectPlat)measureObj.m_MeasureMethor;
                string groupName = measureObj.m_strGroupName;
                int row = selectChip.m_waferrow;
                int col = selectChip.m_wafercol;
                //结果里面还要保存截图，拍照图片，用于存图和存截图

                //截图缓存区域和区域颜色
                List<HObject> listDumpObj = new List<HObject>();
                List<string> listDumpObjColor = new List<string>();
                Measurement.InspectSystemParam sysParam = new Measurement.InspectSystemParam();
                sysParam.CamerePixRatio = m_measureManageParam.pMeasureSysParam.pMeasurePixelRate;
                sysParam.MeasureSystemScale = m_measureManageParam.pMeasureSysParam.pSystemRate;
                bool isSaveImg = m_measureManageParam.pMeasureSysParam.pIsSaveScreenShotImg;
                obj.SetSystemParam(sysParam);
                obj.StartAutoInspect(image, selectChip.m_waferrow, selectChip.m_wafercol, out result);
                #region 获取量测数据
                //for (int i = 0; i < result.CryInspectMes.Count; i++)
                //{
                //    //量测结果信息
                //    double sumdata1 = 0;
                //    double sumdata2 = -1000;
                //    double dataValue = 0;
                //    int countInfo = 0;
                //    foreach (var cryInfo in result.CryInspectMes[i].cryInspectedInfos)
                //    {
                //        countInfo++;
                //        if (cryInfo is Measurement.LineToLineDisInspectedInfo)
                //        {
                //            Measurement.LineToLineDisInspectedInfo line = cryInfo as Measurement.LineToLineDisInspectedInfo;
                //            string regionName = line.RegionName;
                //            string measureName = line.MethsName;
                //            double min = line.dMinDisc;
                //            double max = line.dMaxDisc;
                //            Measurement.JudgeResultType strMinresult = line.strMinAnalyResult;
                //            Measurement.JudgeResultType strMaxresult = line.strMaxAnalyResult;

                //            foreach (var itemOutput in line.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }
                //        else if (cryInfo is Measurement.RectangleMeasureInspectedInfo)
                //        {
                //            Measurement.RectangleMeasureInspectedInfo rect = cryInfo as Measurement.RectangleMeasureInspectedInfo;

                //            string regionName = rect.RegionName;
                //            string measureName = rect.MethsName;
                //            double len1 = rect.dResultLen1;
                //            double len2 = rect.dResultLen2;
                //            double phi = rect.dResultPhi;
                //            double centerRow = rect.dResultRowCenter;
                //            double centerCol = rect.dResultColCenter;
                //            double circumference = rect.dResultCircumference;
                //            double area = rect.dResultArea;
                //            Measurement.JudgeResultType strLen1result = rect.strLen1AnalyResult;
                //            Measurement.JudgeResultType strLen2result = rect.strLen2AnalyResult;
                //            Measurement.JudgeResultType strCircumferenceResult = rect.strCircumferenceResult;
                //            Measurement.JudgeResultType strAreaResult = rect.strAreaResult;

                //            //string strLen1Name = Measurement.RectangleMeasureInspectedInfo.emResultDataType.图像长边.ToString ();
                //            //string strLen2Name = Measurement.RectangleMeasureInspectedInfo.emResultDataType.图像短边.ToString ();
                //            foreach (var itemOutput in rect.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                regionName, measureName, strMinName,
                //                                                                strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }
                //        else if (cryInfo is Measurement.CircularMeasureInspectedInfo)
                //        {
                //            Measurement.CircularMeasureInspectedInfo circular = cryInfo as Measurement.CircularMeasureInspectedInfo;

                //            string regionName = circular.RegionName;
                //            string measureName = circular.MethsName;

                //            double centerRow = circular.dResultRowCenter;
                //            double centerCol = circular.dResultColCenter;
                //            double radius = circular.dResultRadius;
                //            double diameter = circular.dResultDiameter;
                //            double circumference = circular.dResultCircumference;
                //            double area = circular.dResultArea;
                //            Measurement.JudgeResultType strRadiusresultName = circular.RadiusAnalyResult;//OK_NG
                //            Measurement.JudgeResultType strDiameterResultName = circular.DiameterAnalyResult;
                //            Measurement.JudgeResultType strCirCumferenceResultName = circular.CircumferenceAnalyResult;
                //            Measurement.JudgeResultType strAreaResultName = circular.AreaAnalyResult;

                //            foreach (var itemOutput in circular.list_OutputData)
                //            {
                //                sumdata1 = diameter - itemOutput.StandardValue;
                //                if (sumdata1 <= 0)
                //                {
                //                    sumdata1 = 0 - sumdata1;
                //                }
                //                if (sumdata1 > sumdata2)
                //                {
                //                    dataValue = diameter;
                //                    sumdata2 = sumdata1;//sunDH
                //                }
                //                if (itemOutput.IsOutput == true && result.CryInspectMes[i].cryInspectedInfos.Count == countInfo)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), dataValue.ToString());//(value - itemOutput.StandardValue)
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }

                //        }
                //        else if (cryInfo is Measurement.CirLineDistMeasureInspectedInfo)
                //        {
                //            Measurement.CirLineDistMeasureInspectedInfo line = cryInfo as Measurement.CirLineDistMeasureInspectedInfo;
                //            string regionName = line.RegionName;
                //            string measureName = line.MethsName;
                //            double min = line.dMinDisc;
                //            double max = line.dMaxDisc;
                //            Measurement.JudgeResultType strMinresult = line.strMinAnalyResult;
                //            Measurement.JudgeResultType strMaxresult = line.strMaxAnalyResult;

                //            //结果数据项
                //            foreach (var itemOutput in line.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }
                //        else if (cryInfo is Measurement.CircularToCircularDisInspectedInfo)
                //        {
                //            Measurement.CircularToCircularDisInspectedInfo cirTocir = cryInfo as Measurement.CircularToCircularDisInspectedInfo;
                //            string regionName = cirTocir.RegionName;
                //            string measureName = cirTocir.MethsName;
                //            double dist = cirTocir.dCirCenterDisc;
                //            double radius1 = cirTocir.dCir1_RadiusDisc;
                //            double radius2 = cirTocir.dCir2_RadiusDisc;
                //            double distMin = 1;
                //            double distMax = 2;
                //            Measurement.JudgeResultType strCircenterresult = cirTocir.CirCenterAnalyResult;
                //            Measurement.JudgeResultType strCircleRadius_1result = cirTocir.Cir1_RadiusAnalyResult;
                //            Measurement.JudgeResultType strCircleRadius_2Result = cirTocir.Cir2_RadiusAnalyResult;
                //            //结果数据项
                //            foreach (var itemOutput in cirTocir.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }
                //        else if (cryInfo is Measurement.LineDistInspectedInfo)
                //        {
                //            Measurement.LineDistInspectedInfo line = cryInfo as Measurement.LineDistInspectedInfo;
                //            string regionName = line.RegionName;
                //            string measureName = line.MethsName;
                //            foreach (var itemOutput in line.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }
                //        else if (cryInfo is Measurement.Line_One_DimensionalInspectedInfo)
                //        {
                //            Measurement.Line_One_DimensionalInspectedInfo line_one_Dimensional = cryInfo as Measurement.Line_One_DimensionalInspectedInfo;
                //            string regionName = line_one_Dimensional.RegionName;
                //            string measureName = line_one_Dimensional.MethsName;
                //            double dist = line_one_Dimensional.dDisc;
                //            Measurement.JudgeResultType strMinresult = line_one_Dimensional.strDiscAnalyResult;

                //            //结果数据项
                //            foreach (var itemOutput in line_one_Dimensional.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }
                //        else if (cryInfo is Measurement.Cir_One_DimensionalInspectedInfo)
                //        {
                //            Measurement.Cir_One_DimensionalInspectedInfo cir_one_Dimensional = cryInfo as Measurement.Cir_One_DimensionalInspectedInfo;
                //            string regionName = cir_one_Dimensional.RegionName;
                //            string measureName = cir_one_Dimensional.MethsName;
                //            double dist = cir_one_Dimensional.dDisc;
                //            Measurement.JudgeResultType strMinresult = cir_one_Dimensional.strDiscAnalyResult;

                //            //结果数据项
                //            foreach (var itemOutput in cir_one_Dimensional.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }
                //        else if (cryInfo is Measurement.Meth_CircleDistancesInspectedInfo)
                //        {
                //            Measurement.Meth_CircleDistancesInspectedInfo cir_one_Dimensional = cryInfo as Measurement.Meth_CircleDistancesInspectedInfo;
                //            string regionName = cir_one_Dimensional.RegionName;
                //            string measureName = cir_one_Dimensional.MethsName;
                //            double dist = cir_one_Dimensional.dDisc;
                //            Measurement.JudgeResultType strMinresult = cir_one_Dimensional.strDiscAnalyResult;

                //            //结果数据项
                //            foreach (var itemOutput in cir_one_Dimensional.list_OutputData)
                //            {
                //                if (itemOutput.IsOutput == true)
                //                {
                //                    string strMinName = itemOutput.StrOutName;
                //                    string strresult = itemOutput.JudgeResult.ToString();
                //                    double value = itemOutput.DataValue;
                //                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                //                                                                    regionName, measureName, strMinName,
                //                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString());
                //                    list_MethorItemValue.Add(itemResultData);
                //                }
                //            }
                //        }

                //    }
                //    //获取当前位置的截图区域信息
                //    foreach (var itemDefectRegion in result.CryInspectMes[i].list_CryDefectRegion)
                //    {
                //        foreach (var itemRegionInfo in itemDefectRegion.defectRegionInfos)
                //        {
                //            if (itemRegionInfo.ObjName == (Measurement.PreRegionName.结果区域))
                //            {
                //                listDumpObj.Add(itemRegionInfo.DefectRegion);
                //                listDumpObjColor.Add(ViewWindow.iColor.green.ToString());
                //            }
                //            if (itemRegionInfo.ObjName == Measurement.PreRegionName.查找区域)
                //            {
                //                listDumpObj.Add(itemRegionInfo.DefectRegion);
                //                listDumpObjColor.Add(ViewWindow.iColor.blue.ToString());
                //            }
                //        }
                //    }
                //}
                #endregion

                //截图缓存区域和区域颜色
                Cscreenshot cscreenshot = new Cscreenshot();//截图缓存是否需要等待？？
                CalMeasureResult(image, wafer, measureObj, obj, selectChip, result, ref list_MethorItemValue, ref cscreenshot);
                //截图
                if (image.Count > 0)
                {
                    string Msg = string.Empty;
                    if (true)
                    {
                        bool screenShootImg = Screenshot(image, NGImgPath, isSaveImg, HW.Instance.systemParam.SaveMeasureImageFormat, ref cscreenshot, ref Msg);
                    }
                }
                cscreenshots.Add(cscreenshot);
                //resultdata = m_MeasureResult;          
            }
            catch (Exception ex)
            {
                //异常
                Log.Error("检测异常");
                Log.Exception(ex);
                return -11;
            }

            return 0;
        }

        //复检检测函数
        public int measureRun(List<HObject> image, Function.Measure.CMeasureParam measureObj, int index, ChipInfo selectChip, out InspectionSystem.InspectResult result, out List<DataStructure.CMeasureResult> resultdata)
        {
            result = new InspectionSystem.InspectResult();
            resultdata = new List<DataStructure.CMeasureResult>();
            try
            {
                if (!(measureObj.m_MeasureMethor is InspectionSystem.VisionInspectPlat))
                {
                    return -1;
                }
                InspectionSystem.VisionInspectPlat inspectPlat = (InspectionSystem.VisionInspectPlat)measureObj.m_MeasureMethor;

                string NGimgPath = HW.Instance.systemParam.ResultPath + "\\Test";//先保存到测试文件夹中，需要根据截图一起修改

                int row = selectChip.m_waferrow;
                int column = selectChip.m_wafercol;
                string groupName = measureObj.m_strGroupName;

                measureStopWatch.Restart();//重启秒表
                result = inspectPlat.StartAutoInspect(image, row, column, NGimgPath);

                //打印每项的检测时间，方便调试
                string timeMes;
                timeMes = measureStopWatch.ElapsedMilliseconds.ToString();
                Log.Debug("Debug::复检 - 检测" + "耗时:" + measureStopWatch.ElapsedMilliseconds.ToString());
                List<string> methType = new List<string>();//方法名
                methType.AddRange(inspectPlat.GetInspectMethList());

                result.GrabRow = row;
                result.GrabColumn = column;
                for (int i = 0; i < result.CryInspectMes.Count; i++)
                {
                    DataStructure.CMeasureResult measureResult = new DataStructure.CMeasureResult();

                    string CurMethorNGLog = "";
                    foreach (var item in methType)
                    {
                        bool bret = result.CryInspectMes[i].CryNGLoca.Contains(item);
                        if (bret == true)
                        {
                            CurMethorNGLog = item;
                            break;
                        }
                    }
                    string InspectType = "Inspect_OK";
                    string InspectItemName = "Inspect_OK";
                    string regionName = "Region_OK";
                    string methorName = "Methor_OK";
                    string resultType = CurMethorNGLog;//第几道光，第几区，什么方法缺陷(如果没有缺陷怎么办？)
                    SplitInspectPlatName(CurMethorNGLog, out InspectType, out InspectItemName, out regionName, out methorName);

                    if (InspectType == null || InspectType == "")
                    {
                        InspectType = "Inspect_OK";
                    }
                    if (InspectItemName == null || InspectItemName == "")
                    {
                        InspectItemName = "Inspect_OK";
                    }
                    if (regionName == null || regionName == "")
                    {
                        regionName = "Region_OK";
                    }
                    if (methorName == null || methorName == "")
                    {
                        methorName = "Methor_OK";
                    }
                    if (resultType == null || resultType == "")
                    {
                        resultType = "OK";
                    }
                    string resultName = "None";
                    string nRegionNum = result.CryInspectMes[i].Bin == "0" ? "1" : result.CryInspectMes[i].Bin;//后三位是bin值，前面的是缺陷类型
                    if (result.CryInspectMes[i].CryNGLoca == string.Empty)
                    {
                        resultName = "OK";
                        //nRegionNum = 0;
                    }
                    else
                    {
                        resultName = "NG";
                        //nRegionNum = 1;
                    }

                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, column,
                                                                            regionName, methorName, resultType, resultName, nRegionNum, nRegionNum, -1);
                    measureResult.list_MethorItemValue.Add(itemResultData);

                    //measureResult.list_strRegionName.Add (regionName);
                    //measureResult.list_strMethorName.Add (methorName);

                    resultdata.Add(measureResult);
                }
            }
            catch (Exception ex)
            {
                return -2;
            }
            return 0;
        }


        private bool CalMeasureResult(List<HObject> imgs, InspectDataSummary.WaferStatue wafer, Function.Measure.CMeasureParam measureObj, Measurement.VisionInspectPlat obj,
         ChipInfo selectChip, Measurement.InspectResult result, ref List<DataStructure.CMeasureItemResultData> list_MethorItemValue, ref Cscreenshot cscreenshot)
        {
            if (result == null) return false;
            try
            {
                string splitChar = "&";
                string LChar = "\"";
                string RChar = "\"";
                string groupName = measureObj.m_strGroupName;
                int row = selectChip.m_waferrow;
                int col = selectChip.m_wafercol;
                int ImageIndex = result.InspectItemImageIndex;
                string InspectItemName = result.InspectItemName;
                string InspectType = result.InspectPlatType.ToString();
                string waferID = wafer.WaferID;
                if (cscreenshot == null)
                    cscreenshot = new Cscreenshot();
                if (list_MethorItemValue == null)
                    list_MethorItemValue = new List<CMeasureItemResultData>();
                #region 截图数据
                try
                {
                    for (int m = 0; m < result.CryInspectMes.Count; m++)
                    {
                        foreach (Measurement.DefectRegion item in result.CryInspectMes[m].list_CryDefectRegion)
                        {
                            foreach (var item1 in item.defectRegionInfos)
                            {
                                if (item1 != null && item1.ObjName == (Measurement.PreRegionName.结果区域))
                                {
                                    if (item1.DefectRegion != null)
                                    {
                                        screenShotParam screenShotParam = new screenShotParam();
                                        screenShotParam.region = item1.DefectRegion.Clone();
                                        screenShotParam.InspectRegionName = item.Name;
                                        screenShotParam.InspectMethor = item.MethorName;
                                        screenShotParam.InspectItemName = InspectItemName;
                                        HTuple hv_Row = new HTuple(0), hv_Col = new HTuple(0), hv_Area = new HTuple(), objClass = new HTuple();

                                        HOperatorSet.GetObjClass(item1.DefectRegion, out objClass);
                                        if (objClass == "xld_cont")
                                        {
                                            HObject region = new HObject();
                                            HTuple count = new HTuple();
                                            HOperatorSet.CountObj(item1.DefectRegion, out count);
                                            if (count.Length > 0 && count == 1)
                                            {
                                                HOperatorSet.GenRegionContourXld(item1.DefectRegion, out region, "filled");
                                                HOperatorSet.AreaCenter(region, out hv_Area, out hv_Row, out hv_Col);
                                            }

                                            if (region != null)
                                                region.Dispose();
                                        }
                                        else
                                        {
                                            HOperatorSet.AreaCenter(item1.DefectRegion, out hv_Area, out hv_Row, out hv_Col);
                                        }
                                        screenShotParam.Row = hv_Row.D;
                                        screenShotParam.Col = hv_Col.D;
                                        cscreenshot.screenShotParams.Add(screenShotParam);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("生成量测截图数据异常");
                    Log.Exception(ex);
                    //获取截图数据异常
                }
                #endregion
                cscreenshot.screenShotImgSaveName = row + "_" + col + "_" + groupName;
                string inspectSaveName = "";
                for (int i = 0; i < result.CryInspectMes.Count; i++)
                {
                    for (int j = 0; j < result.CryInspectMes[i].cryInspectedInfos.Count; j++)
                    {
                        var cryInfo = result.CryInspectMes[i].cryInspectedInfos[j];
                        if (cryInfo is Measurement.LineToLineDisInspectedInfo)
                        {
                            Measurement.LineToLineDisInspectedInfo line = cryInfo as Measurement.LineToLineDisInspectedInfo;
                            string regionName = line.RegionName;
                            string measureName = line.MethsName;
                            double min = line.dMinDisc;
                            double max = line.dMaxDisc;
                            Measurement.JudgeResultType strMinresult = line.strMinAnalyResult;
                            Measurement.JudgeResultType strMaxresult = line.strMaxAnalyResult;
                            //截图数据
                            screenShotParam shotParam = cscreenshot.screenShotParams.Find(s => s.InspectRegionName == regionName);
                            string inspectData = regionName + "\n";
                            inspectSaveName += regionName + " ";

                            for (int k = 0; k < line.list_OutputData.Count; k++)
                            {
                                var itemOutput = line.list_OutputData[k];
                                if (itemOutput.IsOutput == true)
                                {
                                    string strMinName = itemOutput.StrOutName;
                                    string strresult = itemOutput.JudgeResult.ToString();
                                    double value = itemOutput.DataValue;
                                    string resultType = itemOutput.DataType.ToString();
                                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                                                                                    regionName, measureName, strMinName,
                                                                                    strMinresult.ToString(), value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString(), itemOutput.pixelValue);
                                    string logs = groupName + splitChar + row + splitChar + col + splitChar + InspectType + splitChar + InspectItemName + splitChar + regionName + splitChar + measureName + splitChar + resultType + splitChar + strMinName;
                                    itemResultData.Logs = LChar + logs + RChar;
                                    list_MethorItemValue.Add(itemResultData);

                                    //Measurement.LineToLineResultDataType type = itemOutput.DataType;
                                    if (k != line.list_OutputData.Count - 1)
                                    {
                                        inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                        inspectSaveName += strMinName + value.ToString("f2") + ",";
                                    }
                                    else
                                    {
                                        if (j != result.CryInspectMes[i].cryInspectedInfos.Count - 1)
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ";";
                                        }
                                        else
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + "";
                                        }
                                    }
                                }
                            }
                            if (shotParam != null)
                                shotParam.InspectDatas.Add(inspectData);
                        }
                        else if (cryInfo is Measurement.Meth_CircleDistancesInspectedInfo)
                        {
                            Measurement.Meth_CircleDistancesInspectedInfo cir_one_Dimensional = cryInfo as Measurement.Meth_CircleDistancesInspectedInfo;
                            string regionName = cir_one_Dimensional.RegionName;
                            string measureName = cir_one_Dimensional.MethsName;
                            double dist = cir_one_Dimensional.dDisc;
                            Measurement.JudgeResultType strMinresult = cir_one_Dimensional.strDiscAnalyResult;
                            string inspectData = regionName + "\n";
                            //截图数据
                            screenShotParam shotParam = cscreenshot.screenShotParams.Find(s => s.InspectRegionName == regionName);
                            int k = 0;
                            //结果数据项
                            foreach (var itemOutput in cir_one_Dimensional.list_OutputData)
                            {
                                if (itemOutput.IsOutput == true)
                                {
                                    string strMinName = itemOutput.StrOutName;
                                    string strresult = itemOutput.JudgeResult.ToString();
                                    double value = itemOutput.DataValue;
                                    string resultType = itemOutput.DataType.ToString();
                                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                                                                                    regionName, measureName, strMinName,
                                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString(), itemOutput.pixelValue);

                                    string logs = groupName + splitChar + row + splitChar + col + splitChar + InspectType + splitChar + InspectItemName + splitChar + regionName + splitChar + measureName + splitChar + resultType + splitChar + strMinName;
                                    itemResultData.Logs = LChar + logs + RChar;
                                    list_MethorItemValue.Add(itemResultData);


                                    if (k != cir_one_Dimensional.list_OutputData.Count - 1)
                                    {
                                        inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                        inspectSaveName += strMinName + value.ToString("f2") + ",";
                                    }
                                    else
                                    {
                                        if (j != result.CryInspectMes[i].cryInspectedInfos.Count - 1)
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ";";
                                        }
                                        else
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + "";
                                        }
                                    }
                                }
                                k++;
                            }
                            if (shotParam != null)
                                shotParam.InspectDatas.Add(inspectData);
                        }
                        else if (cryInfo is Measurement.RectangleMeasureInspectedInfo)
                        {
                            Measurement.RectangleMeasureInspectedInfo rect = cryInfo as Measurement.RectangleMeasureInspectedInfo;

                            string regionName = rect.RegionName;
                            string measureName = rect.MethsName;
                            double len1 = rect.dResultLen1;
                            double len2 = rect.dResultLen2;
                            double phi = rect.dResultPhi;
                            double centerRow = rect.dResultRowCenter;
                            double centerCol = rect.dResultColCenter;
                            double circumference = rect.dResultCircumference;
                            double area = rect.dResultArea;
                            Measurement.JudgeResultType strLen1result = rect.strLen1AnalyResult;
                            Measurement.JudgeResultType strLen2result = rect.strLen2AnalyResult;
                            Measurement.JudgeResultType strCircumferenceResult = rect.strCircumferenceResult;
                            Measurement.JudgeResultType strAreaResult = rect.strAreaResult;

                            screenShotParam shotParam = cscreenshot.screenShotParams.Find(s => s.InspectRegionName == regionName);
                            string inspectData = regionName + "\n";
                            inspectSaveName += regionName + " ";

                            for (int k = 0; k < rect.list_OutputData.Count; k++)
                            {
                                var itemOutput = rect.list_OutputData[k];
                                if (itemOutput.IsOutput == true)
                                {
                                    string strMinName = itemOutput.StrOutName;
                                    string strresult = itemOutput.JudgeResult.ToString();
                                    double value = itemOutput.DataValue;
                                    string resultType = itemOutput.DataType.ToString();
                                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                                                                                regionName, measureName, strMinName,
                                                                                strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString(), itemOutput.pixelValue);
                                    string logs = groupName + splitChar + row + splitChar + col + splitChar + InspectType + splitChar + InspectItemName + splitChar + regionName + splitChar + measureName + splitChar + resultType + splitChar + strMinName;
                                    itemResultData.Logs = LChar + logs + RChar;
                                    list_MethorItemValue.Add(itemResultData);

                                    Measurement.RectResultDataType type = itemOutput.DataType;
                                    if (k != rect.list_OutputData.Count - 1)
                                    {
                                        if (type != Measurement.RectResultDataType.面积)
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ",";
                                        }
                                        else
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um2" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ",";
                                        }
                                    }
                                    else
                                    {
                                        if (j != result.CryInspectMes[i].cryInspectedInfos.Count - 1)
                                        {
                                            if (type != Measurement.RectResultDataType.面积)
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + ";";
                                            }
                                            else
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um2" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + ";";
                                            }
                                        }
                                        else
                                        {
                                            if (type != Measurement.RectResultDataType.面积)
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + "";
                                            }
                                            else
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um2" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + "";
                                            }
                                        }
                                    }
                                }
                            }
                            if (shotParam != null)
                                shotParam.InspectDatas.Add(inspectData);
                        }
                        else if (cryInfo is Measurement.CircularMeasureInspectedInfo)
                        {
                            Measurement.CircularMeasureInspectedInfo circular = cryInfo as Measurement.CircularMeasureInspectedInfo;

                            string regionName = circular.RegionName;
                            string measureName = circular.MethsName;

                            double centerRow = circular.dResultRowCenter;
                            double centerCol = circular.dResultColCenter;
                            double radius = circular.dResultRadius;
                            double diameter = circular.dResultDiameter;
                            double circumference = circular.dResultCircumference;
                            double area = circular.dResultArea;
                            Measurement.JudgeResultType strRadiusresultName = circular.RadiusAnalyResult;//OK_NG
                            Measurement.JudgeResultType strDiameterResultName = circular.DiameterAnalyResult;
                            Measurement.JudgeResultType strCirCumferenceResultName = circular.CircumferenceAnalyResult;
                            Measurement.JudgeResultType strAreaResultName = circular.AreaAnalyResult;

                            screenShotParam shotParam = cscreenshot.screenShotParams.Find(s => s.InspectRegionName == regionName);
                            string inspectData = regionName + "\n";
                            inspectSaveName += regionName + " ";

                            for (int k = 0; k < circular.list_OutputData.Count; k++)
                            {
                                var itemOutput = circular.list_OutputData[k];
                                if (itemOutput.IsOutput == true)
                                {
                                    string strMinName = itemOutput.StrOutName;
                                    string strresult = itemOutput.JudgeResult.ToString();
                                    double value = itemOutput.DataValue;
                                    string resultType = itemOutput.DataType.ToString();
                                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                                                                                    regionName, measureName, strMinName,
                                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString(), itemOutput.pixelValue);
                                    string logs = groupName + splitChar + row + splitChar + col + splitChar + InspectType + splitChar + InspectItemName + splitChar + regionName + splitChar + measureName + splitChar + resultType + splitChar + strMinName;
                                    itemResultData.Logs = LChar + logs + RChar;
                                    list_MethorItemValue.Add(itemResultData);

                                    Measurement.CircleResultDataType type = itemOutput.DataType;
                                    if (k != circular.list_OutputData.Count - 1)
                                    {
                                        if (type != Measurement.CircleResultDataType.面积)
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ",";
                                        }
                                        else
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um2" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ",";
                                        }
                                    }
                                    else
                                    {
                                        if (j != result.CryInspectMes[i].cryInspectedInfos.Count - 1)
                                        {
                                            if (type != Measurement.CircleResultDataType.面积)
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + ";";
                                            }
                                            else
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um2" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + ";";
                                            }
                                        }
                                        else
                                        {
                                            if (type != Measurement.CircleResultDataType.面积)
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + "";
                                            }
                                            else
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um2" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + "";
                                            }
                                        }
                                    }
                                }
                            }
                            if (shotParam != null)
                                shotParam.InspectDatas.Add(inspectData);
                        }
                        else if (cryInfo is Measurement.CirLineDistMeasureInspectedInfo)
                        {
                            Measurement.CirLineDistMeasureInspectedInfo line = cryInfo as Measurement.CirLineDistMeasureInspectedInfo;
                            string regionName = line.RegionName;
                            string measureName = line.MethsName;
                            double min = line.dMinDisc;
                            double max = line.dMaxDisc;
                            Measurement.JudgeResultType strMinresult = line.strMinAnalyResult;
                            Measurement.JudgeResultType strMaxresult = line.strMaxAnalyResult;

                            screenShotParam shotParam = cscreenshot.screenShotParams.Find(s => s.InspectRegionName == regionName);
                            string inspectData = regionName + "\n";
                            inspectSaveName += regionName + " ";

                            //结果数据项
                            for (int k = 0; k < line.list_OutputData.Count; k++)
                            {
                                var itemOutput = line.list_OutputData[k];
                                if (itemOutput.IsOutput == true)
                                {
                                    string strMinName = itemOutput.StrOutName;
                                    string strresult = itemOutput.JudgeResult.ToString();
                                    double value = itemOutput.DataValue;
                                    string resultType = itemOutput.DataType.ToString();
                                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                                                                                    regionName, measureName, strMinName,
                                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString(), itemOutput.pixelValue);
                                    string logs = groupName + splitChar + row + splitChar + col + splitChar + InspectType + splitChar + InspectItemName + splitChar + regionName + splitChar + measureName + splitChar + resultType + splitChar + strMinName;
                                    itemResultData.Logs = LChar + logs + RChar;
                                    list_MethorItemValue.Add(itemResultData);
                                    #region 截图数据项
                                    //Measurement.CirLineResultDataType type = itemOutput.DataType;
                                    if (k != line.list_OutputData.Count - 1)
                                    {
                                        inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                        inspectSaveName += strMinName + value.ToString("f2") + ",";
                                    }
                                    else
                                    {
                                        if (j != result.CryInspectMes[i].cryInspectedInfos.Count - 1)
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ";";
                                        }
                                        else
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + "";
                                        }
                                    }
                                    #endregion
                                }
                            }
                            if (shotParam != null)
                                shotParam.InspectDatas.Add(inspectData);
                        }
                        else if (cryInfo is Measurement.CircularToCircularDisInspectedInfo)
                        {
                            Measurement.CircularToCircularDisInspectedInfo cirTocir = cryInfo as Measurement.CircularToCircularDisInspectedInfo;
                            string regionName = cirTocir.RegionName;
                            string measureName = cirTocir.MethsName;
                            double dist = cirTocir.dCirCenterDisc;
                            double radius1 = cirTocir.dCir1_RadiusDisc;
                            double radius2 = cirTocir.dCir2_RadiusDisc;
                            double distMin = 1;
                            double distMax = 2;
                            Measurement.JudgeResultType strCircenterresult = cirTocir.CirCenterAnalyResult;
                            Measurement.JudgeResultType strCircleRadius_1result = cirTocir.Cir1_RadiusAnalyResult;
                            Measurement.JudgeResultType strCircleRadius_2Result = cirTocir.Cir2_RadiusAnalyResult;

                            screenShotParam shotParam = cscreenshot.screenShotParams.Find(s => s.InspectRegionName == regionName);
                            string inspectData = regionName + "\n";
                            inspectSaveName += regionName + " ";
                            //结果数据项
                            for (int k = 0; k < cirTocir.list_OutputData.Count; k++)
                            {
                                var itemOutput = cirTocir.list_OutputData[k];
                                if (itemOutput.IsOutput == true)
                                {
                                    string strMinName = itemOutput.StrOutName;
                                    string strresult = itemOutput.JudgeResult.ToString();
                                    double value = itemOutput.DataValue;
                                    string resultType = itemOutput.DataType.ToString();
                                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                                                                                    regionName, measureName, strMinName,
                                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString(), itemOutput.pixelValue);
                                    string logs = groupName + splitChar + row + splitChar + col + splitChar + InspectType + splitChar + InspectItemName + splitChar + regionName + splitChar + measureName + splitChar + resultType + splitChar + strMinName;
                                    itemResultData.Logs = LChar + logs + RChar;
                                    list_MethorItemValue.Add(itemResultData);

                                    #region 截图数据项
                                    Measurement.CircularToCircularResultDataType type = itemOutput.DataType;
                                    if (k != cirTocir.list_OutputData.Count - 1)
                                    {
                                        inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                        inspectSaveName += strMinName + value.ToString("f2") + ",";
                                    }
                                    else
                                    {
                                        if (j != result.CryInspectMes[i].cryInspectedInfos.Count - 1)
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ";";
                                        }
                                        else
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + "";
                                        }
                                    }
                                    #endregion
                                }
                            }
                            if (shotParam != null)
                                shotParam.InspectDatas.Add(inspectData);
                        }
                        else if (cryInfo is Measurement.LineDistInspectedInfo)
                        {
                            Measurement.LineDistInspectedInfo line = cryInfo as Measurement.LineDistInspectedInfo;
                            string regionName = line.RegionName;
                            string measureName = line.MethsName;

                            screenShotParam shotParam = cscreenshot.screenShotParams.Find(s => s.InspectRegionName == regionName);
                            string inspectData = regionName + "\n";
                            inspectSaveName += regionName + " ";

                            for (int k = 0; k < line.list_OutputData.Count; k++)
                            {
                                var itemOutput = line.list_OutputData[k];
                                if (itemOutput.IsOutput == true)
                                {
                                    string strMinName = itemOutput.StrOutName;
                                    string strresult = itemOutput.JudgeResult.ToString();
                                    double value = itemOutput.DataValue;
                                    string resultType = itemOutput.DataType.ToString();
                                    CMeasureItemResultData itemResultData = new CMeasureItemResultData(groupName, row, col,
                                                                                    regionName, measureName, strMinName,
                                                                                    strresult, value.ToString(), Math.Abs((value - itemOutput.StandardValue)).ToString(), itemOutput.pixelValue);
                                    string logs = groupName + splitChar + row + splitChar + col + splitChar + InspectType + splitChar + InspectItemName + splitChar + regionName + splitChar + measureName + splitChar + resultType + splitChar + strMinName;
                                    itemResultData.Logs = LChar + logs + RChar;
                                    list_MethorItemValue.Add(itemResultData);

                                    #region 截图数据项
                                    Measurement.LineResultDataType type = itemOutput.DataType;
                                    if (k != line.list_OutputData.Count - 1)
                                    {
                                        if (type != Measurement.LineResultDataType.线比例)
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ",";
                                        }
                                        else
                                        {
                                            inspectData += strMinName + ":" + value.ToString("f2") + "" + "\n";
                                            inspectSaveName += strMinName + value.ToString("f2") + ",";
                                        }
                                    }
                                    else
                                    {
                                        if (j != result.CryInspectMes[i].cryInspectedInfos.Count - 1)
                                        {
                                            if (type != Measurement.LineResultDataType.线比例)
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + ";";
                                            }
                                            else
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + ";";
                                            }
                                        }
                                        else
                                        {
                                            if (type != Measurement.LineResultDataType.线比例)
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "um" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + "";
                                            }
                                            else
                                            {
                                                inspectData += strMinName + ":" + value.ToString("f2") + "" + "\n";
                                                inspectSaveName += strMinName + value.ToString("f2") + "";
                                            }
                                        }
                                    }
                                    #endregion

                                }
                            }
                            if (shotParam != null)
                                shotParam.InspectDatas.Add(inspectData);
                        }
                    }
                }

                cscreenshot.screenShotImgSaveName += inspectSaveName;
                cscreenshot.imgIndex = ImageIndex;
                if (imgs.Count > ImageIndex)
                {
                    if (imgs[ImageIndex] != null)
                        cscreenshot.screenImg = imgs[ImageIndex].Clone();
                }
            }
            catch (Exception ex)
            {
                Log.Error("量测统计数据异常");
                Log.Exception(ex);
                return false;
            }
            return true;
        }





        public bool Screenshot(List<HObject> imgs, string NgImgPath, bool isSaveNgImg, ImageFormat saveImageFormat, ref Cscreenshot cscreenshot, ref string Msg)
        {
            if (imgs == null || imgs.Count == 0)
            {
                Msg += "输入图像为NULL";
                return false;
            }

            HObject dumpImage;
            try
            {
                int ImageIndex = cscreenshot.imgIndex;
                HObject img;
                if (imgs.Count > ImageIndex)
                {
                    img = imgs[ImageIndex];
                }
                else
                {
                    img = imgs[0];
                }
                HTuple imageWidth, imageHeight, WindowsHandle;
                HOperatorSet.GetImageSize(img, out imageWidth, out imageHeight);
                HOperatorSet.OpenWindow(0, 0, imageWidth, imageHeight, 0, "buffer", "", out WindowsHandle);
                HOperatorSet.SetPart(WindowsHandle, 0, 0, imageHeight, imageWidth);
                HOperatorSet.DispObj(img, WindowsHandle);//显示图片
                HOperatorSet.SetDraw(WindowsHandle, "margin");
                HOperatorSet.SetColor(WindowsHandle, "blue");

                int fontWidth = 200;
                int fontHeight = 200;
                List<screenShotParam> shotParams = XML.XMLSerializer<List<screenShotParam>>.Clone(cscreenshot.screenShotParams);
                for (int i = 0; i < cscreenshot.screenShotParams.Count; i++)
                {
                    if (cscreenshot.screenShotParams[i].region != null)
                    {
                        HTuple count;

                        HOperatorSet.CountObj(cscreenshot.screenShotParams[i].region, out count);
                        for (int a = 0; a < count; a++)
                        {
                            HObject tran;
                            HOperatorSet.SelectObj(cscreenshot.screenShotParams[i].region, out tran, a + 1);
                            HObject tran2;
                            HOperatorSet.GenRegionContourXld(tran, out tran2, "filled");
                            HOperatorSet.DispObj(tran2, WindowsHandle);
                        }

                    }
                    //在区域位置写入值
                    //判断行列是否靠近图像边缘，或者是否已经存在比较靠近的行列
                    int row = (int)cscreenshot.screenShotParams[i].Row;
                    int col = (int)cscreenshot.screenShotParams[i].Col;
                    List<screenShotParam> screenShotParams = shotParams.FindAll(s => (s.Col < (col + fontWidth)) && (s.Col > (col - 1)));
                    if (screenShotParams != null && screenShotParams.Count > 1)
                    {
                        //存在多个区域在同一列范围内,取第一个,左移200，上移200
                        int k = 0;
                        foreach (screenShotParam item in screenShotParams)
                        {
                            foreach (string text in item.InspectDatas)
                            {
                                HOperatorSet.DispText(WindowsHandle, text, "image", item.Row + 100 * k, item.Col + 100 * k, "red", new HTuple(), new HTuple());
                                break;
                            }
                            k++;
                        }
                    }
                    else if (screenShotParams != null && screenShotParams.Count > 0)
                    {
                        foreach (screenShotParam item in screenShotParams)
                        {
                            int k = 0;
                            foreach (string text in item.InspectDatas)
                            {
                                HOperatorSet.DispText(WindowsHandle, text, "image", item.Row + 100 * k, item.Col + 100 * k, "red", new HTuple(), new HTuple());
                                break;
                            }
                            k++;
                        }
                    }
                }

                HOperatorSet.DumpWindowImage(out dumpImage, WindowsHandle);
                if (!Directory.Exists(NgImgPath))
                {
                    Directory.CreateDirectory(NgImgPath);
                }
                HOperatorSet.WriteImage(dumpImage, saveImageFormat.ToString(), 0, NgImgPath + "\\" + cscreenshot.screenShotImgSaveName + "." + saveImageFormat.ToString());
                HOperatorSet.CloseWindow(WindowsHandle);
            }
            catch (Exception ex)
            {
                Msg += ex.ToString();
                return false;
            }
            return true;
        }







        private int OutResultFile(DataStructure.CMeasureResult resultdata)
        {
            try
            {
                int OKNum = 0;
                int NGNum = 0;
                int AllNum = 0;
                foreach (var item in resultdata.list_MethorItemValue)
                {
                    if (item.ResultState.Contains("OK") || item.ResultState.Contains("ok") || item.ResultState.Contains(ResultStates.OK.ToString()))
                    {
                        OKNum++;
                    }
                    else
                    {
                        NGNum++;
                    }
                }
                AllNum = resultdata.list_MethorItemValue.Count;
                int OKPecent = 0;
                int NGPecent = 0;
                if (AllNum > 0)
                {
                    OKPecent = OKNum / AllNum;
                    NGPecent = NGNum / AllNum;
                }

                OutReportManager.ResultDispInfo resultDispInfo = new OutReportManager.ResultDispInfo();
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品ID.ToString(), resultdata.WaferID));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品批号_料盒ID.ToString(), resultdata.CassetID));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.工序.ToString(), resultdata.WaferProcess));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.站点.ToString(), resultdata.WaferStation));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.操作员名称.ToString(), HW.Instance.basicParam.OperatorName));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.机台编号.ToString(), HW.Instance.basicParam.MachineName));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测NG数.ToString(), NGNum));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测OK数.ToString(), OKNum));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月.ToString(), resultdata.InspectStartTime.ToString("yyyy年MM月")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日_横杠.ToString(), resultdata.InspectStartTime.ToString("yyyy-MM-dd")));

                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd HH:mm")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分秒.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_时分秒.ToString(), resultdata.InspectStartTime.ToString("HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测总数.ToString(), AllNum));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月.ToString(), resultdata.InspectEndTime.ToString("yyyy年MM月")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日_横杠.ToString(), resultdata.InspectEndTime.ToString("yyyy-MM-dd")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd HH:mm")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分秒.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_时分秒.ToString(), resultdata.InspectEndTime.ToString("HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测良率.ToString(), OKPecent));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间.ToString(), resultdata.InspectTime));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间_分秒毫秒.ToString(), resultdata.InspectedTime.TotalSeconds));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.配方名称.ToString(), resultdata.RecipeName));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测数据.ToString(), ""));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测标准差数据.ToString(), ""));
                int hour = DateTime.Now.Hour;
                int min = DateTime.Now.Minute;
                if (hour >= 8 && hour < 20)
                {
                    if (min >= 0 && hour <= 30)
                    {
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "A"));
                    }
                    else
                    {
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                    }
                }
                else
                {
                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                }


                OutReportManager.OutResultFileDatas OutResultFileDatas = new OutReportManager.OutResultFileDatas();

                string resultFileColDir = HW.Instance.systemParam.ResultFileColDir + "\\" + resultdata.CassetID + "$" + resultdata.WaferStation + "\\" + resultdata.WaferID;
                string resultbaseDir = HW.Instance.systemParam.ResultPath + "\\" + resultdata.CassetID + "$" + resultdata.WaferStation + "\\" + resultdata.WaferID;

                OutReportManager.OutResultFileHelper outResultFileHelper = new OutReportManager.OutResultFileHelper(AppDomain.CurrentDomain.BaseDirectory + "\\Param\\RecipeParamModel\\" + recipedatas.recipeBasic.RecipeModelName + "\\");
                outResultFileHelper.OutNeedMeasureFile(ref resultDispInfo, resultdata.list_MethorItemValue, resultdata.cryResult,
                                                                 resultbaseDir,
                                                                 out OutResultFileDatas, resultFileColDir);
            }
            catch (Exception ex)
            {
                return -1;
            }
            return 0;
        }
        /// <summary>
        /// 使用第几道光触发获取图片,相机
        /// </summary>
        /// <param name="lightTime"></param>
        /// <returns></returns>
        public HObject GetImage(bool isOffLine, string imgfile = "", int lightTime = 1, int overTime = 2000)
        {
            HObject img = null;
            try
            {
                if (isOffLine == false)
                {
                    if (HW.Instance.CameraM.CameraList.Count <= 1)
                        return img;
                    //默认使用第二个相机
                    int CameraIndex = 1;
                    CameraFactory.CameraBase CameraObj = HW.Instance.CameraM.CameraList[CameraIndex];
                    OPTC.OPTController LightObj = HW.Instance.lightConfig;
                    HObject imgtmp;
                    //判断相机是否为
                    CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                    double dCamTriggerModel = 0;
                    CameraObj.GetProperty(CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                    if (camTriggerModel != CameraFactory.CameraTriggerMode.SoftTrigger)
                    {
                        CameraObj.SetProperty(CameraFactory.CameraProperty.TriggerMode, dCamTriggerModel, CameraFactory.CameraTriggerMode.SoftTrigger);
                    }
                    if (recipedatas != null)
                    {
                        if (recipedatas.lightConfig.GetLightCount(OPTC.LightGroupType.量测) >= lightTime)
                        {
                            LightObj.SoftTrigger(OPTC.LightGroupType.量测, recipedatas.lightConfig.lightGroupParams, lightTime);//触发第一道光控
                        }
                        else
                        {
                            LightObj.SoftTrigger(OPTC.LightGroupType.量测, recipedatas.lightConfig.lightGroupParams, 1);//触发第一道光控
                        }
                    }
                    else
                    {
                        HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.量测, 1);
                    }
                    CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();
                    if (CameraObj != null)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            ImageData = CameraObj.TakePhoto();
                            if (ImageData.DataLength > 0)
                            {
                                break;
                            }
                        }
                    }

                    string errMsg = string.Empty;
                    bool bret = Common.ImageDataOperator.GenSoftTriggetImage(ImageData, out img, ref errMsg);
                    if (bret != true)
                    {
                        Log.Error(errMsg);
                    }
                    LightObj.TurnOffAll();
                }
                else
                {
                    //if (File.Exists (imgfile))
                    //{
                    //    try
                    //    {
                    //        HOperatorSet.ReadImage (out img, imgfile);
                    //    }
                    //    catch (Exception e)
                    //    {

                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                Log.Error("Measure::取图异常");
                Log.Exception(ex);
            }
            return img;
        }

        /// <summary>
        /// 使用第几道光触发获取图片,相机
        /// </summary>
        /// <param name="lightTime"></param>
        /// <returns></returns>
        public HObject CameraGetImage()
        {
            HObject img = null;
            try
            {
                CameraFactory.CameraBase CameraObj = HW.Instance.CameraM.CameraList[1];

                //判断相机是否为
                CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                double dCamTriggerModel = 0;
                CameraObj.GetProperty(CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                if (camTriggerModel != CameraFactory.CameraTriggerMode.SoftTrigger)
                {
                    CameraObj.SetProperty(CameraFactory.CameraProperty.TriggerMode, dCamTriggerModel, CameraFactory.CameraTriggerMode.SoftTrigger);
                }

                CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();
                if (CameraObj != null)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        ImageData = CameraObj.TakePhoto();
                        if (ImageData.DataLength > 0)
                        {
                            break;
                        }
                    }
                }
                string errMsg = string.Empty;
                bool bret = Common.ImageDataOperator.GenSoftTriggetImage(ImageData, out img, ref errMsg);
                if (bret != true)
                {
                    Log.Error(errMsg);
                }

            }
            catch (Exception ex)
            {
                Log.Error("Measure::取图异常");
                Log.Exception(ex);
            }
            return img;
        }

        //生成截图
        public HObject Screenshot(HObject img, List<HObject> listObj, List<string> listObjColor, ref string Msg)
        {
            if (img == null || img.IsInitialized() != true)
            {
                Msg += "输入图像为NULL";
                return null;
            }
            HObject dumpImage;
            HOperatorSet.GenEmptyObj(out dumpImage);
            try
            {
                HObject image = img;
                HTuple imageWidth, imageHeight, WindowsHandle;
                HOperatorSet.GetImageSize(image, out imageWidth, out imageHeight);
                HOperatorSet.OpenWindow(0, 0, imageWidth, imageHeight, 0, "buffer", "", out WindowsHandle);
                HOperatorSet.SetDraw(WindowsHandle, "margin");

                for (int i = 0; i < listObj.Count; i++)
                {
                    if (listObjColor.Count > i)
                    {
                        HOperatorSet.SetColor(WindowsHandle, listObjColor[i]);
                    }
                    else if (listObjColor.Count > 0)
                    {
                        HOperatorSet.SetColor(WindowsHandle, listObjColor[0]);
                    }
                    else
                    {
                        HOperatorSet.SetColor(WindowsHandle, "red");
                    }
                    HOperatorSet.DispObj(listObj[i], WindowsHandle);

                }

                HOperatorSet.DumpWindowImage(out dumpImage, WindowsHandle);
                //HOperatorSet.WriteImage (dumpImage, "jpg", 0, "D:\\HanslaserWorkspace\\01\\Hanslaser\\05-COW\\Image\\Image\\量测截图保存路径\\1.jpg");
                HOperatorSet.CloseWindow(WindowsHandle);

            }
            catch (Exception ex)
            {
                Msg += ex.ToString();
                return null;
            }
            return dumpImage;
        }

        //保存图片
        public bool StorageImage(HObject img, bool isSaveImage, string strSaveFile)
        {
            try
            {
                string savePath = strSaveFile.Substring(0, strSaveFile.LastIndexOf("\\"));
                if (savePath != null && savePath != "")
                {
                    if (!Directory.Exists(savePath))
                    {
                        Directory.CreateDirectory(savePath);
                    }
                }
                if (img != null)
                {
                    if (img.IsInitialized() != false)
                    {
                        HOperatorSet.WriteImage(img, "bmp", 0, strSaveFile);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("量测存图失败");
                Log.Exception(ex);
            }
            return true;
        }
        /// <summary>
        /// 获取当前点相邻的最近点
        /// </summary>
        /// <param name="array"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="Range"></param>
        /// <param name="info"></param>
        /// <returns></returns>
        private bool GetChipInfoNeighbor(List<ChipInfo> array, int row, int col, int Range, out ChipInfo info)
        {
            info = null;
            try
            {
                //记录存在的邻近点信息
                List<ChipInfo> list_neighborPoint = new List<ChipInfo>();

                list_neighborPoint = array.FindAll(s => s.m_waferrow >= (row - Range) && s.m_waferrow <= (row + Range) && s.m_wafercol >= (col - Range) && s.m_wafercol <= (col + Range));
                if (list_neighborPoint.Count > 0)
                {
                    ChipInfo tmp = null;
                    int nMinDist = Range;
                    for (int i = 0; i < list_neighborPoint.Count; i++)
                    {
                        int R = list_neighborPoint[i].m_waferrow;
                        int C = list_neighborPoint[i].m_wafercol;
                        int Dist = Math.Abs(R - row) + Math.Abs(C - col);
                        if (Dist < nMinDist)
                        {
                            tmp = list_neighborPoint[i];
                        }
                    }
                    info = tmp;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {

                return false;
            }
            return true;
        }

        /// <summary>
        /// 将列表数据转换为数组
        /// </summary>
        /// <param name="ProbewaferChipdataList"></param>
        /// <param name="ChipInfoListList"></param>
        private ChipInfo[,] ListConvertChipInfoArray(List<ChipInfo> ProbewaferChipdataList, ref TwoDIndex ProbeZeroOffset)
        {
            int m_wafer_min_x;
            int m_wafer_min_y;
            int m_wafer_max_x;
            int m_wafer_max_y;
            TwoDIndex originIndex = new TwoDIndex();
            ChipInfo[,] ChipInfoArray = null;
            try
            {
                m_wafer_max_x = ProbewaferChipdataList.Select(item => item.m_waferrow).Max();
                m_wafer_max_y = ProbewaferChipdataList.Select(item => item.m_wafercol).Max();
                m_wafer_min_x = ProbewaferChipdataList.Select(item => item.m_waferrow).Min();
                m_wafer_min_y = ProbewaferChipdataList.Select(item => item.m_wafercol).Min();

                originIndex.row = -m_wafer_min_x;
                originIndex.col = -m_wafer_min_y;

                ProbeZeroOffset = new TwoDIndex(originIndex.row, originIndex.col);

                int RowCount = m_wafer_max_x - m_wafer_min_x + 1;
                int ColCount = m_wafer_max_y - m_wafer_min_y + 1;

                ChipInfoArray = new ChipInfo[RowCount, ColCount];

                int r, c;
                for (int i = 0; i < ProbewaferChipdataList.Count; i++)
                {
                    r = ProbewaferChipdataList[i].m_waferrow + (int)originIndex.row; //代表列
                    c = ProbewaferChipdataList[i].m_wafercol + (int)originIndex.col; //da

                    ChipInfoArray[r, c] = ProbewaferChipdataList[i];
                    //ChipInfoArray[r, c].m_waferrow = r;
                    //ChipInfoArray[r, c].m_wafercol = c;

                }
            }
            catch (Exception ex)
            {
                //HW.LogNet.WriteError("列表数据转换成数组异常:" + ex.ToString());

            }

            return ChipInfoArray;
        }
        //计算数据的空洞点
        private List<List<ChipInfo>> EmptyChipInfo(ChipInfo[,] ChipInfoArray, int BorderRemove)
        {
            List<List<ChipInfo>> EmptyChipInfoListArray = new List<List<ChipInfo>>();
            List<ChipInfo> EmptyChipInfoList = null;
            List<ChipInfo> TempEmptyChipInfoList = null;
            try
            {
                //将每行空的晶粒放入列表中
                for (int i = 0 + BorderRemove; i < ChipInfoArray.GetLength(0) - BorderRemove; i++)
                {
                    EmptyChipInfoList = null; //每次新的一行要赋值为空
                    TempEmptyChipInfoList = null;
                    for (int j = 0 + BorderRemove; j < ChipInfoArray.GetLength(1) - BorderRemove; j++)
                    {
                        if (ChipInfoArray[i, j] != null && EmptyChipInfoList == null) //该行的第一个有数据的数组
                        {
                            EmptyChipInfoList = new List<ChipInfo>();
                            TempEmptyChipInfoList = new List<ChipInfo>();
                        }
                        else
                        {
                            //每次判断是不是后面还有数据，还有说明是空的晶粒，没有即已经结束了
                            if (EmptyChipInfoList != null && ChipInfoArray[i, j] == null) //可以加入空晶粒数据了
                            {
                                TempEmptyChipInfoList.Add(new ChipInfo(i, j));
                            }
                            else if (EmptyChipInfoList != null && ChipInfoArray[i, j] != null) //要将之前的空的放入空晶粒队列中
                            {
                                foreach (ChipInfo chip in TempEmptyChipInfoList)
                                {
                                    EmptyChipInfoList.Add(chip);
                                }

                                TempEmptyChipInfoList.Clear();
                            }
                        }
                    }

                    EmptyChipInfoListArray.Add(EmptyChipInfoList); //将空队列加入队列总列表中
                }
            }
            catch (Exception ex)
            {
                //HW.LogNet.WriteError("获取空洞数据异常");
                //HW.LogNet.WriteException(ex);
            }

            return EmptyChipInfoListArray;
        }
        //计算原点偏移
        private TwoDIndex MoveOffset(int RowOffset, int ColOffset, List<List<ChipInfo>> ProbeChipInfoList, List<List<ChipInfo>> AOIChipInfoList)
        {
            TwoDIndex OffsetPosition = new TwoDIndex(0, 0);
            int SimilarWaferCount = 0; //相似晶粒个数
            int TempSimilarWaferCount = 0; //相似晶粒个数
            List<TwoDIndex> ProbeEmptyList = new List<TwoDIndex>();
            try
            {
                for (int i = -RowOffset; i < RowOffset; i++)
                {
                    for (int j = -ColOffset; j < ColOffset; j++)
                    {
                        ProbeEmptyList.Clear();

                        foreach (List<ChipInfo> ChipInfoList in ProbeChipInfoList)
                        {
                            foreach (ChipInfo chip in ChipInfoList)
                            {
                                if (chip != null)
                                    ProbeEmptyList.Add(new TwoDIndex(chip.m_waferrow, chip.m_wafercol)); //前面是行，后面是列
                            }
                        }

                        TempSimilarWaferCount = 0;
                        foreach (List<ChipInfo> ChipInfoList in AOIChipInfoList)
                        {
                            foreach (ChipInfo aoichip in ChipInfoList)
                            {
                                TwoDIndex aoiPoint = new TwoDIndex(aoichip.m_waferrow + i, aoichip.m_wafercol + j);
                                if (ProbeEmptyList.Contains(aoiPoint))
                                {
                                    TempSimilarWaferCount++;
                                }
                            }
                        }


                        //找到相似度最好的点位
                        if (SimilarWaferCount < TempSimilarWaferCount)
                        {
                            SimilarWaferCount = TempSimilarWaferCount;
                            TempSimilarWaferCount = 0;
                            OffsetPosition = new TwoDIndex(i, j);
                        }

                        //找到相似度最好的点位
                        if (SimilarWaferCount < TempSimilarWaferCount)
                        {
                            SimilarWaferCount = TempSimilarWaferCount;
                            TempSimilarWaferCount = 0;
                            OffsetPosition = new TwoDIndex(i, j);
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                //HW.LogNet.WriteException(ex);
            }

            return OffsetPosition;

        }
        //把数据移动到原始Map档案的原点上
        private bool CalPointCommon(int RowOffset, int ColOffset, ChipInfo[,] array_OriChip, ChipInfo[,] array_TgtChip, out ChipInfo[,] array_Chip)
        {
            array_Chip = null;
            try
            {
                array_Chip = new ChipInfo[array_OriChip.GetLength(0), array_OriChip.GetLength(1)];
                for (int m = 0; m < array_OriChip.GetLength(0); m++)
                {
                    for (int k = 0; k < array_OriChip.GetLength(1); k++)
                    {
                        if ((m - RowOffset) < array_TgtChip.GetLength(0) && (m - RowOffset) >= 0
                            && (k - ColOffset) < array_TgtChip.GetLength(1) && (k - ColOffset) >= 0)
                        {
                            if (array_OriChip[m, k] != null)
                            {
                                if (array_TgtChip[m - RowOffset, k - ColOffset] != null)
                                {
                                    array_Chip[m, k] = new ChipInfo(array_OriChip[m, k].m_waferrow, array_OriChip[m, k].m_wafercol);
                                    array_Chip[m, k].m_AxisRowlocal = array_TgtChip[m - RowOffset, k - ColOffset].m_AxisRowlocal;
                                    array_Chip[m, k].m_AxisCollocal = array_TgtChip[m - RowOffset, k - ColOffset].m_AxisCollocal;
                                    array_Chip[m, k].m_Bin = array_TgtChip[m - RowOffset, k - ColOffset].m_Bin;
                                    array_Chip[m, k].m_row_Image = array_TgtChip[m - RowOffset, k - ColOffset].m_row_Image;
                                    array_Chip[m, k].m_col_Image = array_TgtChip[m - RowOffset, k - ColOffset].m_col_Image;
                                    array_Chip[m, k].m_RowIndex = array_TgtChip[m - RowOffset, k - ColOffset].m_RowIndex;
                                    array_Chip[m, k].m_ColIndex = array_TgtChip[m - RowOffset, k - ColOffset].m_ColIndex;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        private bool PointCommon(ChipInfo[,] array_OriChip, ChipInfo[,] array_TgtChip, bool isSample, int TimeOut, int NewCombineType, out List<ChipInfo> list_Chip)
        {
            list_Chip = new List<ChipInfo>();
            bool isRet = true;
            try
            {
                int BorderRemove = 3;
                int MoveDistance = 3;

                int rowOffset = Math.Abs(array_OriChip.GetLength(0) - array_TgtChip.GetLength(0));
                int colOffset = Math.Abs(array_OriChip.GetLength(1) - array_TgtChip.GetLength(1));
                bool isCombineOK = false;
                //计算出原点偏移了多少行列
                TwoDIndex Offset = new TwoDIndex();

                //判断合档是否超时
                try
                {
                    Thread threadToKill = null;
                    Action wrappedAction = () =>
                    {
                        threadToKill = Thread.CurrentThread;
                        if (isSample == true)
                        {
                            Offset = new TwoDIndex(0, 0);
                            isCombineOK = true;
                        }
                        else if (NewCombineType == 1)
                        {
                            #region 新合档方式                 
                            try
                            {
                                List<ChipInfoBase> ori_chipInfos;
                                List<ChipInfoBase> target_chipInfos;
                                string mes;

                                PublicFuctionMeth.ChipInfoModify.ArrayConvertChipList(array_TgtChip, out target_chipInfos, out mes);
                                PublicFuctionMeth.ChipInfoModify.ArrayConvertChipList(array_OriChip, out ori_chipInfos, out mes);
                                if (WaferDisp.WaferAlignment.Execute2(ori_chipInfos, target_chipInfos, out Offset.row, out Offset.col))
                                {
                                    isCombineOK = true;
                                }
                                else
                                {
                                    isRet = false;
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error("量测合档失败");
                                Log.Exception(ex);
                                isRet = false;
                            }
                            #endregion
                        }
                        else if (NewCombineType == 2)
                        {
                            #region 新合档2
                            try
                            {
                                List<ChipInfoBase> ori_chipInfos;
                                List<ChipInfoBase> target_chipInfos;
                                string mes;
                                PublicFuctionMeth.ChipInfoModify.ArrayConvertChipList(array_TgtChip, out target_chipInfos, out mes);
                                PublicFuctionMeth.ChipInfoModify.ArrayConvertChipList(array_OriChip, out ori_chipInfos, out mes);
                                if (WaferDisp.WaferAlignment.AlignmentByMark(ori_chipInfos, target_chipInfos, out Offset.row, out Offset.col, true, BorderRemove))
                                {
                                    isCombineOK = true;
                                }
                                else
                                {
                                    isRet = false;
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error("量测合档方式2失败");
                                Log.Exception(ex);
                                isRet = false;
                            }
                            #endregion
                        }
                        else
                        {
                            List<List<ChipInfo>> EmptyOri = EmptyChipInfo(array_OriChip, BorderRemove);
                            List<List<ChipInfo>> EmptyAOI = EmptyChipInfo(array_TgtChip, BorderRemove);
                            Offset = MoveOffset(rowOffset + MoveDistance, colOffset + MoveDistance, EmptyOri, EmptyAOI);
                        }
                    };
                    IAsyncResult result = wrappedAction.BeginInvoke(null, null);
                    if (result.AsyncWaitHandle.WaitOne(TimeOut))
                    {
                        wrappedAction.EndInvoke(result);
                        Log.Info("量测合档完成");
                    }
                    else
                    {
                        threadToKill.Abort();
                        Log.Error("量测Error:;合档超时,是否正检数据进行检测");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("量测合档异常");
                    Log.Exception(ex);
                }


                ChipInfo[,] array = null;

                bool bret = CalPointCommon(Offset.row, Offset.col, array_OriChip, array_TgtChip, out array);
                if (array != null)
                {
                    for (int i = 0; i < array.GetLength(0); i++)
                    {
                        for (int j = 0; j < array.GetLength(1); j++)
                        {
                            if (array[i, j] != null)
                            {
                                list_Chip.Add(array[i, j]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                isRet = false;
                return isRet;
            }
            return isRet;
        }

        //写结果数据到文档中

        //获取检测结果
        private int SplitInspectPlatName(string methorList, out string InspectPlatType, out string InspectItemName, out string RegionName, out string MethorName)
        {
            RegionName = "";
            MethorName = "";
            InspectPlatType = "";
            InspectItemName = "";

            //inspectPlatParam.InspectPlatType + "&" + inspectItem.InspectItemName + "&" + region.RegionName + "&" + meth.GetBaseParam ().MethName
            string splitChar = "&";
            try
            {
                string[] data = methorList.Split('&');

                if (data.Length > 3)
                {
                    InspectPlatType = data[0];
                    InspectItemName = data[1];
                    RegionName = data[2];
                    MethorName = data[3];
                }
            }
            catch (Exception ex)
            {
            }
            return 0;
        }
        public List<string> GetMeasureInspectMethAllPointList()
        {
            List<string> InspectMethAllPointList = new List<string>();
            try
            {
                char splitChar = '&';
                string LChar = "\"";
                string RChar = "\"";
                for (int i = 0; i < m_measureManageParam.pListMeasureParam.Count; i++)
                {
                    List<string> inspectMethList = new List<string>();
                    if (m_measureManageParam.pListMeasureParam[i].m_MeasureMethor is Measurement.VisionInspectPlat)
                    {
                        Measurement.VisionInspectPlat obj = (Measurement.VisionInspectPlat)m_measureManageParam.pListMeasureParam[i].m_MeasureMethor;
                        if (null != obj)
                        {
                            inspectMethList = obj.GetInspectMethList();
                            //给每个方法加上组别名称,第几行，第几列。统计数据时，就使用组别名，第几行，第几列来进行统计
                            string groupName = m_measureManageParam.pListMeasureParam[i].m_strGroupName;
                            #region 检测报表每项输出项
                            if (m_measureManageParam.IsSample != true)
                            {
                                foreach (ChipInfo chipInfo in m_measureManageParam.pListMeasureParam[i].m_listChip)
                                {
                                    int row = chipInfo.m_waferrow;
                                    int col = chipInfo.m_wafercol;
                                    foreach (string item in inspectMethList)
                                    {
                                        string inspectMeths = LChar + groupName + splitChar + row + splitChar + col + splitChar + item + RChar;
                                        InspectMethAllPointList.Add(inspectMeths);
                                    }
                                }
                            }
                            else
                            {
                                for (int m = 0; m < m_measureManageParam.pListMeasureParam[i].m_SampleAxisParams.Count; m++)
                                {
                                    for (int n = 0; n < m_measureManageParam.pListMeasureParam[i].m_SampleAxisParams[m].Num; n++)
                                    {
                                        double row = m_measureManageParam.pListMeasureParam[i].m_SampleAxisParams[m].AxisRow;
                                        int col = n + 1;
                                        foreach (string item in inspectMethList)
                                        {
                                            string inspectMeths = LChar + groupName + splitChar + row + splitChar + col + splitChar + item + RChar;
                                            InspectMethAllPointList.Add(inspectMeths);
                                        }
                                    }
                                }
                            }
                            #endregion
                            #region 每组均值的报表输出内容
                            List<string> groupAverages = new List<string>();
                            foreach (string item in inspectMethList)
                            {
                                string[] methsData = item.Split(splitChar);
                                if (methsData.Length > 5)
                                {
                                    string RegionName = LChar + groupName + splitChar + methsData[0] + splitChar + methsData[2] + splitChar + methsData[3] + splitChar + methsData[4] + splitChar + methsData[5] + RChar;//组别+检测类型+区域+方法名称+输出类型+输出名称
                                    if (groupAverages.Find(s => s == RegionName) == null)
                                    {
                                        groupAverages.Add(RegionName);
                                    }
                                }
                            }
                            InspectMethAllPointList.AddRange(groupAverages);
                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //return false;
            }
            return InspectMethAllPointList;
        }
        #region 拷贝保存
        //保存量测的Map点数据
        private bool writeChip(List<ChipInfo> chipinfo, string strFileParh)
        {
            if (chipinfo == null)
                return true;
            if (!Directory.Exists(strFileParh))
                Directory.CreateDirectory(strFileParh);
            string strFileFullName = strFileParh + "\\MeasurePoint.csv";

            try
            {
                StringBuilder str_build = new StringBuilder();
                using (StreamWriter fileWriter = new StreamWriter(strFileFullName, false, Encoding.Default))
                {
                    string mes = string.Empty;
                    mes = "WaferRow,WaferCol,Bin," + "AxisRowlocal,AxisCollocal";

                    fileWriter.WriteLine(mes);
                    foreach (ChipInfo info in chipinfo)
                    {
                        str_build = new StringBuilder();
                        str_build.Append(info.m_waferrow.ToString() + ",");
                        str_build.Append(info.m_wafercol.ToString() + ",");
                        str_build.Append(info.m_Bin.ToString() + ",");
                        str_build.Append(info.m_AxisRowlocal.ToString() + ",");
                        str_build.Append(info.m_AxisCollocal.ToString() + ",");

                        fileWriter.WriteLine(str_build.ToString());
                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                }
            }
            catch (Exception e)
            {
                //写入量测点位异常
                return false;
            }
            return true;
        }
        //加载量测的Map点数据
        private bool readChip(out List<ChipInfo> chipinfo, string strFileParh)
        {
            chipinfo = new List<ChipInfo>();
            try
            {
                string strFileFullName = strFileParh + "\\MeasurePoint.csv";
                if (File.Exists(strFileFullName))
                {
                    using (StreamReader fileRead = new StreamReader(strFileFullName, Encoding.Default))
                    {
                        string mes = string.Empty;
                        //第一行是标题
                        mes = fileRead.ReadLine();
                        while (!fileRead.EndOfStream)
                        {
                            ChipInfo Info = new ChipInfo();
                            mes = fileRead.ReadLine();
                            string[] data = mes.Split(',');
                            Info.m_waferrow = int.Parse(data[0]);
                            Info.m_wafercol = int.Parse(data[1]);
                            Info.m_Bin = data[2];
                            Info.m_AxisRowlocal = double.Parse(data[3]);
                            Info.m_AxisCollocal = double.Parse(data[4]);
                            chipinfo.Add(Info);
                        }
                        fileRead.Close();
                    }
                }
                else
                {
                    //文件不存在
                    return false;
                }
            }
            catch (Exception e)
            {
                //读入异常
                return false;
            }
            return true;
        }
        public bool Save()
        {
            try
            {
                //
                string fileSolutionPath = MeasurePlatPath;
                string fileProjectPath = MeasurePlatName;
                Measurement.InspectPlatType filePlatType = Measurement.InspectPlatType.量测;
                string fileManageFullPath = fileSolutionPath + "\\" + fileProjectPath + "\\Products\\" + filePlatType.ToString();
                if (!Directory.Exists(fileManageFullPath))
                    Directory.CreateDirectory(fileManageFullPath);
                string fileManageFullName = fileManageFullPath + "\\" + MeasurePlatParamFileName;
                XMLSerializer<Function.Measure.CMeasureManageParam>.Save(m_measureManageParam, fileManageFullName);


                for (int i = 0; i < m_measureManageParam.pListMeasureParam.Count; i++)
                {
                    if (m_measureManageParam.pListMeasureParam[i].m_MeasureMethor is Measurement.VisionInspectPlat)
                    {
                        Measurement.VisionInspectPlat obj = (Measurement.VisionInspectPlat)m_measureManageParam.pListMeasureParam[i].m_MeasureMethor;
                        if (null != obj)
                            obj.SaveParam();
                    }
                    else if (m_measureManageParam.pListMeasureParam[i].m_MeasureMethor is InspectionSystem.VisionInspectPlat)
                    {
                        InspectionSystem.VisionInspectPlat obj = (InspectionSystem.VisionInspectPlat)m_measureManageParam.pListMeasureParam[i].m_MeasureMethor;
                        if (null != obj)
                            obj.SaveParam();
                    }
                    string strAutoFocusPath = fileManageFullPath + "\\" + m_measureManageParam.pListMeasureParam[i].m_strGroupName;
                    if (m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor != null)
                    {
                        m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor.Save(strAutoFocusPath, "0");
                    }
                    //写入一组点位数据
                    string strChipFullName = fileManageFullPath + "\\" + m_measureManageParam.pListMeasureParam[i].m_strGroupName;
                    writeChip(m_measureManageParam.pListMeasureParam[i].m_listChip, strChipFullName);
                }
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.ToString());
                return false;
            }
            return true;
        }
        public bool Load()
        {
            try
            {
                //跟着配方走
                string fileSolutionPath = MeasurePlatPath;
                string fileProjectPath = MeasurePlatName;
                Measurement.InspectPlatType filePlatType = MeasurePlatType;
                string fileManageFullPath = fileSolutionPath + "\\" + fileProjectPath + "\\Products\\" + filePlatType.ToString();

                string fileManageFullName = fileManageFullPath + "\\" + MeasurePlatParamFileName;
                if (!File.Exists(fileManageFullName))
                {
                    return false;
                }
                DisposeData();
                m_measureManageParam = XMLSerializer<Function.Measure.CMeasureManageParam>.Load(fileManageFullName);
                if (null == m_measureManageParam)
                {
                    m_measureManageParam = new Function.Measure.CMeasureManageParam();
                    return false;
                }
                for (int i = 0; i < m_measureManageParam.pListMeasureParam.Count; i++)
                {
                    string strGroupName = m_measureManageParam.pListMeasureParam[i].m_strGroupName;//获取当前组
                    Function.Measure.CMeasureParam.MeasureFunctionModel functionModel = m_measureManageParam.pListMeasureParam[i].m_nEnableFunction;
                    if (functionModel == Function.Measure.CMeasureParam.MeasureFunctionModel.Measure)
                    {
                        Measurement.VisionInspectPlat obj = new Measurement.VisionInspectPlat(fileSolutionPath, fileProjectPath, Measurement.InspectPlatType.量测, strGroupName);
                        m_measureManageParam.pListMeasureParam[i].m_MeasureMethor = obj;
                    }
                    else
                    {
                        string inspectionBasePath = fileSolutionPath + "\\" + fileProjectPath + "\\" + filePlatType.ToString();
                        string inspectionProject = strGroupName;
                        InspectionSystem.VisionInspectPlat obj = new InspectionSystem.VisionInspectPlat(inspectionBasePath, inspectionProject, InspectionSystem.InspectPlatType.正检);
                        m_measureManageParam.pListMeasureParam[i].m_MeasureMethor = obj;
                    }

                    //自动对焦参数读取
                    string strAutoFocusPath = fileManageFullPath + "\\" + strGroupName;
                    MeasureAutoFocusManage mAutoFocusManage = new MeasureAutoFocusManage();
                    bool bret = mAutoFocusManage.Load(strAutoFocusPath, "0");
                    if (bret == false)
                        m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor = null;
                    else
                        m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor = mAutoFocusManage;

                    //读取一组点位数据
                    List<ChipInfo> chip = null;
                    string strChipFullName = fileManageFullPath + "\\" + m_measureManageParam.pListMeasureParam[i].m_strGroupName;
                    readChip(out chip, strChipFullName);

                    m_measureManageParam.pListMeasureParam[i].m_listChip = chip;
                }

                m_measureManageParam.pMeasureSysParam = m_measureManageParam.pMeasureSysParam;
                m_measureManageParam.pListMeasureParam = m_measureManageParam.pListMeasureParam;
            }
            catch (Exception E)
            {
                MessageBox.Show(E.ToString());
                //返回异常
                return false;
            }
            return true;
        }
        public bool DisposeData()
        {
            try
            {
                for (int i = 0; i < m_measureManageParam.pListMeasureParam.Count; i++)
                {
                    if (m_measureManageParam.pListMeasureParam[i].m_MeasureMethor != null && m_measureManageParam.pListMeasureParam[i].m_MeasureMethor is Measurement.VisionInspectPlat)
                    {
                        Measurement.VisionInspectPlat plat = m_measureManageParam.pListMeasureParam[i].m_MeasureMethor as Measurement.VisionInspectPlat;
                        plat.DisposeData();
                    }
                    if (m_measureManageParam.pListMeasureParam[i].m_MeasureMethor != null && m_measureManageParam.pListMeasureParam[i].m_MeasureMethor is InspectionSystem.VisionInspectPlat)
                    {
                        InspectionSystem.VisionInspectPlat plat = m_measureManageParam.pListMeasureParam[i].m_MeasureMethor as InspectionSystem.VisionInspectPlat;
                        plat.DisposeData();
                    }
                    if (m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor != null)
                        m_measureManageParam.pListMeasureParam[i].m_AutoFocusMethor.DisposeData();
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        #endregion

        //计算当前晶粒所在位置
        private int CalMapAxisPos(ChipInfo SelectChip, RecipeLibrary.RecipeData recipe, ref double AxisRow, ref double AxisCol, InspectDataSummary.WaferStatue waferStatue = null)
        {
            try
            {
                double ImgHeightZoomFactor = 1;
                double ImgWidthZoomFactor = 1;
                if (ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgZoom)
                {
                    ImgHeightZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeightZoomFactor;
                    ImgWidthZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidthZoomFactor;
                }
                //计算量测实际移动点位

                int Axis0OrientateWorld = (int)HW.Instance.mCard.RowAxisImageDirection * (-1);
                int Axis1OrientateWorld = (int)HW.Instance.mCard.ColumnAxisImageDirection * (-1);
                double rowOffsetWorld = (SelectChip.m_row_Image / ImgHeightZoomFactor - HW.Instance.CameraM.CameraList[0].config.ImageHeight / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate * Axis0OrientateWorld;
                double ColOffsetWorld = (SelectChip.m_col_Image / ImgWidthZoomFactor - HW.Instance.CameraM.CameraList[0].config.ImageWidth / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate * Axis1OrientateWorld;

                double ImageHeihtMM = HW.Instance.CameraM.CameraList[0].config.ImageHeightMM;
                double ImageWidthMM = HW.Instance.CameraM.CameraList[0].config.ImageWidthMM;
                //运动扫描的步距
                double RowScanStep = ImageHeihtMM - recipe.waferParam.ChipRowDis * recipe.waferParam.ChipOverLap * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                double ColScanStep = ImageWidthMM - recipe.waferParam.ChipColDis * recipe.waferParam.ChipOverLap * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                //wafer半径
                double WaferChipRadius = 25.4 * recipe.waferParam.WaferSize * recipe.waferParam.EnlargeRate / 2;
                //起点
                double RowScanStartPointWorld = 0;
                double ColumnScanStartPointWorld = 0;
                if (HW.Instance.mCard.ImageRowAxis == 0 && HW.Instance.mCard.ImageColumnAxis == 1)
                {
                    RowScanStartPointWorld = HW.Instance.mCard.CenterPointAixs0 - WaferChipRadius * (int)Axis0OrientateWorld;
                    ColumnScanStartPointWorld = HW.Instance.mCard.CenterPointAixs1 - WaferChipRadius * (int)Axis1OrientateWorld;
                }
                else
                {
                    RowScanStartPointWorld = HW.Instance.mCard.CenterPointAixs1 - WaferChipRadius * (int)Axis0OrientateWorld;
                    ColumnScanStartPointWorld = HW.Instance.mCard.CenterPointAixs0 - WaferChipRadius * (int)Axis1OrientateWorld;
                }


                if (recipe.waferParam.LargeCrystal && waferStatue.RowScanStep > 1)
                {
                    RowScanStartPointWorld = waferStatue.RowScanStartPoint;
                    ColumnScanStartPointWorld = waferStatue.ColumnScanStartPoint;
                    RowScanStep = waferStatue.RowScanStep;
                    ColScanStep = waferStatue.ColScanStep;

                }
                //实际移动的点坐标
                double AxisRowWorld = RowScanStartPointWorld + SelectChip.m_RowIndex * RowScanStep * Axis0OrientateWorld + rowOffsetWorld;
                double AxisColWorld = ColumnScanStartPointWorld + SelectChip.m_ColIndex * ColScanStep * Axis1OrientateWorld + ColOffsetWorld;

                AxisRow = AxisRowWorld;//当前晶粒的轴坐标
                AxisCol = AxisColWorld;
            }
            catch (Exception ex)
            {
                return -1;
            }
            return 0;
        }

        private int CalMapAxisPosSample(ChipInfo selectChip, RecipeLibrary.RecipeData recipe, ref double AxisRow, ref double AxisCol)
        {
            try
            {
                //计算量测实际移动点位

                int Axis0OrientateWorld = (int)HW.Instance.mCard.RowAxisImageDirection * (-1);
                int Axis1OrientateWorld = (int)HW.Instance.mCard.ColumnAxisImageDirection * (-1);
                double rowOffsetWorld = (selectChip.m_row_Image - HW.Instance.CameraM.CameraList[0].config.ImageHeight / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate * Axis0OrientateWorld;
                double ColOffsetWorld = (selectChip.m_col_Image - HW.Instance.CameraM.CameraList[0].config.ImageWidth / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate * Axis1OrientateWorld;

                double ImageHeihtMM = HW.Instance.CameraM.CameraList[0].config.ImageHeightMM;
                double ImageWidthMM = HW.Instance.CameraM.CameraList[0].config.ImageWidthMM;
                //运动扫描的步距
                double RowScanStep = ImageHeihtMM - recipe.waferParam.ChipRowDis * recipe.waferParam.ChipOverLap * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                double ColScanStep = ImageWidthMM - recipe.waferParam.ChipColDis * recipe.waferParam.ChipOverLap * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                //wafer半径
                double WaferChipRadius = 25.4 * recipe.waferParam.WaferSize * recipe.waferParam.EnlargeRate / 2;
                //起点
                double RowScanStartPointWorld = 0;
                double ColumnScanStartPointWorld = 0;
                if (HW.Instance.mCard.ImageRowAxis == 0 && HW.Instance.mCard.ImageColumnAxis == 1)
                {
                    RowScanStartPointWorld = HW.Instance.mCard.CenterPointAixs0 - WaferChipRadius * (int)Axis0OrientateWorld;
                    ColumnScanStartPointWorld = HW.Instance.mCard.CenterPointAixs1 - WaferChipRadius * (int)Axis1OrientateWorld;
                }
                else
                {
                    RowScanStartPointWorld = HW.Instance.mCard.CenterPointAixs1 - WaferChipRadius * (int)Axis0OrientateWorld;
                    ColumnScanStartPointWorld = HW.Instance.mCard.CenterPointAixs0 - WaferChipRadius * (int)Axis1OrientateWorld;
                }


                double Row = selectChip.m_AxisRowlocal - (selectChip.m_row_Image - HW.Instance.CameraM.CameraList[0].config.ImageHeight / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                double Col = selectChip.m_AxisCollocal - (selectChip.m_col_Image - HW.Instance.CameraM.CameraList[0].config.ImageWidth / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                //实际移动的点坐标
                double AxisRowWorld = Row + rowOffsetWorld;
                double AxisColWorld = Col + ColOffsetWorld;

                AxisRow = AxisRowWorld;//当前晶粒的轴坐标
                AxisCol = AxisColWorld;
            }
            catch (Exception ex)
            {
                return -1;
            }
            return 0;
        }
    }
    public class Cscreenshot
    {
        public Cscreenshot() { }
        public HObject screenImg;
        public int imgIndex = 0;
        public string screenShotImgSaveName;
        public List<screenShotParam> screenShotParams = new List<screenShotParam>();

        public void ClearData()
        {
            try
            {
                if (screenImg != null)
                    screenImg.Dispose();
                foreach (screenShotParam item in screenShotParams)
                {
                    if (item != null)
                    {
                        if (item.region != null)
                        {
                            item.region.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
    public class screenShotParam
    {
        public string InspectItemName = "";
        public string InspectRegionName = "";
        [XmlIgnore]
        public HObject region;
        public string InspectMethor = "";//方法名称
        public string DataMethorName = ScreenMethorType.D.ToString() + "1";//输出方法类型名称
        public List<string> InspectDatas = new List<string>();//显示数据
        public double Row = 0;
        public double Col = 0;
    }
    public enum ScreenMethorType
    {
        C3P,//圆
        D,//宽度/倒角
        L,//长度
    }
}
