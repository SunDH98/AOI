using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.ComponentModel;
using System.Windows.Forms;
using CameraFactory;
using OPTC;
using System.IO;

namespace PrescanPlat
{
    public class FindWaferMeth
    {

        public FindWaferParam param = new FindWaferParam();
        public void Work(HObject img, ref ShotLocaMes shotLocaMes,out List<FindWaferData> data)
        {
            data = new List<FindWaferData>();
            HTuple rowNum = new HTuple();
            HTuple colNum = new HTuple();
            HTuple scanWidth = new HTuple();
            HTuple scanHeight = new HTuple();
            HTuple isEqual = new HTuple();

            HObject emptyRegion;
            HObject scanArea;

          
            HOperatorSet.GenEmptyObj(out scanArea);
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            shotLocaMes.WaferArea.Dispose(); 
            GetWaferArea(img,ref data, ref shotLocaMes);
            scanWidth.Dispose(); scanHeight.Dispose();
            HOperatorSet.GetImageSize(img, out scanWidth, out scanHeight);
          
            shotLocaMes.ImageWidth = scanWidth;
            shotLocaMes.ImageHeight = scanHeight;
            shotLocaMes.EnableBestLocalJudge = param.EnableBestLocan;
            shotLocaMes.BestLocalOffset = param.BestLocanOffset;

            rowNum.Dispose();
            colNum.Dispose();
            scanWidth.Dispose();
            scanHeight.Dispose();
            isEqual.Dispose();


            emptyRegion.Dispose();
            scanArea.Dispose();
        }


        public void GetWaferArea(HObject img, ref List<FindWaferData> data, ref ShotLocaMes locaMes)
        {
            HTuple isEqual = new HTuple();
            HTuple Area = new HTuple();


            HObject emptyRegion;
            HObject waferRegion;
            HObject tranRegion;
            HObject tranRegion1;


            HOperatorSet.GenEmptyRegion(out emptyRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out tranRegion1);
            HOperatorSet.GenEmptyObj(out waferRegion);



            tranRegion1.Dispose();
            HOperatorSet.Threshold(img, out tranRegion1, param.ThresMin, param.ThresMax);
            data.Add(new FindWaferData("提取区域", tranRegion1.Clone()));
            tranRegion.Dispose();
            HOperatorSet.ClosingCircle(tranRegion1, out tranRegion, param.ClosingSize);
            waferRegion.Dispose();
            HOperatorSet.GenCircle(out waferRegion, locaMes.WaferPlatCenterRow, locaMes.WaferPlatCenterCol, param.WaferPassArea);
            data.Add(new FindWaferData("有效区域", waferRegion.Clone()));
            tranRegion1.Dispose();
            HOperatorSet.Intersection(waferRegion, tranRegion, out tranRegion1);

            tranRegion.Dispose();
            HOperatorSet.Connection(tranRegion1, out tranRegion);
            HTuple selectFeature = new HTuple("row").TupleConcat(new HTuple("column"));
            HTuple paramMin = new HTuple(locaMes.WaferPlatCenterRow - param.WaferCenterRowArea).TupleConcat(new HTuple(locaMes.WaferPlatCenterCol - param.WaferCenterColArea));
            HTuple paramMax = new HTuple(locaMes.WaferPlatCenterRow + param.WaferCenterRowArea).TupleConcat(new HTuple(locaMes.WaferPlatCenterCol + param.WaferCenterColArea));
            waferRegion.Dispose();
            HOperatorSet.GenRectangle1(out waferRegion, locaMes.WaferPlatCenterRow - param.WaferCenterRowArea, locaMes.WaferPlatCenterCol - param.WaferCenterColArea, locaMes.WaferPlatCenterRow + param.WaferCenterRowArea, locaMes.WaferPlatCenterCol + param.WaferCenterColArea);

            data.Add(new FindWaferData("筛选有效区域", waferRegion.Clone()));

            tranRegion1.Dispose();
            HOperatorSet.SelectShape(tranRegion, out tranRegion1, selectFeature, "and", paramMin, paramMax);
            isEqual.Dispose();
            HOperatorSet.TestEqualRegion(tranRegion1, emptyRegion, out isEqual);
            if (isEqual.Length != 0 && isEqual != 1)
            {
                data.Add(new FindWaferData("筛选后区域", tranRegion1.Clone()));
                locaMes.WaferArea.Dispose();
                if (param.ScanAreaDila > 0)
                {
                    HOperatorSet.DilationCircle(tranRegion1, out locaMes.WaferArea, param.ScanAreaDila + 0.5);
                   
                }
                else
                {
                    locaMes.WaferArea = tranRegion1;
                }
                HObject tran;
                HOperatorSet.Union1(locaMes.WaferArea, out tran);
                locaMes.WaferArea.Dispose();
                locaMes.WaferArea = tran;

                data.Add(new FindWaferData("晶元区域", locaMes.WaferArea.Clone()));
            }
            else
            {
                HOperatorSet.GenEmptyRegion(out locaMes.WaferArea);
                data.Add(new FindWaferData("无获取的扫描区域", tranRegion1));
            }


            isEqual.Dispose();
            Area.Dispose();

            selectFeature.Dispose();
            paramMin.Dispose();
            paramMax.Dispose();
            emptyRegion.Dispose();
            waferRegion.Dispose();
            tranRegion.Dispose();
            tranRegion1.Dispose();
        }
     
    }

