/**********************************************

      类 名 称:CombianImage
      命名空间:D_COW.Function
      创建时间:2021/7/6 13:06:47
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/


using DataStructure;
using DataStructureBase;
using OrderNS;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;
using InspectDataSummary;
using RecipeLibrary;

namespace D_AOISystem
{
    public class CombianImage
    {
        //更新map的委托_正检
        public Func<List<ChipInfo>, FormMapShowType, Bitmap> UpdateWaferMapAction;
        //更新map的委托_合档和点测 0_点测，1_合档
        //public Func<WaferMap, int, Bitmap> UpdateWaferProdeCombineMapAction;


        public static List<ChipInfo> WaferChipinfoArrayFont = new List<ChipInfo>();
        public static List<ChipInfo> WaferChipinfoArrayBack = new List<ChipInfo>();
   
        public Action<WaferStatue> A_AddInspectedWafer;

        CombianImageNew combianImageNew = new CombianImageNew();
     

        public void CombianSort(bool useGapdis,List<List<ChipInfo>> UnSortFinshChipInfoList, out List<ChipInfo> SortFinshChipInfoList, int rowDis, int colDis, double enLarge, double pixelRate, int scale = 20,int gapDis=2)//间距用图像坐标表示
        {
            List<ChipInfo> Wafer = new List<ChipInfo>();
            SortFinshChipInfoList = new List<ChipInfo>();
            foreach (List<ChipInfo> item1 in UnSortFinshChipInfoList)
            {
                foreach (ChipInfo item2 in item1)
                {
                    if (item2 == null)
                        continue;
                    Wafer.Add(item2);
                    item2.m_IsSortOK = false;
                }
            }

            List<ChipInfoBase> waferBase = new List<ChipInfoBase>(Wafer);
            List<ChipInfoBase> SortFinshChipBase;
            if (!useGapdis)
            {
                SortFinshChipBase = CombianImageD.SOrderAll(waferBase, rowDis, colDis, enLarge, pixelRate, scale);
            }
            else
            {
                SortFinshChipBase = CombianImageD.SOrderAllD(waferBase, rowDis, colDis, enLarge, pixelRate, scale, gapDis);
            }


         
            SortFinshChipInfoList.Clear();
            foreach (ChipInfoBase item in SortFinshChipBase)
            {
                SortFinshChipInfoList.Add(item as ChipInfo);
            }
            SortFinshChipBase.Clear();
            Wafer.Clear();
            waferBase.Clear();
        }
        public void CombianSort(List<ChipInfo> UnSortFindshChipInfos, out List<ChipInfo> SortFinshChipInfos, int rowDis, int colDis, double enLarge, double pixelRate, int scale = 10)
        {
            SortFinshChipInfos = new List<ChipInfo>();
            try
            {


                List<ChipInfoBase> waferBase = new List<ChipInfoBase>(UnSortFindshChipInfos);

                CombianImageNew combianImageNew1 = new CombianImageNew();

                List<ChipInfoBase> SortFinshChipBase = combianImageNew1.SOrderAll(waferBase, rowDis, colDis, enLarge, pixelRate, scale);
                foreach (var item in SortFinshChipBase)
                {
                    SortFinshChipInfos.Add(item as ChipInfo);
                }
                return;
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                return;
            }



        }
        public void FindCenterRC(List<ChipInfo> chipInfos, out ChipInfo centerChip)
        {
            centerChip = null;
            try
            {
                if (chipInfos != null && chipInfos.Count > 0)
                {
                    //直接计算每个组别的中点，然后使用中点来计算中点对应的行和列。
                    int m_wafer_max_row = chipInfos.Select(s => s.m_waferrow).Max();
                    int m_wafer_max_col = chipInfos.Select(s => s.m_wafercol).Max();
                    int m_wafer_min_row = chipInfos.Select(s => s.m_waferrow).Min();
                    int m_wafer_min_col = chipInfos.Select(s => s.m_wafercol).Min();
                    //originIndex.X = -m_wafer_min_x;
                    //originIndex.Y = -m_wafer_min_y;
                    int Width = m_wafer_max_col - m_wafer_min_col + 1;
                    int Height = m_wafer_max_row - m_wafer_min_row + 1;
                    //获取该组中点的晶粒信息
                    int CenterRow = m_wafer_min_row + (int)(Height / 2);//排序后的
                    int CenterCol = m_wafer_min_col + (int)(Width / 2);
                    ChipInfo centerChipInfo = null;
                    bool isFindCenterChip = false;
                    for (int i = CenterRow; i < m_wafer_max_row; i++)
                    {
                        for (int j = CenterCol; j < m_wafer_max_col; i++)
                        {
                            ChipInfo Chip = chipInfos.Find(s => (s.m_waferrow == i && s.m_wafercol == j));
                            if (Chip != null)
                            {
                                isFindCenterChip = true;//找到中点
                                centerChipInfo = Chip;
                                break;
                            }
                        }
                        if (isFindCenterChip == true)//已经找到中点,直接跳出循环
                        {
                            break;
                        }
                    }

                    if (isFindCenterChip == false)//没有找到中点，向上循环
                    {
                        for (int i = CenterRow; i > m_wafer_min_row; i--)
                        {
                            for (int j = CenterCol; j > m_wafer_min_col; i--)
                            {
                                ChipInfo Chip = chipInfos.Find(s => (s.m_waferrow == i && s.m_wafercol == j));
                                if (Chip != null)
                                {
                                    isFindCenterChip = true;//找到中点
                                    centerChipInfo = Chip;
                                    break;
                                }
                            }
                            if (isFindCenterChip == true)//已经找到中点,直接跳出循环
                            {
                                break;
                            }
                        }
                    }


                    if (isFindCenterChip == true)
                    {
                        centerChip = centerChipInfo.Clone();
                    }
                    else
                    {
                        //liCenterChips.Add(chipInfos[0]);
                        centerChip = null;
                    }
                }

            }
            catch (Exception ex)
            {
                //查找中点异常
            }
        }
        public void Check()
        {
            //return;
            combianImageNew.Check();
        }

        /// <summary>
        /// 合档
        /// </summary>
        /// <param name="waferid"></param>
        /// <param name="waferStatue"></param>
        /// <returns></returns>
        public bool CombainFile(string waferid, WaferStatue waferStatue)
        {
            double InspectAllNum = 0;
            double InspectNGNum = 0;
            double InspectOKNum = 0;
            RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", waferStatue.RecipeName);

            try
            {
              
               
                if (recipeTemp.recipeBasic.RecipeModelName == string.Empty)
                {
                    Log.Error("未设置参数模板,无法合档生成数据");
                    waferStatue.Status = enWaferState.NG.ToString();
                    waferStatue.resultDispInfo.YeildState = false;
                    waferStatue.resultDispInfo.JudgeMes += "未设置参数模板-无法合档生成数据";
                    if (A_AddInspectedWafer != null)
                    {
                        A_AddInspectedWafer(waferStatue);
                    }
                    if (recipeTemp.recipeBasic.EnableReview)
                    {
                        WaferStatue.m_metux_review.Set();
                    }
                    return false;
                }
                waferStatue.RecipeDir = HW.Instance.RecipeParam.RecipeParamPath + "\\" + waferStatue.RecipeName + "\\Solutions\\";
                waferStatue.RecipeParamModelFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\RecipeParamModel\\" + recipeTemp.recipeBasic.RecipeModelName + "\\";//赋值配方模板文件位置
                waferStatue.RecipeParamModelName = recipeTemp.recipeBasic.RecipeModelName;
                waferStatue.BaseCryNum = recipeTemp.recipeBasic.BaseCryNum;

                if (recipeTemp.recipeBasic.ReportYeildControlFollowRecipe)
                {
                    waferStatue.ReportYeildControlFollowRecipe = recipeTemp.recipeBasic.ReportYeildControlFollowRecipe;
                    waferStatue.reportYeildControlMes = recipeTemp.reportYeildControlMes;
                }

                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                string mes = "";
                if (!PublicFuctionMeth.UpLoadDataFileParam.Load(waferStatue.RecipeParamModelFilePath,out upLoadDataFileParam,out mes))
                {

                    Log.Error("合档时生成相关参数失败,请检查参数模板是否错误:" + mes);
                    waferStatue.Status = enWaferState.NG.ToString();
                    waferStatue.resultDispInfo.YeildState = false;
                    waferStatue.resultDispInfo.JudgeMes += "合档时生成相关参数失败-请检查参数模板是否错误";
                    if (A_AddInspectedWafer != null)
                    {
                        A_AddInspectedWafer(waferStatue);
                    }
                    if (recipeTemp.recipeBasic.EnableReview)
                    {
                        WaferStatue.m_metux_review.Set();
                    }
                    return false;
                }
                //判断是否为抽检模式
                if (upLoadDataFileParam.IsUseSpotCheck == true)
                {
                    #region 抽检方式
                    List<ChipInfo> list_oriChip;
                    MapFileOperator.ReadChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, recipeTemp.RecipeName, out list_oriChip);
                    List<List<PublicFuctionMeth.StPoint>> spotChecks = new List<List<PublicFuctionMeth.StPoint>>();
                    List<ChipInfo> spotCheckChipInfo = new List<ChipInfo>();

                    PublicFuctionMeth.CSpotCheckOp.CalSpotCheckRowCol(upLoadDataFileParam.SpotCheckLoca, out spotChecks);
                    string rsDir = HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferid + "\\Front\\";
                    string[] stfiles = Directory.GetFiles(rsDir, "*.csv");
                    //获取原始档案的拍照行列，然后再计算拍照行列的MAP行列中心位置，然后计算当前的行列中心位置，然后加上偏移量，把当前计算行列中心移动到对应拍照行列中心的位置                   
                    //使用文件夹名字查找拍照行列更快，但需要解析文件夹名字。
                    foreach (var item in stfiles)
                    {
                        List<ChipInfo> imageRst = ResultCsv.ReadCSV(item);
                        spotCheckChipInfo.AddRange(imageRst);
                    }
                    List<List<ChipInfo>> SpotChipInfosGroup = new List<List<ChipInfo>>();
                    //先把数据进行分组，每个拍照行列的数据都进行保存
                    foreach (List<PublicFuctionMeth.StPoint> item in spotChecks)
                    {
                        List<ChipInfo> chipInfosGrout = new List<ChipInfo>();
                        foreach (PublicFuctionMeth.StPoint point in item)
                        {
                            List<ChipInfo> chipInfos = spotCheckChipInfo.FindAll(s => (s.m_RowIndex == point.Row && s.m_ColIndex == point.Col));
                            chipInfosGrout.AddRange(chipInfos);
                            //List<ChipInfo> chipOriInfo = list_oriChip.FindAll(s => (s.m_RowIndex == point.Row && s.m_ColIndex == point.Col));
                            //OriChipInfoGroup.Add(chipOriInfo);
                        }
                        SpotChipInfosGroup.Add(chipInfosGrout);
                    }
                    List<List<ChipInfo>> SortChipsList = new List<List<ChipInfo>>();
                    //把晶粒移动到原始档案中
                    foreach (List<ChipInfo> item in SpotChipInfosGroup)
                    {
                        if (item.Count > 0)//存在检测数据，
                        {
                            List<ChipInfo> chipInfos = new List<ChipInfo>();
                            CombianSort(item, out chipInfos, recipeTemp.waferParam.ChipRowDis, recipeTemp.waferParam.ChipColDis, recipeTemp.waferParam.EnlargeRate, HW.Instance.CameraM.CameraList[0].config.PixelRate);

                            if (chipInfos != null && chipInfos.Count > 0)//排序后存在检测数据
                            {
                                ChipInfo centerChipInfo = null;
                                FindCenterRC(chipInfos, out centerChipInfo);

                                List<ChipInfo> chipOriInfo = list_oriChip.FindAll(s => (s.m_RowIndex == chipInfos[0].m_RowIndex && s.m_ColIndex == chipInfos[0].m_ColIndex));
                                if (chipOriInfo != null && chipOriInfo.Count > 0)
                                {
                                    ChipInfo centerOriChip = null;
                                    FindCenterRC(chipOriInfo, out centerOriChip);
                                    //计算两个中点的行列差把行列值移动到中点处
                                    int RowDif = centerOriChip.m_waferrow - centerChipInfo.m_waferrow;
                                    int ColDif = centerOriChip.m_wafercol - centerChipInfo.m_wafercol;
                                    for (int i = 0; i < chipInfos.Count; i++)
                                    {
                                        chipInfos[i].m_waferrow = chipInfos[i].m_waferrow + RowDif;
                                        chipInfos[i].m_wafercol = chipInfos[i].m_wafercol + ColDif;
                                    }
                                    SortChipsList.Add(chipInfos);
                                }

                            }
                        }
                    }
                    waferStatue.m_stfinshChipInfo.list_FontChipInfo = new List<ChipInfo>();
                    //生成Map图
                    foreach (List<ChipInfo> chips in SortChipsList)
                    {
                        foreach (ChipInfo item in chips)
                        {
                            if (item != null)
                            {
                                //要不要判断是否存在同行同列的？如果没一颗晶粒都查找一遍,就太耗时
                                waferStatue.m_stfinshChipInfo.list_FontChipInfo.Add(item);
                            }
                        }
                    }
                    #endregion
                }
                else
                {
                    List<List<ChipInfo>> UnSortFinshChipInfoListFont = new List<List<ChipInfo>>();
                    #region 获取正背检测的检测文件
                    string rstDir;
                    string[] files;
                    switch (waferStatue.inspectMode)
                    {
                        case 1:
                            //1,获取所有单张结果，获取结果的保存文件夹,正检
                            UnSortFinshChipInfoListFont = new List<List<ChipInfo>>();
                            rstDir = HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferid + "\\Front\\";
                            if (!Directory.Exists(rstDir))//!Directory.Exists(rstDir)
                            {
                                Log.Error("未找到检测结果文件夹-请检测定位模板与拍摄焦距是否正常");
                                waferStatue.Status = enWaferState.NG.ToString();
                                waferStatue.resultDispInfo.YeildState = false;
                                waferStatue.resultDispInfo.JudgeMes += "未收集到检测结果-请查看配方是否正确-并查看原图数据";
                                if (A_AddInspectedWafer != null)
                                {
                                    A_AddInspectedWafer(waferStatue);
                                }
                                if (recipeTemp.recipeBasic.EnableReview)
                                {
                                    WaferStatue.m_metux_review.Set();
                                }
                                return false;
                            }
                            files = Directory.GetFiles(rstDir, "*.csv");
                            foreach (var item in files)
                            {
                                List<ChipInfo> imageRst = ResultCsv.ReadCSV(item);
                                UnSortFinshChipInfoListFont.Add(imageRst);
                            }
                            break;
                        default:
                            break;
                    }
                    #endregion
                    #region 正检排序
                    if (UnSortFinshChipInfoListFont.Count > 0)
                    {
                        CombianSort(recipeTemp.waferParam.AllowGapDis, UnSortFinshChipInfoListFont, out waferStatue.m_stfinshChipInfo.list_FontChipInfo, recipeTemp.waferParam.ChipRowDis, recipeTemp.waferParam.ChipColDis, recipeTemp.waferParam.EnlargeRate, HW.Instance.CameraM.CameraList[0].config.PixelRate, recipeTemp.waferParam.Scale, recipeTemp.waferParam.GapDis);
                        foreach (List<ChipInfo> item in UnSortFinshChipInfoListFont)
                        {
                            item.Clear();
                        }

                        UnSortFinshChipInfoListFont.Clear();
                    }

                    #endregion
                    #region 正检数目统计
                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                    {
                        PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_FontChipInfo, out InspectAllNum, out InspectNGNum, out InspectOKNum);

                        foreach (ChipInfo item in waferStatue.m_stfinshChipInfo.list_FontChipInfo)
                        {
                            ChipInfo fontChip = item.Clone();
                            fontChip.m_Bin = item.FontBin;
                            fontChip.NGRegionColor = item.FontNGRegionColor;
                            fontChip.WaferErrorLoca = item.FontWaferErrorLoca;


                            waferStatue.m_stfinshChipInfo.list_OriFontChipInfo.Add(fontChip);

                            ChipInfo backChip = item.Clone();
                            backChip.m_Bin = item.BackBin;
                            backChip.NGRegionColor = item.BackNGRegionColor;
                            backChip.WaferErrorLoca = item.BackWaferErrorLoca;
                            waferStatue.m_stfinshChipInfo.list_OriBackChipInfo.Add(backChip);
                        }
                    }
                    #endregion
                    #region 圆饼图显示，，正检过程不显示
                    ////3，生成圆饼图
                    //if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                    //{
                    //    WaferMap waferMap = new WaferMapOp().UpdateWaterMap(waferStatue.m_stfinshChipInfo.list_FontChipInfo);
                    //    SortFinshChipInfoListFont.Clear();
                    //    if (UpdateWaferMapAction != null)
                    //    {
                    //        Bitmap bitmap = UpdateWaferMapAction(waferMap, FormMapShowType.最终结果);//正检圆饼图显示
                    //        bitmap.Dispose();
                    //    }
                    //}
                    //if (waferStatue.m_stfinshChipInfo.list_OriFontChipInfo.Count > 0)
                    //{
                    //    WaferMap waferMap = new WaferMapOp().UpdateWaterMap(waferStatue.m_stfinshChipInfo.list_OriFontChipInfo);
                    //    if (UpdateWaferMapAction != null)
                    //    {
                    //        Bitmap bitmap = UpdateWaferMapAction(waferMap, FormMapShowType.正面);//正检圆饼图显示
                    //        bitmap.Dispose();
                    //    }
                    //}
                    //if (waferStatue.m_stfinshChipInfo.list_OriBackChipInfo.Count > 0)
                    //{
                    //    WaferMap waferMap = new WaferMapOp().UpdateWaterMap(waferStatue.m_stfinshChipInfo.list_OriBackChipInfo);
                    //    if (UpdateWaferMapAction != null)
                    //    {
                    //        Bitmap bitmap = UpdateWaferMapAction(waferMap, FormMapShowType.背面);//正检圆饼图显示
                    //        bitmap.Dispose();
                    //    }
                    //}
                    #endregion

                }

            
                waferStatue.waferSpotCheck = upLoadDataFileParam.IsUseSpotCheck;
                //已经生成MAP数据
                waferStatue.IsGenMapFinish = true;
                waferStatue.IsDealFinish = true;//已经进行合档,用于量测获取合档数据
                //当前片为量测片,进行阻塞,等待量测完成
                if (waferStatue.IsAlign == true)
                {
                    if (WaferStatue.m_metux.WaitOne(60000 * 10))//等待合档完成
                    {
                        Log.Info("量测完成");
                    }
                    else
                    {
                        Log.Info("量测未完成,超时退出,进行数据上抛操作");
                    }
                }
                string filePath = HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\WaferData.xml";
                XMLSerializer<WaferStatue>.Save(waferStatue, filePath);

                //不能走异步保存，存在信息差
                //写入正检AOI文件
                if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null)
                {
                    PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_FontChipInfo, HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontChipInfo.csv");
                }
                //if (waferStatue.m_stfinshChipInfo.list_OriFontChipInfo != null)
                //{
                //    PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_OriFontChipInfo, HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriFontChipInfo.csv");
                //}
                //if (waferStatue.m_stfinshChipInfo.list_OriBackChipInfo != null)
                //{
                //    PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_OriBackChipInfo, HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriBackChipInfo.csv");
                //}

                if (recipeTemp.recipeBasic.EnableReview)
                {
                    ReviewShotProcess(waferStatue.m_stfinshChipInfo.list_FontChipInfo, waferStatue, recipeTemp, out mes);
                }

                #region 显示完成料片
                //6，结果判断
                waferStatue.Status = enWaferState.OK.ToString();
                if (A_AddInspectedWafer != null)
                {
                    A_AddInspectedWafer(waferStatue);
                }

                #region 发送至离线统计程序
                List<TcpNetClientMessage> clients = HW.Instance.TcpServerOutLineResult.clients;
                foreach (TcpNetClientMessage item in clients)
                {
                    var Connectclients = HW.Instance.TcpServerOutLineResult.itcpServer.ClientSocketList;
                    var clientFind = Connectclients.Find(s => s.Ip == item.ClientIP);
                    string isAlign = "0";
                    if (waferStatue.IsAlign)
                    {
                        isAlign = "1";
                    }
                    HW.Instance.TcpServerOutLineResult.itcpServer.SendData(clientFind, "WaferFinish&" + waferStatue.CassetID + "|" + waferStatue.LayerNo + "|" + waferStatue.WaferID + "|OK|" + isAlign + "|" + waferStatue.CassertteNo + "|" + "100" + "|" + waferStatue.WaferStation + "$", Encoding.Default);
                }
                #endregion
                waferStatue.ClearChipInfoData();
              
                return true;
                #endregion

            }
            catch (Exception ex)
            {
                waferStatue.Status = enWaferState.NG.ToString();
                waferStatue.resultDispInfo.YeildState = false;
                waferStatue.resultDispInfo.JudgeMes += "统合检测结果生成map异常";
                if (A_AddInspectedWafer != null)
                {
                    A_AddInspectedWafer(waferStatue);
                }
                Log.Exception(ex);
                if (recipeTemp.recipeBasic.EnableReview)
                {
                    WaferStatue.m_metux_review.Set();
                }
                return false;
            }
        }

        /// <summary>
        /// 更新Map图操作，以及缓存正检数据
        /// </summary>
        /// <param name="waferid"></param>
        /// <param name="waferStatue"></param>
        /// <returns></returns>
        public bool UpdataWaferData(string waferid, WaferStatue waferStatue)
        {
            double InspectFAllNum = 0;
            double InspectFNGNum = 0;
            double InspectFOKNum = 0;
            #region 获取正背检测的检测文件
            List<List<ChipInfo>> UnSortFinshChipInfoListFont = new List<List<ChipInfo>> ();

            string rstDir;
            string[] files;
            switch (waferStatue.inspectMode)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                    //1,获取所有单张结果，获取结果的保存文件夹,正检
                    UnSortFinshChipInfoListFont = new List<List<ChipInfo>> ();
                    rstDir = HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferid + "\\Front\\";
                    if (!Directory.Exists(rstDir))
                    {
                        Log.Error("未找到检测结果文件夹，请检测定位模板与拍摄焦距是否正常");
                        return false;
                    }
                    files = Directory.GetFiles (rstDir, "*.csv");
                    foreach (var item in files)
                    {
                        List<ChipInfo> imageRst = ResultCsv.ReadCSV (item);
                        UnSortFinshChipInfoListFont.Add (imageRst);
                    }
                    break;
                default:
                    break;
            }
            #endregion
            RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", waferStatue.RecipeName);
            #region 正检排序
            List<ChipInfo> SortFinshChipInfoListFont = new List<ChipInfo> ();
            if (UnSortFinshChipInfoListFont.Count > 0)
            {
                CombianSort (recipeTemp.waferParam.AllowGapDis,UnSortFinshChipInfoListFont, out waferStatue.m_stfinshChipInfo.list_FontChipInfo, RecipeData.Instance.waferParam.ChipRowDis, RecipeData.Instance.waferParam.ChipColDis, RecipeData.Instance.waferParam.EnlargeRate, HW.Instance.CameraM.CameraList[0].config.PixelRate, recipeTemp.waferParam.Scale, recipeTemp.waferParam.GapDis);
                UnSortFinshChipInfoListFont.Clear ();
            }
            #endregion

            WaferChipinfoArrayFont = new List<ChipInfo>();

            #region 正检数目统计
            if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
            {
                PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_FontChipInfo, out InspectFAllNum, out InspectFNGNum, out InspectFOKNum);
            }
            foreach (ChipInfo item in WaferChipinfoArrayFont)
            {
                item.DisposeData();
            }
            WaferChipinfoArrayFont.Clear();
            foreach (ChipInfo item in waferStatue.m_stfinshChipInfo.list_FontChipInfo)
            {
                WaferChipinfoArrayFont.Add(item.Clone());
            }
            #endregion

            #region 正检圆饼图生成
            //3，生成圆饼图
            if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
            {
                SortFinshChipInfoListFont.Clear();
                if (UpdateWaferMapAction != null)
                {
                    Bitmap bitmap = UpdateWaferMapAction(WaferChipinfoArrayFont, FormMapShowType.最终结果);//圆饼图显示
                    if (bitmap!=null)
                    {
                        string savePath = HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferid + "\\" + waferid + ".bmp";

                        try
                        {
                            bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Bmp);
                            bitmap.Dispose();
                        }
                        catch (Exception ex)
                        {
                            Log.Exception(ex);
                            bitmap.Dispose();
                        }
                    }
                    else
                    {
                        Log.Error("生成Map图片失败");
                    }
                }
            }
            foreach (ChipInfo item in waferStatue.m_stfinshChipInfo.list_FontChipInfo)
            {
                ChipInfo fontChip = item.Clone();
                fontChip.m_Bin = item.FontBin;
                fontChip.NGRegionColor = item.FontNGRegionColor;
                waferStatue.m_stfinshChipInfo.list_OriFontChipInfo.Add(fontChip);

                ChipInfo backChip = item.Clone();
                backChip.m_Bin = item.BackBin;
                backChip.NGRegionColor = item.BackNGRegionColor;
                waferStatue.m_stfinshChipInfo.list_OriBackChipInfo.Add(backChip);
            }
            if (waferStatue.m_stfinshChipInfo.list_OriFontChipInfo.Count > 0)
            {
                if (UpdateWaferMapAction != null)
                {
                    Bitmap bitmap = UpdateWaferMapAction(waferStatue.m_stfinshChipInfo.list_OriFontChipInfo, FormMapShowType.正面);//正检圆饼图显示
                    if (bitmap!=null)
                    {
                        bitmap.Dispose();
                    }
                  
                }
            }
            if (waferStatue.m_stfinshChipInfo.list_OriBackChipInfo.Count > 0)
            {
                if (UpdateWaferMapAction != null)
                {
                    Bitmap bitmap = UpdateWaferMapAction(waferStatue.m_stfinshChipInfo.list_OriBackChipInfo, FormMapShowType.背面);//正检圆饼图显示
                    if (bitmap!=null)
                    {
                        bitmap.Dispose();
                    }
                  
                }
            }
            if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null)
            {
                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_FontChipInfo, HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontChipInfo.csv");
            }

            #region 更新原始Map
            string strOriFileFullPath = HW.Instance.RecipeParam.RecipeParamPath + "\\" + waferStatue.RecipeName + "\\Products\\Ori-Map\\Ori-MapData.csv";
            if (File.Exists(strOriFileFullPath))
            {
                if (DialogResult.Yes == MessageBox.Show(waferStatue.RecipeName + "::项目中已经存在Map档,是否更新", "提示", MessageBoxButtons.YesNo))
                {
                    //修改默认bin值和颜色
                    MapFileOperator.ModifyChipData(waferStatue.m_stfinshChipInfo.list_FontChipInfo, "1", 1, out waferStatue.m_stfinshChipInfo.list_OriChipInfo);
                    MapFileOperator.WriteChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, waferStatue.RecipeName, waferStatue.m_stfinshChipInfo.list_OriChipInfo);
                    PublicFuctionMeth.ChipInfoModify.WriteMeasureChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, waferStatue.RecipeName, waferStatue.m_stfinshChipInfo.list_OriChipInfo);
                    Log.Info("配方::" + waferStatue.RecipeName + "原始档更新成功");
                }
            }
            else
            {
                //修改默认bin值和颜色
                MapFileOperator.ModifyChipData(waferStatue.m_stfinshChipInfo.list_FontChipInfo, "1", 1, out waferStatue.m_stfinshChipInfo.list_OriChipInfo);
                MapFileOperator.WriteChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, waferStatue.RecipeName, waferStatue.m_stfinshChipInfo.list_OriChipInfo);
                PublicFuctionMeth.ChipInfoModify.WriteMeasureChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, waferStatue.RecipeName, waferStatue.m_stfinshChipInfo.list_OriChipInfo);
                Log.Info("配方::" + waferStatue.RecipeName + "原始档更新成功");
            }
            #endregion
            if (DialogResult.Yes == MessageBox.Show(waferStatue.RecipeName + "::是否进行差异建立？？", "提示", MessageBoxButtons.YesNo))
            {

                System.Threading.Thread myth;
                myth = new System.Threading.Thread(new System.Threading.ThreadStart(new Action(() =>
                {
                    InspectionSystem.VisionInspectPlat inspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, InspectionSystem.InspectPlatType.正检);
                    string mes;
                    if (!inspectPlat.IsInitFinish(out mes))
                    {
                        MessageBox.Show("初始化失败:" + mes.ToString());
                    }
                    InspectionSystem.FormGoldenDie form = new InspectionSystem.FormGoldenDie(inspectPlat, waferStatue.m_stfinshChipInfo.list_FontChipInfo);
                    form.ShowDialog();
                })));
                myth.SetApartmentState(System.Threading.ApartmentState.STA);
                myth.Start();
            }
            #endregion
            if (recipeTemp.recipeBasic.EnableReview)
            {
                ReviewShotProcess(waferStatue.m_stfinshChipInfo.list_FontChipInfo, waferStatue, recipeTemp, out string mes);
            }
            waferStatue.Status = enWaferState.OK.ToString();
          
            if (A_AddInspectedWafer != null)
            {
                A_AddInspectedWafer(waferStatue);
            }
            return true;
        }
        
        public void ReviewShotProcess(List<ChipInfo> Chips,WaferStatue waferStatue, RecipeData recipeTemp,out string mes)
        {
            mes = "";
            if (SubInspectStation.SubStationHelper.Instance.GetStation(recipeTemp.recipeBasic.ReviewStationIndex, out SubInspectStation.Station.Station station))
            {
                if (station is SubInspectStation.Service.IReviewService)
                {
                    SubInspectStation.Service.IReviewService reviewService = station as SubInspectStation.Service.IReviewService;
                    SubInspectStation.Param.WorkerParam workerParam = station.LoadWorkParam(HW.Instance.RecipeParam.RecipeParamPath, RecipeData.Instance.RecipeName);
                    if (workerParam != null && workerParam is SubInspectStation.Param.ReviewWorkerParam)
                    {
                        SubInspectStation.Models.RunProcessData runProcessData = new SubInspectStation.Models.RunProcessData();
                        runProcessData.WaferID = waferStatue.WaferID;
                        runProcessData.DataBaseDir = HW.Instance.systemParam.ResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID;
                        reviewService.Run(Chips, waferStatue, (SubInspectStation.Param.ReviewWorkerParam)workerParam, runProcessData, out mes);
                    }
                 
                }
            }

            WaferStatue.m_metux_review.Set();
        }

    }
}
