/**********************************************

      类 名 称:AutoRotateCorrect
      命名空间:D_COW.Function
      创建时间:2021/5/4 16:16:32
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HalconDotNet;
using System.Diagnostics;
using System.ComponentModel;
using RecipeLibrary;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

namespace D_AOISystem
{

    [Serializable]
    public class oderChip
    {
        public double row = -1;
        public double column = -1;

        public int rowIndex = -1;
        public int colIndex = -1;


    }
    /// <summary>
    /// 自动转正
    /// </summary>
    public class AutoRotateCorrect
    {
    
        public string RecipeName = "";

        public InspectionSystem.VisionInspectPlat VisionInspectPlat;


        public delegate void ShowImage(HObject img);

        public event ShowImage E_ShowImage;
        public event ShowImage E_ShowRegion;

        //当前片转正的状态
        public bool m_isOK = false;
        //当前片的转正后的轴角度
        public double m_Axis3AngleAferRotate = 0;

        #region 分选超大晶体找切割道十字线参数
        static public double AxisMoveRow = 0;
        static public double AxisMoveCol = 0;
        #endregion

        public AutoRotateCorrect(string recipeName, ShowImage showImage,ShowImage showRegion)
        {
            RecipeName = recipeName;
            E_ShowImage += showImage;
            E_ShowRegion += showRegion;
            VisionInspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, recipeName, InspectionSystem.InspectPlatType.正检);

            string mes;
            if (!VisionInspectPlat.IsInitFinish(out mes))
            {
                System.Windows.Forms.MessageBox.Show(mes);
            }
         
        }

        public void UpdateInspectPlat(string recipeName)
        {
            if (VisionInspectPlat!=null)
            {
                VisionInspectPlat.DisposeData();
            }

            VisionInspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, recipeName, InspectionSystem.InspectPlatType.正检);
        }
        /// <summary>
        //计算旋转角度比
        /// </summary>
        /// <param name="DegreeRate"></param>
        /// <returns></returns>
        public bool calcuDegreeRate(out double DegreeRate)
        {
            DegreeRate = 0;

            bool result = false;
            List<HObject> imgs = new List<HObject>();
            HObject img = new HObject();
            CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();
            int num = 0;
            double angle1 = 0;
            double angle2 = 0;
            //if (!HW.Instance.lightConfig.ResSeq())
            //{
            //    Log.Info("光控重置失败");
            //}
            m_isOK = false;//每次转正时复位转正状态
            Stopwatch stopw = new Stopwatch();
            Thread.Sleep(100);
            while (num < 2)
            {
                num++;
                imgs = new List<HObject>();
                //2，触发相机拍照
                //触发拍照
                //HW.Instance.lightConfig.ResSeq();
                Thread.Sleep(50);
                HW.Instance.mCard.TriggerCamera(HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检), HW.Instance.lightConfig.GetLightType(OPTC.LightGroupType.正检));

                Thread.Sleep(100);

                //3，取得图片，放入算法，得到角度
                for (int i = 0; i < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                {
                    stopw.Restart();
                    while (true)
                    {
                        string errMst = string.Empty;
                        if (Common.ImageDataOperator.GenDataCenterImage(HW.Instance.lightConfig.GetLightType(OPTC.LightGroupType.正检)[i],out img, ref errMst))
                        {
                            imgs.Add(img);
                            stopw.Restart();
                            break;
                        }
                        else
                        {
                            Log.Error("角度计算图" + (i + 1) + "获取时间:" + stopw.ElapsedMilliseconds + "异常信息::" + errMst);
                            if (stopw.ElapsedMilliseconds > 5000)
                            {
                                return false;
                            }
                        }
                        Thread.Sleep(100);
                    }

                }
                if (imgs.Count != HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检) || imgs.Count == 0)
                {
                    return false;
                }
                InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
                VisionInspectPlat.StartMatchOnly(imgs, out matchResult, "All", -15, 30, 100, 0.65);

                if (E_ShowImage != null)
                {
                    int index;
                    if (VisionInspectPlat.GetMatchModelImageIndex(out index))
                    {
                        E_ShowImage(imgs[index]);
                    }

                }
           

                //foreach (InspectionSystem.VisionInspectItem item in VisionInspectPlat.InspectItems)
                //{
                //    if (item.inspectItemParam.UseToMatch)
                //    {
                //        item.StartMatchOnly(imgs[item.inspectItemParam.ImageIndex], ref matchResult, -15, 30, 100, 0.65);
                //        if (E_ShowImage != null)
                //        {
                //            E_ShowImage(imgs[item.inspectItemParam.ImageIndex]);
                //        }
                //        break;
                //    }
                //}
                bool re;
                if (matchResult.Phis.Length > 0)
                {
                    HTuple sortAngles = matchResult.Phis.TupleSort();
                    //取中值
                    double angle = sortAngles.TupleMedian();
                    //大于45度则认为异常
                    if (angle > (45 * 3.14 / 180) || angle < -(45 * 3.14 / 180))
                    {
                        result = false;
                        foreach (HObject item in imgs)
                        {
                            item.Dispose();
                        }
                        continue;
                    }
                   
                    if(num == 1)
                    {
                        angle1 = angle;
                        re = HW.Instance.mCard._Card.MoveAxisToReletive(3, 1, 30);
                        HW.Instance.mCard._Card.WaitAllAxisStop(10000);

                        if (re)
                        {
                            Log.Info("角度:" + angle);
                            result = true;
                        }
                        else
                        {
                            result = false;
                        }
                    }
                    else
                    {
                        angle2 = angle;
                    }
                }
                else
                {
                    result = false;
                }
            }
            if(angle1 != 0 && angle2 != 0)
            {
                //计算旋转角度比
                DegreeRate = 1 / (angle2 - angle1);
            }
            else
            {
                result = false;
            }
            foreach (HObject item in imgs)
            {

            }

            return result;
            
        }


        #region 大晶体相关函数
        public void getAxisMove(out double MoveRow, out double MoveCol)
        {
            MoveRow = AxisMoveRow;
            MoveCol = AxisMoveCol;
        }
        public void setAxisMoveOri()
        {
            AxisMoveRow = 0;
            AxisMoveCol = 0;
        }
        /// <summary>
        /// 按行排序
        /// </summary>
        /// <param name="recognizedChips"></param>
        /// <param name="rowDis"></param>
        public void SOrderByRow(ref List<oderChip> recognizedChips, int minRowDis)
        {


            //List<CryInspectMes> recognizedChips = singalImage.recognizedChips;

            recognizedChips = recognizedChips.OrderBy((o) => o.row).ToList();

            //double minRowDis = rowDis * 0.7;//行间距300

            List<oderChip> sRow = new List<oderChip>();


            oderChip temp = recognizedChips[0];//首个
            int rowNum = 0;
            for (int i = 0; i < recognizedChips.Count; i++)
            {

                if (Math.Abs(temp.row - recognizedChips[i].row) < minRowDis)
                {
                    sRow.Add(recognizedChips[i]);
                    recognizedChips[i].rowIndex = rowNum;
                }
                else//如果大于行差，则进入下一行
                {
                    temp = recognizedChips[i];
                    sRow.Clear();

                    rowNum++;

                    sRow.Add(recognizedChips[i]);
                    recognizedChips[i].rowIndex = rowNum;
                }
            }
        }



        /// <summary>
        /// 按列排序
        /// </summary>
        /// <param name="recognizedChips"></param>
        /// <param name="colDis"></param>
        public void SOrderByCol(ref List<oderChip> recognizedChips, int minColDis)
        {
            //List<CryInspectMes> recognizedChips = singalImage.recognizedChips;

            recognizedChips = recognizedChips.OrderBy((o) => o.column).ToList();


            //double minColDis = colDis * 0.7;//列间距140

            List<oderChip> sCol = new List<oderChip>();

            oderChip temp = recognizedChips[0];//首个
            int colNum = 0;
            for (int i = 0; i < recognizedChips.Count; i++)
            {

                if (Math.Abs(temp.column - recognizedChips[i].column) < minColDis)
                {
                    sCol.Add(recognizedChips[i]);
                    recognizedChips[i].colIndex = colNum;
                }
                else//如果大于列差，则进入下一列
                {
                    temp = recognizedChips[i];
                    sCol.Clear();
                    colNum++;

                    sCol.Add(recognizedChips[i]);
                    recognizedChips[i].colIndex = colNum;
                }
            }

        }

        //public void SelectChip(List<oderChip> recognizedChips,out List<oderChip> selectChips,out int MaxRowIndex)
        //{
        //    selectChips = new List<oderChip>();
        //     MaxRowIndex = -1;
        //    foreach (var item in recognizedChips)
        //    {
        //        oderChip oderChipTempCol = null;
        //        oderChip oderChipTempRow = null;
        //        oderChipTempCol = recognizedChips.Find((o) => (o.rowIndex==item.rowIndex&&o.colIndex!= item.colIndex));
        //        oderChipTempRow = recognizedChips.Find((o) => (o.rowIndex != item.rowIndex && o.colIndex == item.colIndex));

        //        if (oderChipTempCol != null&& oderChipTempRow!=null)
        //        {

        //            selectChips.Add(item);
        //            if (item.rowIndex > MaxRowIndex)
        //                MaxRowIndex = item.rowIndex;
        //        }

        //    }

        //}
        //一维数组拷贝
        public List<T> List_Clone<T>(List<T> inputList)
        {
            BinaryFormatter Formatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.Clone));
            System.IO.MemoryStream stream = new System.IO.MemoryStream();
            Formatter.Serialize(stream, inputList);
            stream.Position = 0;
            var outList = Formatter.Deserialize(stream) as List<T>;
            stream.Close();
            return outList;
        }

        public bool MaximalRectangle(List<List<int>> Matrix, out int rowStart, out int RowEnd, out int ColStart, out int ColEnd)
        {

            rowStart = -1;
            RowEnd = -1;
            ColStart = -1;
            ColEnd = -1;
            if (Matrix.Count <= 0 || Matrix[0].Count <= 0)
                return false;

            int m = Matrix.Count;
            int n = Matrix[0].Count;
            int maxValue = 0;


            List<int> left = new List<int>(Enumerable.Repeat(0, n).ToArray());
            List<int> right = new List<int>(Enumerable.Repeat(n, n).ToArray());
            List<int> height = new List<int>(Enumerable.Repeat(0, n).ToArray());

            for (int i = 0; i < m; i++)
            {
                int cur_left = 0, cur_right = n;
                for (int j = 0; j < n; j++)
                    height[j] = Matrix[i][j] == 1 ? height[j] + 1 : 0;
                for (int j = 0; j < n; j++)
                {
                    left[j] = Matrix[i][j] == 1 ? Math.Max(left[j], cur_left) : 0;
                    cur_left = Matrix[i][j] == 1 ? cur_left : j + 1;
                }
                for (int j = n - 1; j >= 0; j--)
                {
                    right[j] = Matrix[i][j] == 1 ? Math.Min(right[j], cur_right) : n;
                    cur_right = Matrix[i][j] == 1 ? cur_right : j;
                }
                for (int j = 0; j < n; j++)
                {
                    if (maxValue < ((right[j] - left[j]) * height[j]))
                    {
                        maxValue = ((right[j] - left[j]) * height[j]);
                        rowStart = i - height[j] + 1;
                        RowEnd = i;

                        ColStart = left[j];
                        ColEnd = right[j] - 1;

                    }

                    maxValue = Math.Max(maxValue, (right[j] - left[j]) * height[j]);

                }


            }



            return true;
        }
        public bool GetMaximalRectangleChips(List<double> list_dRows, List<double> list_dColumns, int ChipRowDis, int ChipColDis, out List<List<oderChip>> SelectChips)
        {
            SelectChips = new List<List<oderChip>>();

            if (list_dRows.Count <= 0 || list_dColumns.Count <= 0)
                return false;

            List<oderChip> oderChips = new List<oderChip>();


            int MaxRowIndex = -1;
            int MaxColIndex = -1;
            int rowStart = -1;
            int RowEnd = -1;
            int ColStart = -1;
            int ColEnd = -1;

            try
            {
                for (int i = 0; i < list_dRows.Count; i++)
                {

                    oderChip oderChipTemp = new oderChip();
                    oderChipTemp.row = list_dRows[i];
                    oderChipTemp.column = list_dColumns[i];
                    oderChips.Add(oderChipTemp);
                }

                SOrderByRow(ref oderChips, (int)(ChipRowDis * 0.6));
                MaxRowIndex = oderChips[oderChips.Count - 1].rowIndex;
                SOrderByCol(ref oderChips, (int)(ChipColDis * 0.6));
                MaxColIndex = oderChips[oderChips.Count - 1].colIndex;
                //SelectChip(oderChips,out SelectChips,out MaxRowIndex);

                List<List<int>> Matrix = new List<List<int>>();
                List<int> MatrixTemp = new List<int>();
                for (int i = 0; i <= MaxRowIndex; i++)
                {
                    for (int j = 0; j <= MaxColIndex; j++)
                    {
                        MatrixTemp.Add(0);
                    }
                    Matrix.Add(List_Clone<int>(MatrixTemp));
                }
                foreach (var item in oderChips)
                    Matrix[item.rowIndex][item.colIndex] = 1;

                MaximalRectangle(Matrix, out rowStart, out RowEnd, out ColStart, out ColEnd);

                List<oderChip> SelectChipsTemp;
                for (int i = 0; i <= RowEnd - rowStart; i++)
                {
                    SelectChipsTemp = new List<oderChip>();
                    for (int j = 0; j <= ColEnd - ColStart; j++)
                    {
                        SelectChipsTemp.Add(new oderChip());

                    }
                    SelectChips.Add(List_Clone<oderChip>(SelectChipsTemp));
                }


                foreach (var item in oderChips)
                {
                    if (item.rowIndex >= rowStart && item.rowIndex <= RowEnd && item.colIndex >= ColStart && item.colIndex <= ColEnd)
                    {
                        SelectChips[item.rowIndex - rowStart][item.colIndex - ColStart] = item;
                    }
                }


            }
            catch (Exception ex)
            {
                Log.Error("运动规划获取排序数组异常");
                Log.Exception(ex);
                return false;
            }


            return true;
        }
        public bool CompleChips(ref List<List<oderChip>> oderChips, ref double chipVerticalRowStep, ref double chipVerticalColStep,
                                ref double chipHorizontalRowStep, ref double chipHorizontalColStep, int chipRowNum, int chipColNum)
        {
            if (oderChips.Count <= 0 || chipRowNum == 0 || chipColNum == 0)
                return false;

            try
            {
                int chipRowCompleNum = chipRowNum - oderChips.Count; ;
                int chipColCompleNum = chipColNum - oderChips[0].Count;

                if (oderChips.Count >= 2)
                {
                    int counts = 0;
                    double rowsDisTemp = 0;
                    double colsDisTemp = 0;
                    for (int i = 1; i < oderChips.Count; i++)
                    {
                        rowsDisTemp += oderChips[i][0].row - oderChips[i - 1][0].row;
                        colsDisTemp += oderChips[i][0].column - oderChips[i - 1][0].column;
                        counts++;
                    }
                    chipVerticalRowStep = (rowsDisTemp / (double)counts);
                    chipVerticalColStep = (colsDisTemp / (double)counts);
                }
                if (oderChips[0].Count >= 2)
                {
                    int counts = 0;
                    double colsDisTemp = 0;
                    double rowsDisTemp = 0;
                    for (int i = 1; i < oderChips[0].Count; i++)
                    {
                        colsDisTemp += oderChips[0][i].column - oderChips[0][i - 1].column;
                        rowsDisTemp += oderChips[0][i].row - oderChips[0][i - 1].row;
                        counts++;
                    }
                    chipHorizontalColStep = (colsDisTemp / (double)counts);
                    chipHorizontalRowStep = (rowsDisTemp / (double)counts);
                }


                if (chipColCompleNum != 0)
                {

                    for (int i = 0; i < oderChips.Count; i++)
                    {
                        for (int k = 0; k < chipColCompleNum; k++)
                        {
                            oderChip oderChipTemp = new oderChip();
                            oderChipTemp.row = oderChips[i][oderChips[i].Count - 1].row + chipHorizontalRowStep;
                            oderChipTemp.column = oderChips[i][oderChips[i].Count - 1].column + chipHorizontalColStep;
                            oderChips[i].Add(oderChipTemp);
                        }
                    }

                    if (chipRowCompleNum != 0)
                    {
                        List<oderChip> oderChipTemps;
                        int colNums = oderChips[0].Count;
                        int rowNums = oderChips.Count;
                        for (int i = 0; i < chipRowCompleNum; i++)
                        {
                            oderChipTemps = new List<oderChip>();
                            for (int k = 0; k < colNums; k++)
                            {
                                oderChip oderChipTemp = new oderChip();
                                oderChipTemp.row = oderChips[rowNums - 1][k].row + (i + 1) * chipVerticalRowStep;
                                oderChipTemp.column = oderChips[rowNums - 1][k].column + (i + 1) * chipVerticalColStep;
                                oderChipTemps.Add(oderChipTemp);
                            }
                            oderChips.Add(List_Clone<oderChip>(oderChipTemps));
                        }


                    }


                }
                else if (chipRowCompleNum != 0)
                {
                    List<oderChip> oderChipTemps;
                    int colNums = oderChips[0].Count;
                    int rowNums = oderChips.Count;
                    for (int i = 0; i < chipRowCompleNum; i++)
                    {
                        oderChipTemps = new List<oderChip>();
                        for (int k = 0; k < colNums; k++)
                        {
                            oderChip oderChipTemp = new oderChip();
                            oderChipTemp.row = oderChips[rowNums - 1][k].row + (i + 1) * chipVerticalRowStep;
                            oderChipTemp.column = oderChips[rowNums - 1][k].column + (i + 1) * chipVerticalColStep;
                            oderChipTemps.Add(oderChipTemp);
                        }
                        oderChips.Add(List_Clone<oderChip>(oderChipTemps));
                    }


                }

            }
            catch (Exception ex)
            {
                Log.Error("运动规划补全排序晶体数组异常");
                Log.Exception(ex);
                return false;
            }


            return true;
        }

        /// <summary>
        /// 自动计算拍照位置（大晶体情况）
        /// </summary>
        /// <param name="CameraID"></param>
        /// <param name="recipeData"></param>
        /// <param name="RowScanStep"></param>
        /// <param name="ColScanStep"></param>
        /// <param name="RowScanStartPoint"></param>
        /// <param name="ColumnScanStartPoint"></param>
        /// <returns></returns>
        public bool AutoMotinPlanning(int CameraID, RecipeData recipeData,double centerAxisRow,double centerAxisColumn,int rowAxisOrientation,int columnAxisOrientation , out double RowScanStep, out double ColScanStep, out double RowScanStartPoint, out double ColumnScanStartPoint)
        {
            RowScanStep = 0;
            ColScanStep = 0;
            RowScanStartPoint = 0;
            ColumnScanStartPoint = 0;
            #region 暂时频闭
            bool result = false;
            List<List<oderChip>> oderChips = new List<List<oderChip>>();
            List<HObject> imgs = new List<HObject>();
            HObject img = new HObject();


            //晶圆半径
            double WaferChipRadius = 25.4 * recipeData.waferParam.WaferSize * recipeData.waferParam.EnlargeRate / 2;

            double ImageHeihtMM = HW.Instance.CameraM.CameraList[CameraID].config.ImageHeightMM;
            double ImageWidthMM = HW.Instance.CameraM.CameraList[CameraID].config.ImageWidthMM;
            if (ImageConvertCenter.ImageConvertHelper.helperParams[0].ImgZoom)
            {
                ImageHeihtMM = HW.Instance.CameraM.CameraList[CameraID].config.ImageHeightMM * ImageConvertCenter.ImageConvertHelper.helperParams[0].ImgHeightZoomFactor;
                ImageWidthMM = HW.Instance.CameraM.CameraList[CameraID].config.ImageWidthMM * ImageConvertCenter.ImageConvertHelper.helperParams[0].ImgHeightZoomFactor;
            }
            double PixelRate = HW.Instance.CameraM.CameraList[CameraID].config.PixelRate;

            double chipHeigtMM = (double)recipeData.waferParam.ChipHeiht * PixelRate;
            double chipRowDis = (double)recipeData.waferParam.ChipRowDis * PixelRate;
            double chipWidthMM = (double)recipeData.waferParam.ChipWidth * PixelRate;
            double chipColDis = (double)recipeData.waferParam.ChipColDis * PixelRate;

            //60像素为移动一寸，相机误差范围加上可能出现的模板中心偏移误差以及行列宽度填写误差 （针对大晶体情况可以接受放弃一部分宽高来保证算法稳定性）
            //如果改用设定模板中心的模式 那只需要考虑一寸移动下，相机的水平误差以及填写误差即可 
            int chipRowNum = (int)((ImageHeihtMM - chipHeigtMM - 60 * PixelRate * recipeData.waferParam.WaferSize) / chipRowDis) + 1;
            int chipColNum = (int)((ImageWidthMM - chipWidthMM - 60 * PixelRate * recipeData.waferParam.WaferSize) / chipColDis) + 1;


            if (recipeData.waferParam.LargechipRowNum != 0 && recipeData.waferParam.LargechipColNum != 0)
            {
                chipRowNum = recipeData.waferParam.LargechipRowNum;
                chipColNum = recipeData.waferParam.LargechipColNum;
                Log.Debug("使用档案参数: 单个视野晶粒行数:" + chipRowNum + "单个视野视野晶粒列数:" + chipColNum);
            }
            else
            {
                Log.Debug("自动计算行列数: 单个视野晶粒行数:" + chipRowNum + "单个视野视野晶粒列数:" + chipColNum);
            }




            //确定扫描步距
            RowScanStep = ImageHeihtMM - recipeData.waferParam.ChipRowDis * PixelRate * recipeData.waferParam.ChipOverLap;
            ColScanStep = ImageWidthMM - recipeData.waferParam.ChipColDis * PixelRate * recipeData.waferParam.ChipOverLap;
            //确定扫描起始点
            RowScanStartPoint = centerAxisRow - WaferChipRadius * rowAxisOrientation;
            ColumnScanStartPoint = centerAxisColumn - WaferChipRadius * columnAxisOrientation;

            //原来的扫描起始点
            double OriRowScanStartPoint = centerAxisRow - WaferChipRadius * rowAxisOrientation;
            double OriColumnScanStartPoint = centerAxisColumn - WaferChipRadius * columnAxisOrientation;

            double chipHorizontalRowStep = 0;
            double chipHorizontalColStep = recipeData.waferParam.ChipColDis;
            double chipVerticalRowStep = recipeData.waferParam.ChipRowDis;
            double chipVerticalColStep = 0;

            double rowCenter = 0;
            double colCenter = 0;
            double rowCenterMove = 0;
            double colCenterMove = 0;

            Stopwatch stopw = new Stopwatch();
            imgs = new List<HObject>();
            try
            {
                //2，触发相机拍照
                //触发拍照
                Thread.Sleep(50);
                HW.Instance.mCard.TriggerCamera(CameraID, recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                Thread.Sleep(100);

                //3，取得图片，放入算法，得到角度
                for (int i = 0; i < recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                {
                    stopw.Restart();
                    while (true)
                    {

                        string errMst = string.Empty;
                        if (Common.ImageDataOperator.GenDataCenterImage(recipeData.lightConfig.GetLightType(OPTC.LightGroupType.正检)[i], out img, ref errMst))
                        {
                            imgs.Add(img);
                            stopw.Restart();
                            break;
                        }
                        else
                        {
                            Log.Error("运动规划取图" + (i + 1) + "获取时间:" + stopw.ElapsedMilliseconds + "异常信息::" + errMst);
                            if (stopw.ElapsedMilliseconds > 5000)
                            {
                                return false;
                            }
                        }
                        Thread.Sleep(1000);
                    }

                }
                if (imgs.Count != recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检) || imgs.Count == 0)
                {
                    return false;
                }

                InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
                VisionInspectPlat.StartMatchOnly(imgs, out matchResult, "All", recipeData.RotateParam.StartAngle, recipeData.RotateParam.StepAngle, recipeData.RotateParam.MatchNum, recipeData.RotateParam.MatchScore);

                if (E_ShowImage != null)
                {
                    int index;
                    if (VisionInspectPlat.GetMatchModelImageIndex(out index))
                    {
                        E_ShowImage(imgs[index]);
                    }

                }


                if (matchResult.Rows.Length <= 0)
                {
                    Log.Error("运动规划拍照匹配时匹配数目为0");
                    return false;
                }



                List<double> rows = new List<double>();
                List<double> cols = new List<double>();
                for (int i = 0; i < matchResult.Rows.Length; i++)
                {
                    rows.Add(matchResult.Rows[i]);
                    cols.Add(matchResult.Columns[i]);
                }   
                //针对可能排列不齐情况
                result = GetMaximalRectangleChips(rows, cols, recipeData.waferParam.ChipRowDis, recipeData.waferParam.ChipColDis, out oderChips);
                if (!result)
                {
                    Log.Error("运动规划获取最大矩阵失败");
                    return false;
                }

                #region 1
                //if (oderChips.Count >= 2)
                //{
                //    int counts = 0;
                //    double rowsDisTemp = 0;
                //    double colsDisTemp = 0;
                //    for (int i = 1; i < oderChips.Count ; i++)
                //    {
                //        rowsDisTemp += oderChips[i][0].row - oderChips[i - 1][0].row;
                //        colsDisTemp += oderChips[i][0].column - oderChips[i - 1][0].column;
                //        counts++;
                //    }
                //    chipVerticalRowStep = (rowsDisTemp / (double)counts);
                //    chipVerticalColStep = (colsDisTemp / (double)counts);
                //}
                //if (oderChips[0].Count >= 2)
                //{
                //    int counts = 0;
                //    double colsDisTemp = 0;
                //    double rowsDisTemp = 0;
                //    for (int i = 1; i < oderChips[0].Count ; i++)
                //    {
                //        colsDisTemp += oderChips[0][i].column - oderChips[0][i - 1].column;
                //        rowsDisTemp += oderChips[0][i].row - oderChips[0][i - 1].row;
                //        counts++;
                //    }
                //    chipHorizontalColStep = (colsDisTemp / (double)counts);
                //    chipHorizontalRowStep = (rowsDisTemp / (double)counts);
                //}

                //chipRowCompleNum = chipRowNum - oderChips.Count;
                //chipColCompleNum = chipColNum - oderChips[0].Count;

                //if (chipColCompleNum != 0)
                //{

                //    for (int i = 0; i < oderChips.Count; i++)
                //    {
                //        for (int k = 0; k < chipColCompleNum; k++)
                //        {
                //            oderChip oderChipTemp = new oderChip();
                //            oderChipTemp.row = oderChips[i][oderChips[i].Count - 1].row + chipHorizontalRowStep;
                //            oderChipTemp.column = oderChips[i][oderChips[i].Count - 1].column + chipHorizontalColStep;
                //            oderChips[i].Add(oderChipTemp);
                //        }
                //    }

                //    if (chipRowCompleNum != 0)
                //    {
                //        List<oderChip> oderChipTemps;
                //        int colNums = oderChips[0].Count;
                //        int rowNums = oderChips.Count;
                //        for (int i = 0; i < chipRowCompleNum; i++)
                //        {
                //            oderChipTemps = new List<oderChip>();
                //            for (int k = 0; k < colNums; k++)
                //            {
                //                oderChip oderChipTemp = new oderChip();
                //                oderChipTemp.row = oderChips[rowNums - 1][k].row + (i + 1) * chipVerticalRowStep;
                //                oderChipTemp.column = oderChips[rowNums - 1][k].column + (i + 1) * chipVerticalColStep;
                //                oderChipTemps.Add(oderChipTemp);
                //            }
                //            oderChips.Add(List_Clone<oderChip>(oderChipTemps));
                //        }


                //    }


                //}
                #endregion

                result = CompleChips(ref oderChips, ref chipVerticalRowStep, ref chipVerticalColStep,
                            ref chipHorizontalRowStep, ref chipHorizontalColStep, chipRowNum, chipColNum);
                if (!result)
                {
                    Log.Error("运动规划获取补全排序晶体数组失败");
                    return false;
                }
                //移动步距
                RowScanStep = chipVerticalRowStep * chipRowNum * PixelRate;
                ColScanStep = chipHorizontalColStep * chipColNum * PixelRate;

                int countNums = 0;
                foreach (var itemRow in oderChips)
                {
                    foreach (var itemCol in itemRow)
                    {
                        rowCenter += itemCol.row;
                        colCenter += itemCol.column;
                        countNums++;
                    }
                }
                rowCenter = rowCenter / countNums;
                colCenter = colCenter / countNums;


                //创建模板那边暂时未使用指定模板中心函数，所以需要考虑模板中心偏移误差极端太大的情况 （假如用晶体的下底边作为定位模板？左右边定位情况概率太低暂时不考虑）
                //if (recipeData.waferParam.modelCenterMove == ModelCenterMove.正常)
                //{
                //    rowCenterMove = rowCenter * PixelRate - ImageHeihtMM / 2;
                //}
                //else if (recipeData.waferParam.modelCenterMove == ModelCenterMove.偏上)
                //{
                //    rowCenterMove = rowCenter * PixelRate - ImageHeihtMM / 2 + recipeData.waferParam.MCenterMove * (double)recipeData.waferParam.ChipHeiht * PixelRate;
                //}
                //else
                //{
                //    rowCenterMove = rowCenter * PixelRate - ImageHeihtMM / 2 - recipeData.waferParam.MCenterMove * (double)recipeData.waferParam.ChipHeiht * PixelRate;
                //}
                rowCenterMove = rowCenter * PixelRate - ImageHeihtMM / 2;
                colCenterMove = colCenter * PixelRate - ImageWidthMM / 2;
                #region 测试矫正中心准确情况
                //HOperatorSet.WriteImage(imgs[0], "bmp", 0, "C:\\Users\\Administrator\\Desktop\\图\\图1\\11");
                //HW.Instance.mCard._Card.MoveAxisToReletive(0, -rowCenterMove, HW.Instance.mCard.ScanMoveVel);
                //HW.Instance.mCard._Card.MoveAxisToReletive(1, colCenterMove, HW.Instance.mCard.ScanMoveVel);

                //imgs = new List<HObject>();
                ////2，触发相机拍照
                ////触发拍照
                //Thread.Sleep(50);
                //HW.Instance.mCard.TriggerCamera(0, recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                //Thread.Sleep(100);

                ////3，取得图片，放入算法，得到角度
                //for (int i = 0; i < recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                //{
                //    stopw.Restart();
                //    while (true)
                //    {
                //        //if (DataCenter.HImageQueue.TryDequeue(out img))
                //        //{
                //        //    imgs.Add(img);
                //        //    stopw.Restart();
                //        //    break;
                //        //}
                //        string errMst = string.Empty;
                //        if (Common.ImageDataOperator.GenDataCenterImage(out img, ref errMst))
                //        {
                //            imgs.Add(img);
                //            stopw.Restart();
                //            break;
                //        }
                //        else
                //        {
                //            Log.Error("运动规划取图" + (i + 1) + "获取时间:" + stopw.ElapsedMilliseconds + "异常信息::" + errMst);
                //            if (stopw.ElapsedMilliseconds > 5000)
                //            {
                //                return false;
                //            }
                //        }
                //        Thread.Sleep(1000);
                //    }

                //}
                //if (imgs.Count != recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检) || imgs.Count == 0)
                //{
                //    return false;
                //}
                //HOperatorSet.WriteImage(imgs[0], "bmp", 0, "C:\\Users\\Administrator\\Desktop\\图\\图1\\22");



                //HW.Instance.mCard._Card.MoveAxisToReletive(0, RowScanStep, HW.Instance.mCard.ScanMoveVel);
                //HW.Instance.mCard._Card.MoveAxisToReletive(1, ColScanStep, HW.Instance.mCard.ScanMoveVel);

                //imgs = new List<HObject>();
                ////2，触发相机拍照
                ////触发拍照
                //Thread.Sleep(50);
                //HW.Instance.mCard.TriggerCamera(0, recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                //Thread.Sleep(100);

                ////3，取得图片，放入算法，得到角度
                //for (int i = 0; i < recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                //{
                //    stopw.Restart();
                //    while (true)
                //    {
                //        //if (DataCenter.HImageQueue.TryDequeue(out img))
                //        //{
                //        //    imgs.Add(img);
                //        //    stopw.Restart();
                //        //    break;
                //        //}
                //        string errMst = string.Empty;
                //        if (Common.ImageDataOperator.GenDataCenterImage(out img, ref errMst))
                //        {
                //            imgs.Add(img);
                //            stopw.Restart();
                //            break;
                //        }
                //        else
                //        {
                //            Log.Error("运动规划取图" + (i + 1) + "获取时间:" + stopw.ElapsedMilliseconds + "异常信息::" + errMst);
                //            if (stopw.ElapsedMilliseconds > 5000)
                //            {
                //                return false;
                //            }
                //        }
                //        Thread.Sleep(1000);
                //    }

                //}
                //if (imgs.Count != recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检) || imgs.Count == 0)
                //{
                //    return false;
                //}
                //HOperatorSet.WriteImage(imgs[0], "bmp", 0, "C:\\Users\\Administrator\\Desktop\\建档1\\CT280\\test\\3");
                #endregion
                //List<string >pos = new List<string> ();
                //HW.Instance.mCard.GetCurPos(out pos);

                //WaferChipRadius = WaferChipRadius / 3;

                RowScanStartPoint = centerAxisRow + rowCenterMove * rowAxisOrientation - (WaferChipRadius - ((WaferChipRadius % RowScanStep) % chipRowDis)) * rowAxisOrientation;
                ColumnScanStartPoint = centerAxisColumn + colCenterMove * columnAxisOrientation - (WaferChipRadius - ((WaferChipRadius % ColScanStep) % chipColDis)) * columnAxisOrientation;




                #region 测试移动后起始位置准确情况
                //HW.Instance.mCard._Card.MoveAxisToAbsolute(0, RowScanStartPoint, HW.Instance.mCard.ScanMoveVel);
                //HW.Instance.mCard._Card.MoveAxisToAbsolute(1, ColumnScanStartPoint, HW.Instance.mCard.ScanMoveVel);

                //imgs = new List<HObject>();
                ////2，触发相机拍照
                ////触发拍照
                //Thread.Sleep(1550);
                //HW.Instance.mCard.TriggerCamera(0, recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                //Thread.Sleep(100);

                ////3，取得图片，放入算法，得到角度
                //for (int i = 0; i < recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                //{
                //    stopw.Restart();
                //    while (true)
                //    {
                //        //if (DataCenter.HImageQueue.TryDequeue(out img))
                //        //{
                //        //    imgs.Add(img);
                //        //    stopw.Restart();
                //        //    break;
                //        //}
                //        string errMst = string.Empty;
                //        if (Common.ImageDataOperator.GenDataCenterImage(out img, ref errMst))
                //        {
                //            imgs.Add(img);
                //            stopw.Restart();
                //            break;
                //        }
                //        else
                //        {
                //            Log.Error("运动规划取图" + (i + 1) + "获取时间:" + stopw.ElapsedMilliseconds + "异常信息::" + errMst);
                //            if (stopw.ElapsedMilliseconds > 5000)
                //            {
                //                return false;
                //            }
                //        }
                //        Thread.Sleep(1000);
                //    }

                //}
                //if (imgs.Count != recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检) || imgs.Count == 0)
                //{
                //    return false;
                //}
                //HOperatorSet.WriteImage(imgs[0], "bmp", 0, "C:\\Users\\Administrator\\Desktop\\建档1\\CT280\\test\\4");
                //int a = 0;
                #endregion


            }
            catch (Exception ex)
            {
                Log.Error("运动规划主获取起始点位和移动步距异常");
                Log.Exception(ex);
                return false;
            }
            #endregion
            return true;
        }

        /// <summary>
        /// 超大晶体算法:寻找十字切割道中心并位移视野使其可以定位到晶体
        /// </summary>
        /// <param name="img"></param>
        /// <param name="recipeData"></param>
        /// <returns></returns>
        public bool AutoIsFindLargeCrystal(HObject img, RecipeData recipeData)
        {
            HObject ho_threshold;
            HObject ho_conection1, ho_conection2;
            HObject ho_selectRegions1, ho_selectRegions2;
            HObject ho_regionClosing1, ho_regionClosing2;
            HObject ho_regionOpening1, ho_regionOpening2;
            HObject ho_regionIntersectin, ho_sortRegion;

            HTuple hv_area, hv_row, hv_col;
            HTuple hv_imgWidth, hv_imgHeight;

            HOperatorSet.GenEmptyObj(out ho_threshold);
            HOperatorSet.GenEmptyObj(out ho_conection1);
            HOperatorSet.GenEmptyObj(out ho_conection2);
            HOperatorSet.GenEmptyObj(out ho_selectRegions1);
            HOperatorSet.GenEmptyObj(out ho_selectRegions2);
            HOperatorSet.GenEmptyObj(out ho_regionClosing1);
            HOperatorSet.GenEmptyObj(out ho_regionClosing2);
            HOperatorSet.GenEmptyObj(out ho_regionOpening1);
            HOperatorSet.GenEmptyObj(out ho_regionOpening2);
            HOperatorSet.GenEmptyObj(out ho_regionIntersectin);
            HOperatorSet.GenEmptyObj(out ho_sortRegion);

            HOperatorSet.GetImageSize(img, out hv_imgWidth, out hv_imgHeight);
            double rowCenterMove = 0, colCenterMove = 0;
            double PixelRate = HW.Instance.CameraM.CameraList[0].config.PixelRate;

            try
            {
                HOperatorSet.Threshold(img, out ho_threshold, recipeData.RotateParam.ThMin, recipeData.RotateParam.ThMax);
                HOperatorSet.Connection(ho_threshold, out ho_conection1);
                HOperatorSet.SelectShape(ho_conection1, out ho_selectRegions1, "width", "and", hv_imgWidth * 4 / 5, 9999999);
                HOperatorSet.ClosingRectangle1(ho_selectRegions1, out ho_regionClosing1, 60, 60);
                HOperatorSet.OpeningRectangle1(ho_regionClosing1, out ho_regionOpening1, 1, recipeData.RotateParam.opSize);
                HOperatorSet.OpeningRectangle1(ho_regionClosing1, out ho_regionOpening2, recipeData.RotateParam.opSize, 1);
                HOperatorSet.Intersection(ho_regionOpening1, ho_regionOpening2, out ho_regionIntersectin);
                HOperatorSet.ClosingRectangle1(ho_regionIntersectin, out ho_regionClosing2, 60, 60);
                HOperatorSet.Connection(ho_regionClosing2, out ho_conection2);
                HOperatorSet.SelectShape(ho_conection2, out ho_selectRegions2, "area", "and", recipeData.RotateParam.crossAreaMin, 9999999);
                HOperatorSet.SortRegion(ho_selectRegions2, out ho_sortRegion, "character", "true", "row");
                HOperatorSet.AreaCenter(ho_sortRegion, out hv_area, out hv_row, out hv_col);
                if (recipeData.RotateParam.ShowCrossDealImg)
                {
                    if (E_ShowImage != null)
                    {
                        E_ShowImage(img);
                    }
                    if (E_ShowRegion != null)
                    {
                        E_ShowRegion(ho_selectRegions2);
                    }
                }
                if (hv_area.Length > 0)
                {
                    rowCenterMove = (hv_row[0].D + recipeData.waferParam.ChipRowDis / 2 - hv_imgHeight.D / 2) * PixelRate * -(int)HW.Instance.mCard.RowAxisImageDirection;
                    colCenterMove = (hv_col[0].D + recipeData.waferParam.ChipColDis / 2 - hv_imgWidth.D / 2) * PixelRate * -(int)HW.Instance.mCard.ColumnAxisImageDirection;
                }
                HW.Instance.mCard._Card.MoveAxisToReletive(0, rowCenterMove, 50);
                HW.Instance.mCard._Card.MoveAxisToReletive(1, colCenterMove, 50);
                HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1 }, 10000);
                AxisMoveRow = rowCenterMove;
                AxisMoveCol = colCenterMove;


                ho_threshold.Dispose();
                ho_conection1.Dispose();
                ho_conection2.Dispose();
                ho_selectRegions1.Dispose();
                ho_selectRegions2.Dispose();
                ho_regionClosing1.Dispose();
                ho_regionClosing2.Dispose();
                ho_regionOpening1.Dispose();
                ho_regionOpening2.Dispose();
                ho_regionIntersectin.Dispose();
                ho_sortRegion.Dispose();

            }
            catch (Exception ex)
            {


                Log.Error("寻找超大晶体视野位置异常");
                Log.Error(ex.StackTrace);
                Log.Exception(ex);

                ho_threshold.Dispose();
                ho_conection1.Dispose();
                ho_conection2.Dispose();
                ho_selectRegions1.Dispose();
                ho_selectRegions2.Dispose();
                ho_regionClosing1.Dispose();
                ho_regionClosing2.Dispose();
                ho_regionOpening1.Dispose();
                ho_regionOpening2.Dispose();
                ho_regionIntersectin.Dispose();
                ho_sortRegion.Dispose();

                return false;
            }



            return true;
        }
        /// <summary>
        /// 超大晶体算法:寻找十字切割道中心并位移视野使其可以定位到晶体
        /// </summary>
        /// <param name="img"></param>
        /// <param name="recipeData"></param>
        /// <returns></returns>
        public bool IsFindLargeCrystal(HObject img, AutoRotateCorrectParam param, out List<AutoRotateCorrectParam.WaferAlignData> waferFindLargeCrystalData)
        {

            waferFindLargeCrystalData = new List<AutoRotateCorrectParam.WaferAlignData>();

            HObject ho_threshold;
            HObject ho_conection1, ho_conection2;
            HObject ho_selectRegions1, ho_selectRegions2;
            HObject ho_regionClosing1, ho_regionClosing2;
            HObject ho_regionOpening1, ho_regionOpening2;
            HObject ho_regionIntersectin, ho_sortRegion;

            HTuple hv_area, hv_row, hv_col;
            HTuple hv_imgWidth, hv_imgHeight;

            HOperatorSet.GenEmptyObj(out ho_threshold);
            HOperatorSet.GenEmptyObj(out ho_conection1);
            HOperatorSet.GenEmptyObj(out ho_conection2);
            HOperatorSet.GenEmptyObj(out ho_selectRegions1);
            HOperatorSet.GenEmptyObj(out ho_selectRegions2);
            HOperatorSet.GenEmptyObj(out ho_regionClosing1);
            HOperatorSet.GenEmptyObj(out ho_regionClosing2);
            HOperatorSet.GenEmptyObj(out ho_regionOpening1);
            HOperatorSet.GenEmptyObj(out ho_regionOpening2);
            HOperatorSet.GenEmptyObj(out ho_regionIntersectin);
            HOperatorSet.GenEmptyObj(out ho_sortRegion);

            HOperatorSet.GetImageSize(img, out hv_imgWidth, out hv_imgHeight);
           // double rowCenterMove = 0, colCenterMove = 0;
            double PixelRate = HW.Instance.CameraM.CameraList[0].config.PixelRate;

            try
            {
                HOperatorSet.Threshold(img, out ho_threshold, param.ThMin, param.ThMax);
                waferFindLargeCrystalData.Add(new AutoRotateCorrectParam.WaferAlignData("提取的灰度区域", ho_threshold.Clone()));

                HOperatorSet.Connection(ho_threshold, out ho_conection1);
                HOperatorSet.SelectShape(ho_conection1, out ho_selectRegions1, "width", "and", hv_imgWidth * 4 / 5, 9999999);
                HOperatorSet.ClosingRectangle1(ho_selectRegions1, out ho_regionClosing1, 60, 60);
                HOperatorSet.OpeningRectangle1(ho_regionClosing1, out ho_regionOpening1, 1, param.opSize);
                waferFindLargeCrystalData.Add(new AutoRotateCorrectParam.WaferAlignData("提取的垂直切割道", ho_regionOpening1.Clone()));
                HOperatorSet.OpeningRectangle1(ho_regionClosing1, out ho_regionOpening2, param.opSize, 1);
                waferFindLargeCrystalData.Add(new AutoRotateCorrectParam.WaferAlignData("提取的水平切割道", ho_regionOpening2.Clone()));
                HOperatorSet.Intersection(ho_regionOpening1, ho_regionOpening2, out ho_regionIntersectin);
                waferFindLargeCrystalData.Add(new AutoRotateCorrectParam.WaferAlignData("提取的切割道中心", ho_regionIntersectin.Clone()));
                HOperatorSet.ClosingRectangle1(ho_regionIntersectin, out ho_regionClosing2, 60, 60);
                HOperatorSet.Connection(ho_regionClosing2, out ho_conection2);
                HOperatorSet.SelectShape(ho_conection2, out ho_selectRegions2, "area", "and", param.crossAreaMin, 9999999);
                HOperatorSet.SortRegion(ho_selectRegions2, out ho_sortRegion, "character", "true", "row");
                HOperatorSet.AreaCenter(ho_sortRegion, out hv_area, out hv_row, out hv_col);

                //if (recipeData.RotateParam.ShowCrossDealImg)
                //{
                //    if (E_ShowImage != null)
                //    {
                //        E_ShowImage(img);
                //    }
                //    if (E_ShowRegion != null)
                //    {
                //        E_ShowRegion(ho_selectRegions2);
                //    }
                //}
                //if (hv_area.Length > 0)
                //{
                //    rowCenterMove = (hv_row[0].D + recipeData.waferParam.ChipRowDis / 2 - hv_imgHeight.D / 2) * PixelRate * (int)HW.Instance.mCard.Aixs0Orientation;
                //    colCenterMove = (hv_col[0].D + recipeData.waferParam.ChipColDis / 2 - hv_imgWidth.D / 2) * PixelRate * (int)HW.Instance.mCard.Axis1Orientation;
                //}
                //HW.Instance.mCard._Card.MoveAxisToReletive(0, rowCenterMove, 50);
                //HW.Instance.mCard._Card.MoveAxisToReletive(1, colCenterMove, 50);
                //HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1 }, 10000);
                //AxisMoveRow = rowCenterMove;
                //AxisMoveCol = colCenterMove;


                ho_threshold.Dispose();
                ho_conection1.Dispose();
                ho_conection2.Dispose();
                ho_selectRegions1.Dispose();
                ho_selectRegions2.Dispose();
                ho_regionClosing1.Dispose();
                ho_regionClosing2.Dispose();
                ho_regionOpening1.Dispose();
                ho_regionOpening2.Dispose();
                ho_regionIntersectin.Dispose();
                ho_sortRegion.Dispose();

            }
            catch (Exception ex)
            {

                Log.Error("寻找超大晶体视野位置异常");
                Log.Error(ex.StackTrace);
                Log.Exception(ex);

                ho_threshold.Dispose();
                ho_conection1.Dispose();
                ho_conection2.Dispose();
                ho_selectRegions1.Dispose();
                ho_selectRegions2.Dispose();
                ho_regionClosing1.Dispose();
                ho_regionClosing2.Dispose();
                ho_regionOpening1.Dispose();
                ho_regionOpening2.Dispose();
                ho_regionIntersectin.Dispose();
                ho_sortRegion.Dispose();

                return false;
            }



            return true;
        }

        public void DealmgIsFindLargeCrystal(HObject img, RecipeLibrary.AutoRotateCorrectParam param, out HObject DealImg)
        {
            DealImg = new HObject();

            HObject grayImg;
            HObject ho_threshold;
            HObject ho_conection1;

            HOperatorSet.GenEmptyObj(out ho_conection1);
            HOperatorSet.GenEmptyObj(out ho_threshold);
            HOperatorSet.GenEmptyObj(out grayImg);

            HTuple hv_imgWidth, hv_imgHeight;
            HOperatorSet.GetImageSize(img, out hv_imgWidth, out hv_imgHeight);
            HOperatorSet.Rgb1ToGray(img, out grayImg);

            DealImg.Dispose();

            HOperatorSet.Threshold(grayImg, out ho_threshold, param.ThMin, param.ThMax);
          
            HOperatorSet.Connection(ho_threshold, out ho_conection1);
            HOperatorSet.SelectShape(ho_conection1, out DealImg, "width", "and", hv_imgWidth * 4 / 5, 9999999);
            HOperatorSet.Union2(DealImg, DealImg, out DealImg);

         
            ho_threshold.Dispose();
            ho_conection1.Dispose();
            grayImg.Dispose();
        }




        #endregion
        /// <summary>
        /// 失败后，带大晶体寻找拍照视野
        /// </summary>
        /// <param name="CameraID"></param>
        /// <returns></returns>
        public bool AutoCorrect(int CameraID, RecipeData recipeData,double axis0Local,double axis1Local, out string mes, int mode = 1)
        {
            mes = "";
            bool result = false;
       
            HObject img = new HObject();
            int num = 0;

            List<double> MoveLocalAxis0 = new List<double>();
            List<double> MoveLocalAxis1 = new List<double>();

            m_isOK = false;//每次转正时复位转正状态
            Stopwatch stopw = new Stopwatch();
            MoveLocalAxis0.Add(axis0Local);
            MoveLocalAxis1.Add(axis1Local);
            if (recipeData.RotateParam.EnableMutilRotate)
            {
                double step = 360 / recipeData.RotateParam.RotateCount;
                for (int i = 0; i < recipeData.RotateParam.RotateCount; i++)
                {
                    double angle = i * step;

                    // 将角度转换为弧度
                    double thetaRadians = angle * (Math.PI / 180.0);

                    // 使用三角函数计算新点的坐标
                    MoveLocalAxis0.Add(axis0Local + recipeData.RotateParam.DilaArea * Math.Cos(thetaRadians));
                    MoveLocalAxis1.Add(axis1Local + recipeData.RotateParam.DilaArea * Math.Sin(thetaRadians));
                }
            }
            int MatchImageIndex;
            if (!VisionInspectPlat.GetMatchModelImageIndex(out MatchImageIndex))
            {
                mes += "载台转正未获取到定位模型的图像索引!!转正失败！！,请检查配方定位模板图像索引";
                result=false;
                goto FinishWork;
            }

            OPTC.LightGroupParam lightGroupParam = recipeData.lightConfig.lightGroupParams.Find(s => s.LightGroupType == OPTC.LightGroupType.正检);
            if (lightGroupParam == null)
            {
                mes += "载台转正未获取到配方的光控数据索引!!转正失败！！,请检查配方定位的光控设置数据";
                result = false;
                goto FinishWork;
            }
            HW.Instance.lightConfig.SetWorkMode(1);
            HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].SetProperty(CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.SoftTrigger);

            if (!HW.Instance.lightConfig.SoftTrigger(lightGroupParam.lightConfigs[MatchImageIndex], out mes))
            {
                mes += "载台转正触发光控失败!";
                result = false;
                goto FinishWork;
            }
       
            for (int a = 0; a < MoveLocalAxis0.Count; a++)
            {
                HW.Instance.mCard._Card.MoveAxisToAbsolute(0, MoveLocalAxis0[a], HW.Instance.mCard.CenterPointAixs0MoveVel);
                HW.Instance.mCard._Card.MoveAxisToAbsolute(1, MoveLocalAxis1[a], HW.Instance.mCard.CenterPointAixs1MoveVel);
                HW.Instance.mCard._Card.WaitAllAxisStop(20000);
                Thread.Sleep(50);
                num = 0;
                while (num < recipeData.RotateParam.RotateCount)
                {
                    num++;
                    CameraFactory.ImageStruct str_img = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].TakePhoto();
                    string errorMes;
                    img.Dispose();
                    if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].config.CameraIndex, str_img, out img, out errorMes))
                    {
                        mes += "载台转正转码出现异常" + errorMes;
                        Log.Error(errorMes);
                        return false;
                    }
                    str_img.bytes = null;
                    InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
                    VisionInspectPlat.StartSingleImgMatch(img, out matchResult, out mes, "", recipeData.RotateParam.StartAngle, recipeData.RotateParam.StepAngle, recipeData.RotateParam.MatchNum, recipeData.RotateParam.MatchScore);

                    if (E_ShowImage != null)
                    {
                        E_ShowImage(img);
                    }

                    bool re;
                    if (matchResult.Rows.Length > 0)
                    {
                        HTuple sortAngles = matchResult.Phis.TupleSort();
                        //取中值
                        double angle = sortAngles.TupleMedian();
                        //大于45度则认为异常
                        if (angle > (45 * 3.14 / 180) || angle < -(45 * 3.14 / 180))
                        {
                            result = false;
                            continue;
                        }
                        
                        double posiiton = -angle * HW.Instance.mCard.DegreeRate; //算出实际要走的位置
                        sortAngles.Dispose();
                        HOperatorSet.TupleDeg(angle, out sortAngles);
                        re = HW.Instance.mCard._Card.MoveAxisToReletive(3, posiiton, HW.Instance.mCard.CenterPointAixs3MoveVel);
                        HW.Instance.mCard.WaitMutlAxisStop(new int[] { 3 }, 10000);
                        if (recipeData.RotateParam.RotateWaferOnce)
                        {
                            //角度已经满足要求退出
                            Log.Info("最后图片角度为:" + sortAngles.D);
                            result = true;

                            goto RotateFinish;
                        }

                        if (Math.Abs(sortAngles.D) < recipeData.RotateParam.RoatateAllowOffset)
                        {
                            //角度已经满足要求退出
                            Log.Info("最后图片角度为:" + sortAngles.D);
                            result = true;
                          
                            goto RotateFinish;
                        }
                     

                        if (re)
                        {
                            Log.Info("角度:" + sortAngles.D);
                            result = false;
                        }
                        else
                        {
                            Log.Error("转轴移动失败:请检测驱动器是否异常" + posiiton);
                            result = false;
                            goto RotateFinish;
                        }

                        if (num == recipeData.RotateParam.RotateCount)
                        {
                            mes = "未获取到晶粒角度-次数已超出--请检查图片是否清晰,加载档案是否正确!!\r\n";
                            result = false;
                            goto RotateFinish;
                        }
                    }
                    else
                    {
                        mes = "未定位到晶粒数目--请检查图片是否清晰,加载档案是否正确!!\r\n";
                        result = false;
                        break;

                    }
                    Thread.Sleep(50);
                }
            }
            RotateFinish:
            if (result == false && mode == 2)
            {
                if (recipeData.waferParam.LargeCrystal)
                {
                    string mesErro;
                    setAxisMoveOri();
                    AutoIsFindLargeCrystal(img.Clone(), recipeData);
                    result = AutoCorrect(CameraID, recipeData, HW.Instance.mCard.CenterPointAixs0, HW.Instance.mCard.CenterPointAixs1, out mesErro, 3);

                }

            }

            FinishWork:
            HW.Instance.lightConfig.SetWorkMode(2);
            HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].SetProperty(CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.ExternalTrigger);

            img.Dispose();
            m_isOK = result;
            return result;
        }




        public bool GetLineAngle(HObject img, RecipeData recipeData,out HTuple phi)
        {
            bool result = false;
            phi = new HTuple();
            HObject grayImg;
            HObject scaleImage;
            HObject aimRegion;
            HObject tranRegion;
            HObject tranRegion2;
            HObject emptyRegion;

            HOperatorSet.GenEmptyObj(out grayImg);
            HOperatorSet.GenEmptyObj(out scaleImage);
            HOperatorSet.GenEmptyObj(out aimRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out tranRegion2);
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            HTuple isEqual = new HTuple();
            HTuple radPhi = new HTuple();

            try
            {
                grayImg.Dispose();
                HOperatorSet.Rgb1ToGray(img, out grayImg);
                scaleImage.Dispose();
                HOperatorSet.ScaleImage(grayImg, out scaleImage, recipeData.RotateParam.ScaleMult, recipeData.RotateParam.ScaleAdd);
                if (recipeData.RotateParam.ShowDealImg)
                {
                    if (E_ShowImage != null)
                    {
                        E_ShowImage(scaleImage);
                    }
                }
                aimRegion.Dispose();
                HOperatorSet.Threshold(scaleImage, out aimRegion, recipeData.RotateParam.ThresMin, recipeData.RotateParam.ThresMax);
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
                if (isEqual.Length > 0 && isEqual != 1)
                {
                    tranRegion.Dispose();
                    HOperatorSet.Connection(aimRegion, out tranRegion);
                    aimRegion.Dispose();
                    HOperatorSet.SelectShape(tranRegion, out aimRegion, (new HTuple("height")).TupleConcat("width"), "or", (new HTuple(recipeData.RotateParam.Length)).TupleConcat(recipeData.RotateParam.Length), (new HTuple(99999999)).TupleConcat(99999999));
                    tranRegion.Dispose();
                    HOperatorSet.SelectShapeStd(aimRegion, out tranRegion, "max_area", 70);
                    aimRegion.Dispose();
                    HOperatorSet.FillUp(tranRegion, out aimRegion);
                    tranRegion.Dispose();
                    HOperatorSet.OpeningRectangle1(aimRegion, out tranRegion, recipeData.RotateParam.openingWidthSize, recipeData.RotateParam.openingHeightSize);
                    aimRegion.Dispose();
                    HOperatorSet.ShapeTrans(tranRegion, out aimRegion, "convex");
                    tranRegion2.Dispose();
                    HOperatorSet.ShapeTrans(aimRegion, out tranRegion2,"rectangle2");
             

                    if (E_ShowRegion!=null)
                    {
                        E_ShowRegion(tranRegion2);
                    }
                    radPhi.Dispose();
                    HOperatorSet.RegionFeatures(tranRegion2, "phi", out radPhi);
                    phi.Dispose();
                    HOperatorSet.TupleDeg(radPhi, out phi);
                    result = true;
                }
                else
                {
                    phi = -1;
                    result = false;
                }

                grayImg.Dispose();
                scaleImage.Dispose();
                aimRegion.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();
                emptyRegion.Dispose();
                isEqual.Dispose();
                radPhi.Dispose();
                return result;


            }
            catch (Exception ex)
            {
                Log.Error("衬底角度获取异常");
                Log.Exception(ex);
                return false;
            }
        }
        public bool AlignCheck(List<HObject> ho_img, AutoRotateCorrectParam param, bool isOutline, out double phiDiff, out List<AutoRotateCorrectParam.WaferAlignData> waferAlignDatas)
        {
            phiDiff = -99;
            waferAlignDatas = new List<AutoRotateCorrectParam.WaferAlignData>();
            //HObject modelCountor = new HObject();
            try
            {
                bool result = true;
                //InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
                //foreach (InspectionSystem.VisionInspectItem item in VisionInspectPlat.InspectItems)
                //{
                //    if (item.inspectItemParam.UseToMatch)
                //    {
                //        item.StartMatchOnly(ho_img, ref matchResult, param.StartAngle, param.StepAngle, param.MatchNum, param.MatchScore);
                //        //modelCountor.Dispose();
                //        //HOperatorSet.GetShapeModelContours(out modelCountor, item.matchMeth.matchParam.ModelID, 1);
                //        break;
                //    }
                //}

                InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
                VisionInspectPlat.StartMatchOnly(ho_img, out matchResult, "All", param.StartAngle, param.StepAngle, param.MatchNum, param.MatchScore);
                int index;
                if (VisionInspectPlat.GetMatchModelImageIndex(out index))
                {
                    if (matchResult.Phis.Length > 0)
                    {
                        HTuple sortAngles = matchResult.Phis.TupleSort();
                        //取中值
                        double angle = sortAngles.TupleMedian();

                        HTuple phi;
                        HOperatorSet.TupleDeg(angle, out phi);
                        Log.Info("晶粒角度:" + phi);
                        HTuple phi2;
                        double angle2;
                        if (GetLineAngle(ho_img[index], isOutline, param, waferAlignDatas, out phi2))
                        {
                            if (phi2.D > 0)
                            {

                                angle2 = Math.Abs(phi2.D) - 90;
                            }
                            else
                            {
                                angle2 = 90 - Math.Abs(phi2.D);
                            }
                            Log.Info("晶圆片角度:" + angle2);
                            phiDiff = phi - angle2;

                            phiDiff += param.AngleMakeUp;
                            Log.Info("衬底角度差:" + phiDiff);
                            result = true;
                        }
                        else
                        {
                            Log.Error("未确认到晶元边缘角度");
                            result = false;
                        }

                        phi.Dispose();
                        phi2.Dispose();
                    }
                    else
                    {
                        Log.Error("衬底角度检测异常,未定位到晶粒");
                        result = false;
                    }
                }

             


             
                return result;
            }
            catch (Exception ex)
            {
                //角度已经满足要求退出
                Log.Error("衬底角度检测异常");
                Log.Exception(ex);
                return false;
            }

        }
        public bool AutoCheck(InspectDataSummary.WaferStatue waferStatue, RecipeData recipeData, out double phiDiff)
        {
            phiDiff = -99;

            try
            {
                List<HObject> imgs = new List<HObject>();
                Stopwatch stopw = new Stopwatch();

                bool result = true;
                //晶圆半径
                double WaferChipRadius = 25.4 * recipeData.waferParam.WaferSize * recipeData.waferParam.EnlargeRate / 2;
                double axis3Loca = 0;
                if (recipeData.recipeBasic.RotateTypeValue == 0)
                {
                    axis3Loca = HW.Instance.mCard.CenterPointAixs3;
                }
                else
                {
                    axis3Loca = recipeData.recipeBasic.RotateTypeValue;
                }
                double Vel0 = recipeData.RotateParam.Vel0;
                double Vel1 = recipeData.RotateParam.Vel1;
                double Vel3 = 100;
                switch (recipeData.RotateParam.lineDir)
                {
                    case AutoRotateCorrectParam.LineDir.左:
                        HW.Instance.mCard.MoveToBaseOnCenterPosition(recipeData.RotateParam.MoveMakeUp, -WaferChipRadius + recipeData.RotateParam.LocaMakeUp, axis3Loca, Vel0, Vel1, Vel3);
                        break;
                    case AutoRotateCorrectParam.LineDir.右:
                        HW.Instance.mCard.MoveToBaseOnCenterPosition(recipeData.RotateParam.MoveMakeUp, WaferChipRadius - recipeData.RotateParam.LocaMakeUp, axis3Loca, Vel0, Vel1, Vel3);
                        break;
                    case AutoRotateCorrectParam.LineDir.上:
                        HW.Instance.mCard.MoveToBaseOnCenterPosition(WaferChipRadius - recipeData.RotateParam.LocaMakeUp, recipeData.RotateParam.MoveMakeUp, axis3Loca, Vel0, Vel1, Vel3);
                        break;
                    case AutoRotateCorrectParam.LineDir.下:
                        HW.Instance.mCard.MoveToBaseOnCenterPosition(-WaferChipRadius + recipeData.RotateParam.LocaMakeUp, recipeData.RotateParam.MoveMakeUp, axis3Loca, Vel0, Vel1, Vel3);
                        break;
                    default:
                        break;
                }
                HW.Instance.mCard._Card.WaitAllAxisStop(10000);

                //2，触发相机拍照
                //触发拍照
                Thread.Sleep(900);
                HW.Instance.mCard.TriggerCamera(0, recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                Thread.Sleep(100);

                //3，取得图片，放入算法，得到角度
                for (int i = 0; i < recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                {
                    stopw.Restart();
                    while (true)
                    {
                        string errMst = string.Empty;
                        HObject img;
                        if (Common.ImageDataOperator.GenDataCenterImage(recipeData.lightConfig.GetLightType(OPTC.LightGroupType.正检)[i], out img, ref errMst))
                        {
                            imgs.Add(img);
                            stopw.Restart();
                            break;
                        }
                        else
                        {
                            Log.Error("转正图" + (i + 1) + "获取时间:" + stopw.ElapsedMilliseconds + "异常信息::" + errMst);
                            if (stopw.ElapsedMilliseconds > 5000)
                            {
                                return false;
                            }
                        }
                        Thread.Sleep(1000);
                    }

                }
                if (imgs.Count != recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检) || imgs.Count == 0)
                {
                    return false;
                }

                List<AutoRotateCorrectParam.WaferAlignData> waferAlignDatas = new List<AutoRotateCorrectParam.WaferAlignData>();
                InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
                int index;
                if (VisionInspectPlat.GetMatchModelImageIndex(out index))
                {
                    if (AlignCheck(imgs, recipeData.RotateParam, false, out phiDiff, out waferAlignDatas))
                    {
                        if (recipeData.RotateParam.SaveOnlyNG)
                        {
                            if ((recipeData.RotateParam.AngleCheckNgSave - 0.000001) > 0)
                            {
                                if (phiDiff < -recipeData.RotateParam.AngleCheckNgSave || phiDiff > recipeData.RotateParam.AngleCheckNgSave)
                                {
                                    if (recipeData.RotateParam.SavePath != "")
                                    {
                                        if (!Directory.Exists(recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName))
                                        {
                                            Directory.CreateDirectory(recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName);
                                        }
                                        string path;
                                        if (waferStatue != null)
                                        {
                                            path = recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName + "\\" + waferStatue.WaferID + "$" + phiDiff.ToString("f4");
                                        }
                                        else
                                        {
                                            path = recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName + "\\Unknow" + "$" + phiDiff.ToString("f4");
                                        }

                                        HOperatorSet.WriteImage(imgs[index], "bmp", 0, path);
                                        Log.Error("平边角度异常,保存图片至:" + path);
                                    }

                                }
                            }
                        }
                        else
                        {
                            if (recipeData.RotateParam.SavePath != "")
                            {
                                if (!Directory.Exists(recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName))
                                {
                                    Directory.CreateDirectory(recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName);
                                }
                                string path;
                                if (waferStatue != null)
                                {
                                    path = recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName + "\\" + waferStatue.WaferID + "$" + phiDiff.ToString("f4");
                                }
                                else
                                {
                                    path = recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName + "\\Unknow" + "$" + phiDiff.ToString("f4");
                                }

                                HOperatorSet.WriteImage(imgs[index], "bmp", 0, path);
                                Log.Info("平边角度保存图片至:" + path);
                            }
                        }
                    }
                    else
                    {
                        if (recipeData.RotateParam.SavePath != "")
                        {
                            if (!Directory.Exists(recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName))
                            {
                                Directory.CreateDirectory(recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName);
                            }
                            string path;
                            if (waferStatue != null)
                            {
                                path = recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName + "\\Error" + waferStatue.WaferID + "$" + phiDiff.ToString("f4");
                            }
                            else
                            {
                                path = recipeData.RotateParam.SavePath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\" + waferStatue.RecipeName + "\\Error$Unknow" + "$" + phiDiff.ToString("f4");
                            }

                            HOperatorSet.WriteImage(imgs[index], "bmp", 0, path);
                            Log.Error("平边角度检测失败,保存图片至:" + path);
                        }
                    }

                }





                foreach (HObject item in imgs)
                {
                    item.Dispose();
                }
                imgs.Clear();
                foreach (var item in waferAlignDatas)
                {
                    if (item.Region != null)
                    {
                        item.Region.Dispose();
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                //角度已经满足要求退出
                Log.Error("衬底角度检测异常");
                Log.Exception(ex);
                return false;
            }
        }
        public bool AutoWaitImage(InspectDataSummary.WaferStatue waferStatue, RecipeData recipeData)
        {
            try
            {
                List<HObject> imgs = new List<HObject>();
                Stopwatch stopw = new Stopwatch();
                HW.Instance.mCard._Card.WaitAllAxisStop(10000);
                bool result = false;
                int count = 0;
                do
                {
                    foreach (HObject item in imgs)
                    {
                        item.Dispose();
                    }
                    imgs.Clear();
                    //2，触发相机拍照
                    //触发拍照
                    Thread.Sleep(900);
                    HW.Instance.mCard.TriggerCamera(0, recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检));

                    Thread.Sleep(100);

                    //3，取得图片，放入算法，得到角度
                    for (int i = 0; i < recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                    {
                        stopw.Restart();
                        while (true)
                        {
                            string errMst = string.Empty;
                            HObject img;
                            if (Common.ImageDataOperator.GenDataCenterImage(recipeData.lightConfig.GetLightType(OPTC.LightGroupType.正检)[i], out img, ref errMst))
                            {
                                imgs.Add(img);
                                stopw.Restart();
                                break;
                            }
                            else
                            {
                                Log.Error("清晰图" + (i + 1) + "获取时间:" + stopw.ElapsedMilliseconds + "异常信息::" + errMst);
                                if (stopw.ElapsedMilliseconds > 5000)
                                {
                                    return false;
                                }
                            }
                            Thread.Sleep(1000);
                        }

                    }
                    if (imgs.Count != recipeData.lightConfig.GetLightCount(OPTC.LightGroupType.正检) || imgs.Count == 0)
                    {
                        return false;
                    }

                    int matchIndex;
                    if (VisionInspectPlat.GetMatchModelImageIndex(out matchIndex))
                    {
                        if (E_ShowImage != null)
                        {
                            E_ShowImage(imgs[matchIndex]);
                        }
                        double focusValue = 0;
                        ImageAutoFocus.GetFocusValue(imgs[matchIndex], HW.Instance.basicParam.AutoFocusType, 5, 5, ref focusValue);

                        if (HW.Instance.basicParam.PassFocusValue < focusValue)
                        {
                            Log.Info("图像清晰度通过:" + focusValue);
                            result = true;
                            break;
                        }
                        else
                        {
                            Log.Debug("图像清晰度不达标:" + focusValue + ",等待中");
                            Thread.Sleep(5000);
                            result = false;
                            count++;
                        }
                    }
                 

                } while (HW.Instance.basicParam.DefinitionCount > count);

                foreach (HObject item in imgs)
                {
                    item.Dispose();
                }
                imgs.Clear();

                return result;
            }
            catch (Exception ex)
            {
                //角度已经满足要求退出
                Log.Error("衬底角度检测异常");
                Log.Exception(ex);
                return false;
            }
        }


        #region 子方法
        public bool GetLineAngle(HObject img, bool isOutline, AutoRotateCorrectParam param, List<AutoRotateCorrectParam.WaferAlignData> waferAlignDatas, out HTuple phi)
        {
            bool result = false;
            phi = new HTuple();
            HObject grayImg;
            HObject scaleImage;
            HObject aimRegion;
            HObject tranRegion;
            HObject tranRegion2;
            HObject emptyRegion;

            HOperatorSet.GenEmptyObj(out grayImg);
            HOperatorSet.GenEmptyObj(out scaleImage);
            HOperatorSet.GenEmptyObj(out aimRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out tranRegion2);
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            HTuple isEqual = new HTuple();
            HTuple radPhi = new HTuple();

            try
            {
                scaleImage.Dispose();
                Dealmg(img, param, out scaleImage);

                switch (param.inspectMeth)
                {
                    case AutoRotateCorrectParam.InspectMeth.拟合线:
                        #region 拟合线
                        try
                        {
                            HTuple imgWidth, imgHeight;
                            HTuple MeasureHandle = new HTuple();
                            HTuple row, col, area, recphi, recLength1, recLength2;
                            HTuple RowEdge = new HTuple(), ColEdge = new HTuple(), Amplitude = new HTuple(), distance = new HTuple();
                            HTuple LineRow1, LineCol1, LineRow2, LineCol2, nr, nc, dist;
                            HObject pointCountor = new HObject();
                            HObject Line;

                            HOperatorSet.GetImageSize(scaleImage, out imgWidth, out imgHeight);
                            aimRegion.Dispose();
                            double ClipWidth;
                            GenFindLineMeaRec(param, out aimRegion, out ClipWidth);
                            if (isOutline)
                            {
                                waferAlignDatas.Add(new AutoRotateCorrectParam.WaferAlignData("找点矩形", aimRegion.Clone()));
                            }

                            HOperatorSet.AreaCenter(aimRegion, out area, out row, out col);
                            HOperatorSet.TupleGenConst(row.Length, param.FindLineRecPhi, out recphi);
                            HOperatorSet.TupleGenConst(row.Length, param.FindLineRecLength1, out recLength1);
                            HOperatorSet.TupleGenConst(row.Length, ClipWidth, out recLength2);

                            HTuple MeaRow = new HTuple(), MeaCol = new HTuple();
                            for (int i = 0; i < row.Length; i++)
                            {
                                MeasureHandle.Dispose();
                                HOperatorSet.GenMeasureRectangle2(row[i], col[i], recphi[i], recLength1[i], recLength2[i], imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);
                                RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
                                HOperatorSet.MeasurePos(scaleImage, MeasureHandle, param.Sigma, param.ThresholdValue, param.transition.ToString(), param.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);
                                if (RowEdge.Length > 0)
                                {
                                    HTuple tran;
                                    HOperatorSet.TupleConcat(MeaRow, RowEdge[RowEdge.Length - 1], out tran);
                                    MeaRow.Dispose();
                                    MeaRow = tran;

                                    HTuple tran1;
                                    HOperatorSet.TupleConcat(MeaCol, ColEdge[ColEdge.Length - 1], out tran1);
                                    MeaCol.Dispose();
                                    MeaCol = tran1;
                                }
                            }

                            if (param.UsePointFilter)
                            {
                                HObject tranFilter;
                                HObject tranFilter2;
                                HObject imgReduced;
                                HObject inspectArea;
                                HTuple userThreshold;


                                HOperatorSet.GenRectangle2(out inspectArea, param.FindLineRecRow, param.FindLineRecColumn, param.FindLineRecPhi, param.FindLineRecLength1, param.FindLineRecLength2);
                                HOperatorSet.ReduceDomain(scaleImage, inspectArea, out imgReduced);

                                HOperatorSet.BinaryThreshold(imgReduced, out tranFilter, "max_separability", "dark", out userThreshold);
                                HOperatorSet.Connection(tranFilter, out tranFilter2);
                                tranFilter.Dispose();
                                HOperatorSet.SelectShapeStd(tranFilter2, out tranFilter, "max_area", 70);
                                tranFilter2.Dispose();
                                HOperatorSet.DilationCircle(tranFilter, out tranFilter2, param.FilterAreaDilaSize);
                                if (isOutline)
                                {
                                    waferAlignDatas.Add(new AutoRotateCorrectParam.WaferAlignData("点提取范围", tranFilter2.Clone()));
                                }
                                if (MeaRow.Length > 0)
                                {
                                    HTuple index = new HTuple();
                                    for (int i = 0; i < MeaRow.Length; i++)
                                    {
                                        index.Dispose();
                                        HOperatorSet.TestRegionPoint(tranFilter2, MeaRow[i], MeaCol[i], out index);
                                        if (index != 1)
                                        {
                                            MeaRow = MeaRow.TupleRemove(i);
                                            MeaCol = MeaCol.TupleRemove(i);
                                            i--;
                                        }
                                    }
                                    index.Dispose();
                                }
                                tranFilter.Dispose();
                                tranFilter2.Dispose();
                                userThreshold.Dispose();
                                inspectArea.Dispose();
                                imgReduced.Dispose();
                            }
                            if (isOutline)
                            {
                                HObject pointRegion;
                                HOperatorSet.GenCrossContourXld(out pointRegion, MeaRow, MeaCol, 5, 90);
                                waferAlignDatas.Add(new AutoRotateCorrectParam.WaferAlignData("边缘点", pointRegion));
                            }

                            pointCountor.Dispose();
                            HOperatorSet.GenContourPolygonXld(out pointCountor, MeaRow, MeaCol);
                            if (isOutline)
                            {
                                waferAlignDatas.Add(new AutoRotateCorrectParam.WaferAlignData("点初线", pointCountor.Clone()));
                            }

                            HOperatorSet.FitLineContourXld(pointCountor, "tukey", -1, MeaRow.Length / param.IgnoreNum, 5, 2, out LineRow1, out LineCol1, out LineRow2, out LineCol2, out nr, out nc, out dist);
                            HOperatorSet.GenRegionLine(out Line, LineRow1, LineCol1, LineRow2, LineCol2);
                            if (isOutline)
                            {
                                waferAlignDatas.Add(new RecipeLibrary.AutoRotateCorrectParam.WaferAlignData("线", Line.Clone()));
                            }

                            radPhi.Dispose();
                            HOperatorSet.RegionFeatures(Line, "phi", out radPhi);
                            phi.Dispose();
                            HOperatorSet.TupleDeg(radPhi, out phi);
                            result = true;

                            imgWidth.Dispose();
                            imgHeight.Dispose();
                            MeasureHandle.Dispose();

                            row.Dispose();
                            col.Dispose();
                            area.Dispose();
                            RowEdge.Dispose();
                            ColEdge.Dispose();
                            Amplitude.Dispose();
                            distance.Dispose();
                            LineRow1.Dispose();
                            LineRow2.Dispose();
                            LineCol1.Dispose();
                            LineCol2.Dispose();
                            nr.Dispose();
                            nc.Dispose();
                            dist.Dispose();
                            pointCountor.Dispose();
                            Line.Dispose();
                        }
                        catch (Exception ex)
                        {
                            Log.Error("平边斜拟合线异常");
                            Log.Exception(ex);
                        }
                        #endregion
                        break;
                    case AutoRotateCorrectParam.InspectMeth.二值化提取线:
                        #region 二值化
                        aimRegion.Dispose();
                        HOperatorSet.Threshold(scaleImage, out aimRegion, param.ThresMin, param.ThresMax);
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            tranRegion.Dispose();
                            HOperatorSet.Connection(aimRegion, out tranRegion);
                            aimRegion.Dispose();
                            HOperatorSet.SelectShape(tranRegion, out aimRegion, (new HTuple("height")).TupleConcat("width"), "or", (new HTuple(param.Length)).TupleConcat(param.Length), (new HTuple(99999999)).TupleConcat(99999999));
                            tranRegion.Dispose();
                            HOperatorSet.SelectShapeStd(aimRegion, out tranRegion, "max_area", 70);
                            aimRegion.Dispose();
                            HOperatorSet.FillUp(tranRegion, out aimRegion);
                            tranRegion.Dispose();
                            HOperatorSet.OpeningRectangle1(aimRegion, out tranRegion, param.openingWidthSize, param.openingHeightSize);
                            aimRegion.Dispose();
                            HOperatorSet.ShapeTrans(tranRegion, out aimRegion, "convex");
                            tranRegion2.Dispose();
                            HOperatorSet.ShapeTrans(aimRegion, out tranRegion2, "rectangle2");
                            radPhi.Dispose();
                            HOperatorSet.RegionFeatures(tranRegion2, "phi", out radPhi);
                            phi.Dispose();
                            HOperatorSet.TupleDeg(radPhi, out phi);
                            result = true;
                        }
                        else
                        {
                            phi = -1;
                            result = false;
                        }

                        #endregion
                        break;
                    default:
                        break;
                }
                return result;
            }
            catch (Exception ex)
            {
                Log.Error("衬底角度获取异常");
                Log.Exception(ex);
                return false;
            }
            grayImg.Dispose();
            scaleImage.Dispose();
            aimRegion.Dispose();
            tranRegion.Dispose();
            tranRegion2.Dispose();
            emptyRegion.Dispose();
            isEqual.Dispose();
            radPhi.Dispose();
        }

        public void GenFindLineMeaRec(AutoRotateCorrectParam param, out HObject ClipRegion, out double ClipWidth)
        {
            ClipRegion = new HObject();
            ClipWidth = 10;
            try
            {
                HTuple Hmat2D;
                HObject aimRegion, rotateRegion, partRec;
                HOperatorSet.GenRectangle2(out aimRegion, param.FindLineRecRow, param.FindLineRecColumn, param.FindLineRecPhi, param.FindLineRecLength1, param.FindLineRecLength2);
                HOperatorSet.VectorAngleToRigid(param.FindLineRecRow, param.FindLineRecColumn, param.FindLineRecPhi, param.FindLineRecRow, param.FindLineRecColumn, 0, out Hmat2D);
                HOperatorSet.AffineTransRegion(aimRegion, out rotateRegion, Hmat2D, "nearest_neighbor");
                ClipWidth = (param.FindLineRecLength2 * 2) / param.CailberNum;
                HOperatorSet.PartitionRectangle(rotateRegion, out partRec, (param.FindLineRecLength1 + 1) * 2, ClipWidth);
                Hmat2D.Dispose();
                HOperatorSet.VectorAngleToRigid(param.FindLineRecRow, param.FindLineRecColumn, 0, param.FindLineRecRow, param.FindLineRecColumn, param.FindLineRecPhi, out Hmat2D);
                aimRegion.Dispose();
                HOperatorSet.AffineTransRegion(partRec, out ClipRegion, Hmat2D, "nearest_neighbor");
            }
            catch (Exception ex)
            {
                Log.Info("平边检测,生成测量矩形异常");
                Log.Exception(ex);
            }


        }

        public void Dealmg(HObject img, RecipeLibrary.AutoRotateCorrectParam param, out HObject DealImg)
        {
            DealImg = new HObject();

            HObject grayImg;
            HOperatorSet.Rgb1ToGray(img, out grayImg);
            HObject tranImg;

            DealImg.Dispose();
            HOperatorSet.ScaleImage(grayImg, out tranImg, param.ScaleMult, param.ScaleAdd);
            HOperatorSet.GrayClosingRect(tranImg, out DealImg, param.GrayClosingSize, param.GrayClosingSize);
            tranImg.Dispose();
            grayImg.Dispose();
        }
        #endregion
        
    }
}