    public class FindWaferParam
    {
        public LightConfig lightConfig = new LightConfig();

        /// <summary>
        /// 相机视野宽
        /// </summary>
        public int CameraViewWidth;
        /// <summary>
        /// 相机视野高
        /// </summary>
        public int CameraViewHeight;


        [Category("提取参数"), DisplayName("扫描区域放大")]
        public int ScanAreaDila { get; set; } = 2;
        [Category("提取参数"), DisplayName("TMin")]
        public int ThresMin { get; set; } = 0;
        [Category("提取参数"), DisplayName("TMax")]
        public int ThresMax { get; set; } = 50;

        [Category("提取参数"), DisplayName("平滑大小")]
        public int ClosingSize { get; set; } = 10;

        [Category("提取参数"), DisplayName("料片行偏差范围")]
        public double WaferCenterRowArea { get; set; } = 200;
        [Category("提取参数"), DisplayName("料片列偏差范围")]
        public double WaferCenterColArea { get; set; } = 200;
        [Category("提取参数"), DisplayName("晶圆有效范围")]
        public int WaferPassArea { get; set; } = 50;

        [Category("最适位置提取参数"), DisplayName("启用最适位置校准")]
        public bool EnableBestLocan { get; set; } = false;
        [Category("最适位置提取参数"), DisplayName("校准补偿")]
        public int BestLocanOffset { get; set; } = 0;



        [Category("提取参数"), DisplayName("边缘允许误差")]
        public int AllowBoderDist { get; set; } = 10;

    }


    public class ShotLocaMes
    {
        public double WaferPlatCenterRow { get; set; }
        public double WaferPlatCenterCol { get; set; }

        public double MainAxisRow { get; set; }
        public double MainAxisCol { get; set; }

        public int AxisRowIndex { get; set; } = 0;
    
        public int AxisColumnIndex { get; set; } = 0;
        public double PreScanAxisRow { get; set; }
        public double PreScanAxisCol { get; set; }

        public double AxisDiffRow { get; set; }
        public double AxisDiffCol { get; set; }

        public double ImageWidth { get; set; }
        public double ImageHeight { get; set; }
        public double CameraPixelMM { get; set; }

        public double mainRowStepMM { get; set; }
        public double mainColStepMM { get; set; }
      
        public double preScanRowStepMM { get; set; }
        public double preScanColStepMM { get; set; }

        public double mainHeightMM { get; set; }
        public double mainWidthMM { get; set; }
        public double preScanHeightMM { get; set; }
        public double preScanWidthMM { get; set; }

        public string SavePreScanImage { get; set; }


        public bool EnableSavePrescanDealImage { get; set; }


        public bool EnableBestLocalJudge { get; set; } = false;
        public int BestLocalOffset { get; set; } = 0;
        public int UpBorderDist = -1;
        public int RightBorderDist = -1;



        //获取到的晶元位置。
        public HObject WaferArea = new HObject();

        public List<PublicFuctionMeth.ScanShotPoint> shotPoints = new List<PublicFuctionMeth.ScanShotPoint>();

        public bool CalShotPoints(List<PublicFuctionMeth.ScanShotPoint> scanShotPoint,out string mes)
        {
            mes = "";
            HObject TranArea = new HObject();
            HObject coverRegion = new HObject();
            HObject intersecRegion = new HObject();
            HObject emptyRegion = new HObject();

            HTuple isEqual = new HTuple();
            HTuple area = new HTuple();
            HOperatorSet.GenEmptyRegion(out emptyRegion);
            HOperatorSet.GenEmptyObj(out TranArea);
            HOperatorSet.GenEmptyObj(out coverRegion);
            HOperatorSet.GenEmptyObj(out intersecRegion);
            foreach (PublicFuctionMeth.ScanShotPoint item in scanShotPoint)
            {
                item.Init();
            }

            try
            {
                preScanRowStepMM = Convert.ToInt16(mainRowStepMM / CameraPixelMM);
                preScanColStepMM = Convert.ToInt16(mainColStepMM / CameraPixelMM);

                preScanHeightMM = Convert.ToInt16(mainHeightMM / CameraPixelMM);
                preScanWidthMM = Convert.ToInt16(mainWidthMM / CameraPixelMM);

                double judgeRow, judgeCol;
                int LocaRow, locaCol;
                int recPoint1Row, recPoint2Row, recPoint1Col, recPoint2Col;
       
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(WaferArea, emptyRegion, out isEqual);
             
                if (isEqual.Length > 0 && isEqual != 1)
                {
                    if (EnableBestLocalJudge)
                    {
                        GetWaferCoverRegion(scanShotPoint, out coverRegion);
                        if (!JudgeBestLocal(scanShotPoint, coverRegion, out mes))
                        {
                            mes += "预扫获取最佳位置为空,请检查预扫参数";
                            return false;
                        }
                        foreach (PublicFuctionMeth.ScanShotPoint item in scanShotPoint)
                        {
                            item.Use = true;

                            judgeRow = item.FinalAxisRow - AxisDiffRow;
                            judgeCol = item.FinalAxisColumn - AxisDiffCol;

                            LocaRow = Convert.ToInt32((judgeRow - PreScanAxisRow) / CameraPixelMM);
                            locaCol = Convert.ToInt32((judgeCol - PreScanAxisCol) / CameraPixelMM);

                            item.ImageRowPre = Convert.ToInt32(ImageHeight / 2 - LocaRow);
                            item.ImageColPre = Convert.ToInt32(ImageWidth / 2 + locaCol);

                            recPoint1Row = Convert.ToInt32(item.ImageRowPre - (preScanRowStepMM / 2));
                            recPoint2Row = Convert.ToInt32(item.ImageRowPre + (preScanRowStepMM / 2));

                            recPoint1Col = Convert.ToInt32(item.ImageColPre - (preScanColStepMM / 2));
                            recPoint2Col = Convert.ToInt32(item.ImageColPre + (preScanColStepMM / 2));

                            TranArea.Dispose();
                            HOperatorSet.GenRectangle1(out TranArea, recPoint1Row + BestLocalOffset, recPoint1Col + BestLocalOffset, recPoint2Row - BestLocalOffset, recPoint2Col - BestLocalOffset);


                            intersecRegion.Dispose();
                            HOperatorSet.Intersection(WaferArea, TranArea, out intersecRegion);
                            area.Dispose();
                            HOperatorSet.RegionFeatures(intersecRegion, "area", out area);

                            if (area.Length > 0 && area.D == 0)
                            {
                                item.Use = false;
                            }
                           
                        }
                    }
                    else
                    {
                        foreach (PublicFuctionMeth.ScanShotPoint item in scanShotPoint)
                        {
                            item.Use = true;

                            judgeRow = item.SnapAxisRow - AxisDiffRow;
                            judgeCol = item.SnapAxisCol - AxisDiffCol;

                            LocaRow = Convert.ToInt32((judgeRow - PreScanAxisRow) / CameraPixelMM);
                            locaCol = Convert.ToInt32((judgeCol - PreScanAxisCol) / CameraPixelMM);

                            item.ImageRowPre = Convert.ToInt32(ImageHeight / 2 - LocaRow);
                            item.ImageColPre = Convert.ToInt32(ImageWidth / 2 + locaCol);

                            recPoint1Row = Convert.ToInt32(item.ImageRowPre - (preScanRowStepMM / 2));
                            recPoint2Row = Convert.ToInt32(item.ImageRowPre + (preScanRowStepMM / 2));

                            recPoint1Col = Convert.ToInt32(item.ImageColPre - (preScanColStepMM / 2));
                            recPoint2Col = Convert.ToInt32(item.ImageColPre + (preScanColStepMM / 2));

                            TranArea.Dispose();
                            HOperatorSet.GenRectangle1(out TranArea, recPoint1Row + BestLocalOffset, recPoint1Col + BestLocalOffset, recPoint2Row - BestLocalOffset, recPoint2Col - BestLocalOffset);


                            intersecRegion.Dispose();
                            HOperatorSet.Intersection(WaferArea, TranArea, out intersecRegion);
                            area.Dispose();
                            HOperatorSet.RegionFeatures(intersecRegion, "area", out area);

                            if (area.Length > 0 && area.D == 0)
                            {
                                item.Use = false;
                            }
                        
                        }
                    }
                    return true;
                }
                else
                {
                    mes += "预扫获取晶元区域为空,请检查预扫参数";
                    return false;
                }
            }
            catch (Exception ex)
            {
                mes += "预扫获取晶元区域流程出现异常";
                return false;
            }
            finally
            {
                TranArea.Dispose();
                intersecRegion.Dispose();
                emptyRegion.Dispose();
            }


        }

        public void GetWaferCoverRegion(List<PublicFuctionMeth.ScanShotPoint> scanShotPoint,out HObject coverRegion)
        {
            HObject TranArea;
            HObject intersecRegion;

            HOperatorSet.GenEmptyObj(out coverRegion);
            HOperatorSet.GenEmptyObj(out TranArea);
            HOperatorSet.GenEmptyObj(out intersecRegion);

            HTuple area = new HTuple();

            double judgeRow, judgeCol;
            int LocaRow, locaCol;
            int recPoint1Row, recPoint2Row, recPoint1Col, recPoint2Col;

            foreach (PublicFuctionMeth.ScanShotPoint item in scanShotPoint)
            {
                judgeRow = item.SnapAxisRow - AxisDiffRow;
                judgeCol = item.SnapAxisCol - AxisDiffCol;

                LocaRow = Convert.ToInt32((judgeRow - PreScanAxisRow) / CameraPixelMM);
                locaCol = Convert.ToInt32((judgeCol - PreScanAxisCol) / CameraPixelMM);

                item.ImageRowPre = Convert.ToInt32(ImageHeight / 2 - LocaRow);
                item.ImageColPre = Convert.ToInt32(ImageWidth / 2 + locaCol);

                recPoint1Row = Convert.ToInt32(item.ImageRowPre - (preScanRowStepMM / 2));
                recPoint2Row = Convert.ToInt32(item.ImageRowPre + (preScanRowStepMM / 2));

                recPoint1Col = Convert.ToInt32(item.ImageColPre - (preScanColStepMM / 2));
                recPoint2Col = Convert.ToInt32(item.ImageColPre + (preScanColStepMM / 2));

                TranArea.Dispose();
                HOperatorSet.GenRectangle1(out TranArea, recPoint1Row, recPoint1Col, recPoint2Row, recPoint2Col);


                intersecRegion.Dispose();
                HOperatorSet.Intersection(WaferArea, TranArea, out intersecRegion);
                area.Dispose();
                HOperatorSet.RegionFeatures(intersecRegion, "area", out area);

                if (!(area.Length > 0 && area.D == 0))
                {
                    HObject tran;
                    HOperatorSet.Union2(coverRegion, TranArea, out tran);
                    coverRegion.Dispose();
                    coverRegion = tran;
                }
        
            }
            TranArea.Dispose();
            intersecRegion.Dispose();
            area.Dispose();

        }

    

        public void ManagerShotPointsRegion(List<PublicFuctionMeth.ScanShotPoint> scanShotPoint,out HObject coverRegion,out HObject emptyRegion)
        {
            double judgeRow, judgeCol;
            int LocaRow, locaCol;
            int recPoint1Row, recPoint2Row, recPoint1Col, recPoint2Col;
            HOperatorSet.GenEmptyObj(out coverRegion);
            HOperatorSet.GenEmptyObj(out emptyRegion);

            foreach (PublicFuctionMeth.ScanShotPoint item in scanShotPoint)
            {
              
                judgeRow = item.FinalAxisRow - AxisDiffRow;
                judgeCol = item.FinalAxisColumn - AxisDiffCol;

                LocaRow = Convert.ToInt32((judgeRow - PreScanAxisRow) / CameraPixelMM);
                locaCol = Convert.ToInt32((judgeCol - PreScanAxisCol) / CameraPixelMM);


                item.ImageRowPre = Convert.ToInt32(ImageHeight / 2 - LocaRow);
                item.ImageColPre = Convert.ToInt32(ImageWidth / 2 + locaCol);

                recPoint1Row = Convert.ToInt32(item.ImageRowPre - (preScanRowStepMM / 2));
                recPoint2Row = Convert.ToInt32(item.ImageRowPre + (preScanRowStepMM / 2));

                recPoint1Col = Convert.ToInt32(item.ImageColPre - (preScanColStepMM / 2));
                recPoint2Col = Convert.ToInt32(item.ImageColPre + (preScanColStepMM / 2));

                HObject tran;
                HOperatorSet.GenRectangle1(out tran, recPoint1Row, recPoint1Col, recPoint2Row, recPoint2Col);
                if (item.Use)
                {
                
                    HObject tran1;
                    HOperatorSet.ConcatObj(coverRegion, tran, out tran1);
                    coverRegion.Dispose();
                    coverRegion = tran1;
                    tran.Dispose();
                }
                else
                {
                    HObject tran1;
                    HOperatorSet.ConcatObj(emptyRegion, tran, out tran1);
                    emptyRegion.Dispose();
                    emptyRegion = tran1;
                    tran.Dispose();
                }
             
            }
        
        }

        public void ManagerShotPointsRegion(PublicFuctionMeth.ScanShotPoint scanShotPoint, out HObject coverRegion)
        {
            double judgeRow, judgeCol;
            int LocaRow, locaCol;
            int recPoint1Row, recPoint2Row, recPoint1Col, recPoint2Col;
            HOperatorSet.GenEmptyObj(out coverRegion);




            judgeRow = scanShotPoint.FinalAxisRow - AxisDiffRow;
            judgeCol = scanShotPoint.FinalAxisColumn - AxisDiffCol;

            LocaRow = Convert.ToInt32((judgeRow - PreScanAxisRow) / CameraPixelMM);
            locaCol = Convert.ToInt32((judgeCol - PreScanAxisCol) / CameraPixelMM);


            scanShotPoint.ImageRowPre = Convert.ToInt32(ImageHeight / 2 - LocaRow);
            scanShotPoint.ImageColPre = Convert.ToInt32(ImageWidth / 2 + locaCol);

            recPoint1Row = Convert.ToInt32(scanShotPoint.ImageRowPre - (mainWidthMM / 2));
            recPoint2Row = Convert.ToInt32(scanShotPoint.ImageRowPre + (mainWidthMM / 2));

            recPoint1Col = Convert.ToInt32(scanShotPoint.ImageColPre - (mainHeightMM / 2));
            recPoint2Col = Convert.ToInt32(scanShotPoint.ImageColPre + (mainHeightMM / 2));

            HObject tran;
            HOperatorSet.GenRectangle1(out tran, recPoint1Row, recPoint1Col, recPoint2Row, recPoint2Col);


            HObject tran1;
            HOperatorSet.ConcatObj(coverRegion, tran, out tran1);
            coverRegion.Dispose();
            coverRegion = tran1;
            tran.Dispose();


        }




        public void RotateWafer(double angle)
        {
            HTuple HomMat2D = new HTuple();
            HTuple HomMat2DRotate = new HTuple();
            HomMat2D.Dispose();
            HOperatorSet.HomMat2dIdentity(out HomMat2D);
            HomMat2DRotate.Dispose();
            HOperatorSet.HomMat2dRotate(HomMat2D, angle, WaferPlatCenterRow, WaferPlatCenterCol, out HomMat2DRotate);
            HObject tran;
            HOperatorSet.AffineTransRegion(WaferArea, out tran, HomMat2D, "nearest_neighbor");
            WaferArea.Dispose();
            WaferArea = tran;
        }

        public void SaveDealImage(HObject img, HObject coverRegion,string path, List<PublicFuctionMeth.ScanShotPoint> scanShotPoint)
        {
           
            HTuple imageWidth, imageHeight, WindowsHandle;
            HOperatorSet.GetImageSize(img, out imageWidth, out imageHeight);
            HOperatorSet.OpenWindow(0, 0, imageWidth, imageHeight, 0, "buffer", "", out WindowsHandle);
            HOperatorSet.SetPart(WindowsHandle, 0, 0, imageHeight, imageWidth);
            HOperatorSet.DispObj(img, WindowsHandle);//显示图片
            HOperatorSet.SetDraw(WindowsHandle, "margin");
            HOperatorSet.SetColor(WindowsHandle, "blue");
            HTuple font;
            HOperatorSet.QueryFont(WindowsHandle, out font);
            HOperatorSet.SetFont(WindowsHandle, "仿宋_GB2312-Bold-15");
         
            HOperatorSet.DispObj(coverRegion, WindowsHandle);
            string text; 
            foreach (var item in scanShotPoint)
            {
                if (item.Use)
                {
                    text = "Index:" + item.Index + "||R:" + item.Row + "||C:" + item.Col;
                    HOperatorSet.DispText(WindowsHandle, text, "image", item.ImageRowPre, item.ImageColPre, "red", new HTuple(), new HTuple());
                }
            }

            HObject dumpImage;
            HOperatorSet.DumpWindowImage(out dumpImage, WindowsHandle);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            HOperatorSet.WriteImage(dumpImage,"bmp", 0, path + "\\PrescanDealImage.bmp");
            HOperatorSet.CloseWindow(WindowsHandle);


            imageWidth.Dispose();
            imageHeight.Dispose();
            WindowsHandle.Dispose();
            font.Dispose();
            dumpImage.Dispose();
        }

        public bool JudgeBestLocal(List<PublicFuctionMeth.ScanShotPoint> scanShotPoint, HObject coverRegion,out string mes)
        {
            mes = "";
            HObject tranRegion = new HObject();
            HObject emptyRegion = new HObject();
            HObject borderLine = new HObject();

            HTuple isEqual = new HTuple();
            HTuple rows = new HTuple();
            HTuple columns = new HTuple();
            HTuple area = new HTuple();
            HTuple distMin = new HTuple();

            HOperatorSet.GenEmptyRegion(out emptyRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out borderLine);
            try
            {
                HOperatorSet.ShapeTrans(coverRegion, out tranRegion, "rectangle1");
                rows.Dispose(); columns.Dispose();
                HOperatorSet.GetRegionPolygon(tranRegion, 5, out rows, out columns);
                if (rows.Length == 5)
                {
                    borderLine.Dispose();
                    HOperatorSet.GenRegionLine(out borderLine, rows[0], columns[0], rows[3], columns[3]);
                    distMin.Dispose();
                    HOperatorSet.DistanceRrMinDil(WaferArea, borderLine, out distMin);
                    UpBorderDist = distMin.I;
                    borderLine.Dispose();
                    HOperatorSet.GenRegionLine(out borderLine, rows[2], columns[2], rows[3], columns[3]);
                    distMin.Dispose();
                    HOperatorSet.DistanceRrMinDil(WaferArea, borderLine, out distMin);
                    RightBorderDist = distMin.I;
                }
             

                double rowAxisDiff = UpBorderDist  * CameraPixelMM;
                double colAxisDiff = RightBorderDist * CameraPixelMM;

                foreach (PublicFuctionMeth.ScanShotPoint item in scanShotPoint)
                {
                    item.PreAxisOffsetRow = rowAxisDiff;
                    item.PreAxisOffsetColumn = colAxisDiff;
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += "预扫获取晶元区域流程出现异常";
                return false;
            }
            finally
            {
                tranRegion.Dispose();
                emptyRegion.Dispose();
                borderLine.Dispose();
                isEqual.Dispose();
                rows.Dispose();
                columns.Dispose();
                area.Dispose();
                distMin.Dispose();
            }
        }


        public void Dispose()
        {
            WaferArea.Dispose();
        }
    }

    public class FindWaferData
    {

        public FindWaferData(string name, HObject region)
        {
            Name = name;
            Region.Dispose();
            Region = region;
        }
        public string Name = "";
        public HObject Region = new HObject();

        public void Dispose()
        {
            Region.Dispose();
        }

    }

}
