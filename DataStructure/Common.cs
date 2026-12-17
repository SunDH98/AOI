using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace DataStructure
{
    public class ChipExpandParam
    {
        public ChipExpandParam() { }
        public ChipExpandParam(string name,string bin)
        {
            NGLog = name;
            NGBin = bin;
        }
        public bool isExpand { get; set; } = true;
        public string NGLog { get; set; } = "";
        public string NGBin { get; set; } = "1";
        //连续NG个数
        public uint NGNum { get; set; } = 1;
        public int ExpandNumRow { get; set; } = 0;
        public int ExpandNumCol { get; set; } = 0;
        public bool IsExpandResetBin { get; set; } = false;
        public int ExpandBin { get; set; } = 99;
    }
    public class ExpandParam
    {
        public BindingList<DataStructure.ChipExpandParam> BList_ChipExpands = new BindingList<DataStructure.ChipExpandParam>();
        public bool IsUse = false;
    }
    public class ChipExpandConnection
    {
        public ChipExpandConnection(int row, int col, int label)
        {
            Row = row;
            Col = col;
            Label = label;
            //Bin = bin;
        }
        public ChipExpandConnection(int row, int col, int bin, int label)
        {
            Row = row;
            Col = col;
            Label = label;
            Bin = bin;
        }
        public int Row = 0;
        public int Col = 0;
        public int Label = 0;
        public int Bin = 0;
    }
    public class CChipExpand
    {
        [XmlIgnore]
        public static string paramFileName = "ChipExpandParam.xml";
        [XmlIgnore]
        public  string paramFileDir = "D:\\";
        [XmlIgnore]
        public  string paramFilePath = "D:\\ChipExpandParam.xml";
       
        public ExpandParam expandParam = new ExpandParam();
      
    
        public bool ChipNGExpand(List<ChipInfo> chipInfos, out List<ChipInfo> AfterexpandChip, ref string errorMsg)
        {
            AfterexpandChip = new List<ChipInfo>();
            bool ret = true;
            if(!expandParam.IsUse)
            {
                AfterexpandChip = chipInfos;
                return ret;
            }
            int globalM = 0, globalN = 0;
            try
            {
                //把行列改为二维数组，然后使用遍历的方式进行处理
                int m_wafer_min_row;
                int m_wafer_min_col;
                int m_wafer_max_row;
                int m_wafer_max_col;
                if (chipInfos.Count < 1) { ret = false; return ret; }

                m_wafer_max_row = chipInfos.Select(item => item.m_waferrow).Max();
                m_wafer_max_col = chipInfos.Select(item => item.m_wafercol).Max();
                m_wafer_min_row = chipInfos.Select(item => item.m_waferrow).Min();
                m_wafer_min_col = chipInfos.Select(item => item.m_wafercol).Min();
                int Width = m_wafer_max_col - m_wafer_min_col + 1;
                int Height = m_wafer_max_row - m_wafer_min_row + 1;
                ChipInfo[,] WaferChipinfoArray = new ChipInfo[Height, Width];
                int r, c;
                for (int i = 0; i < chipInfos.Count; i++)
                {
                    r = chipInfos[i].m_waferrow - m_wafer_min_row; //代表列
                    c = chipInfos[i].m_wafercol - m_wafer_min_col; //da
                    if (WaferChipinfoArray[r, c] == null)
                    {
                        WaferChipinfoArray[r, c] = chipInfos[i];
                    }
                }
                List<ChipExpandParam> chipExpandParams = expandParam.BList_ChipExpands.ToList();

                for (int i = 0; i < WaferChipinfoArray.GetLength(0); i++)
                {
                    for(int j =0; j< WaferChipinfoArray.GetLength(1); j++)
                    {
                        ChipInfo chip = WaferChipinfoArray[i, j];
                        if (chip != null && !chip.isExpand)
                        {
                            ChipExpandParam chipExpandParam = chipExpandParams.Find(s => s.isExpand == true && s.ExpandNumRow > 0 && s.ExpandNumCol > 0 && s.NGLog.Equals(chip.WaferErrorLoca));

                            if (chipExpandParam != null)
                            {
                                List<ChipInfo> connectionRegon = new List<ChipInfo>();
                                FindConnectionChip(WaferChipinfoArray, chip, i, j, (int)chipExpandParam.NGNum, m_wafer_min_row, m_wafer_min_col, ref connectionRegon);
                                if(connectionRegon.Count >= chipExpandParam.NGNum)
                                {
                                    int RecordBin = connectionRegon[0].m_Bin;
                                    int ExpandBin = RecordBin;
                                    if (chipExpandParam.IsExpandResetBin)
                                        ExpandBin = (int)chipExpandParam.ExpandBin;
                     
                                    List<ChipInfo> ExpandChipTmp = new List<ChipInfo>();

                                    //外扩完后再把原来Bin值改回原来的
                                    foreach (ChipInfo item in connectionRegon)
                                    {
                                        int rIndex = item.m_waferrow - m_wafer_min_row;
                                        int cIndex = item.m_wafercol - m_wafer_min_col;
                                        int rowMin = rIndex - chipExpandParam.ExpandNumRow;
                                        int rowMax = rIndex + chipExpandParam.ExpandNumRow;
                                        int colMin = cIndex - chipExpandParam.ExpandNumCol;
                                        int colMax = cIndex + chipExpandParam.ExpandNumCol;
                                        for(int m = rowMin; m <= rowMax; m++)
                                        {
                                            if (m < 0 || m >= WaferChipinfoArray.GetLength(0))                                           
                                                continue;                                            
                                            for (int n = colMin; n <= colMax; n++)
                                            {
                                                if (n < 0 || n >= WaferChipinfoArray.GetLength(1))
                                                    continue;
                                                globalM = m;
                                                globalN = n;
                                                ChipInfo expandChip = WaferChipinfoArray[m, n];
                                                if (expandChip != null && expandChip.ExpandLabel != 1)
                                                {
                                                    expandChip.NGRegionColor = item.NGRegionColor;
                                                    expandChip.m_Bin = ExpandBin;
                                                    expandChip.WaferErrorLoca = item.WaferErrorLoca;
                                                    expandChip.isExpand = true;
                                                }
                                            }
                                        }
                                    }
                                }
                                //break;
                            }                                                 
                        }
                    }
                }
                AfterexpandChip = chipInfos;
                #region old
                //List<ChipExpandParam> chipExpandParams = expandParam.BList_ChipExpands.ToList();
                //List<ChipInfo> chips = chipInfos;
                //foreach (ChipExpandParam chipExpandParam in chipExpandParams)
                //{
                //    if (chipExpandParam.isExpand == true && chipExpandParam.ExpandNum > 0)
                //    {
                //        List<ChipInfo> selectChips = chips.FindAll(s => s.WaferErrorLoca == chipExpandParam.NGLog);
                //        List<ChipInfo> ConnectionChips = new List<ChipInfo>();
                //        FindConnectionChip(chips, selectChips, (int)chipExpandParam.NGNum, ref ConnectionChips);

                //        int expandNum = chipExpandParam.ExpandNum;
                //        foreach (ChipInfo chip in ConnectionChips)
                //        {
                //            int row = chip.m_waferrow;
                //            int col = chip.m_wafercol;
                //            int expandBin = chipExpandParam.ExpandBin;
                //            int bin = chip.m_Bin;
                //            bool isExpandBin = chipExpandParam.IsExpandResetBin;
                //            int ngBin = bin;
                //            if (isExpandBin)
                //                ngBin = expandBin;
                //            List<ChipInfo> expandChips = chips.FindAll(s => s.m_waferrow >= row - expandNum && s.m_waferrow <= row + expandNum && s.m_wafercol >= col - expandNum && s.m_wafercol <= col + expandNum);
                //            foreach (ChipInfo var in expandChips)
                //            {
                //                if (/*var.m_waferrow == row && var.m_wafercol == col*/ConnectionChips.Find(s=>s.m_waferrow == var.m_waferrow && s.m_wafercol == var.m_wafercol) != null )
                //                {
                //                    var.m_Bin = bin;//bIn值保持
                //                }     
                //                else
                //                {
                //                    var.NGRegionColor = chip.NGRegionColor;
                //                    var.m_Bin = ngBin;
                //                    var.WaferErrorLoca = chip.WaferErrorLoca;
                //                    var.m_AoiBin = ngBin;
                //                    var.isExpand = true;

                //                }
                //            }
                //        }
                //    }
                //}
                //AfterexpandChip = chips;
                #endregion
            }
            catch (Exception ex)
            {
                ret = false;
                errorMsg += "晶粒外扩异常" + ex.ToString();
            }
            return ret;
        }

        void FindConnectionChip(ChipInfo[,] AllChips, ChipInfo chip,int rowIndex, int colIndex, int chipNum, int waferRowMin, int waferColMin, ref List<ChipInfo> selectChip)
        {
            try
            {
                int count = 1;
                int Curlabel = 0;
                int cnt = 0;
                cnt = 0;
                Queue<ChipInfo> connectionRegion = new Queue<ChipInfo>();
                List<ChipInfo> tmpConnection = new List<ChipInfo>();
                    
                connectionRegion.Enqueue(chip);

                int waferRow = chip.m_waferrow;
                int waferCol = chip.m_wafercol;

                Curlabel++;
                while (connectionRegion.Count != 0)
                {
                    ChipInfo region = connectionRegion.Dequeue();
                    int curR = region.m_waferrow - waferRowMin;
                    int curC = region.m_wafercol - waferColMin;
                    region.ExpandLabel = Curlabel;
                    selectChip.Add(region);

                    cnt++;
                    ChipInfo Upchip = null;
                    ChipInfo RightUpchip = null;
                    ChipInfo Rightchip = null;
                    ChipInfo RightDownchip = null;
                    ChipInfo Downchip = null;
                    ChipInfo LeftDownchip = null;
                    ChipInfo Leftchip = null;
                    ChipInfo LeftUpchip = null;

                    if (curR- 1 >= 0 && curR  <= AllChips.GetLength(0) &&
                        curC >= 0 && curC <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR - 1, curC] != null && AllChips[curR - 1, curC].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR - 1, curC].ExpandLabel != 1 && AllChips[curR - 1, curC].isExpand != true)
                            Upchip = AllChips[curR - 1, curC];
                    }
                    if (curR - 1 >= 0 && curR - 1 <= AllChips.GetLength(0) &&
                        curC + 1 >= 0 && curC + 1 <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR - 1, curC + 1] != null && AllChips[curR - 1, curC + 1].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR - 1, curC + 1].ExpandLabel != 1 && AllChips[curR - 1, curC + 1].isExpand != true)
                            RightUpchip = AllChips[curR - 1, curC + 1];
                    }
                    if (curR >= 0 && curR <= AllChips.GetLength(0) &&
                       curC + 1 >= 0 && curC + 1 <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR, curC + 1] != null && AllChips[curR, curC + 1].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR, curC + 1].ExpandLabel != 1 && AllChips[curR, curC + 1].isExpand != true)
                            Rightchip = AllChips[curR, curC + 1];
                    }
                    if (curR + 1 >= 0 && curR + 1 <= AllChips.GetLength(0) &&
                      curC + 1 >= 0 && curC + 1 <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR + 1, curC + 1] != null && AllChips[curR + 1, curC + 1].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR + 1, curC + 1].ExpandLabel != 1 && AllChips[curR + 1, curC + 1].isExpand != true)
                            RightDownchip = AllChips[curR + 1, curC + 1];
                    }
                    if (curR + 1 >= 0 && curR + 1 <= AllChips.GetLength(0) &&
                      curC >= 0 && curC  <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR + 1, curC ] != null && AllChips[curR + 1, curC].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR + 1, curC].ExpandLabel != 1 && AllChips[curR + 1, curC].isExpand != true)
                            Downchip = AllChips[curR + 1, curC];
                    }
                    if (curR + 1 >= 0 && curR + 1 <= AllChips.GetLength(0) &&
                        curC - 1 >= 0 && curC - 1 <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR + 1, curC - 1] != null && AllChips[curR + 1, curC - 1].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR + 1, curC - 1].ExpandLabel != 1 && AllChips[curR + 1, curC - 1].isExpand != true)
                            LeftDownchip = AllChips[curR + 1, curC - 1];
                    }
                    if (curR >= 0 && curR  <= AllChips.GetLength(0) &&
                        curC - 1 >= 0 && curC - 1 <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR, curC - 1] != null && AllChips[curR , curC - 1].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR , curC - 1].ExpandLabel != 1 && AllChips[curR, curC - 1].isExpand != true)
                            Leftchip = AllChips[curR, curC - 1];
                    }
                    if (curR - 1 >= 0 && curR - 1 <= AllChips.GetLength(0) &&
                        curC - 1 >= 0 && curC - 1 <= AllChips.GetLength(1))
                    {
                        if (AllChips[curR - 1, curC - 1] != null && AllChips[curR - 1, curC - 1].WaferErrorLoca == region.WaferErrorLoca && AllChips[curR - 1, curC - 1].ExpandLabel != 1 && AllChips[curR - 1, curC - 1].isExpand != true)
                            LeftUpchip = AllChips[curR - 1, curC - 1];
                    }
                    if (Upchip != null)
                    {
                        connectionRegion.Enqueue(Upchip);
                        Upchip.ExpandLabel = Curlabel;
                    }
                    if (RightUpchip != null)
                    {
                        connectionRegion.Enqueue(RightUpchip);
                        RightUpchip.ExpandLabel = Curlabel;
                    }
                    if (Rightchip != null)
                    {
                        connectionRegion.Enqueue(Rightchip);
                        Rightchip.ExpandLabel = Curlabel;
                    }
                    if (RightDownchip != null)
                    {
                        connectionRegion.Enqueue(RightDownchip);
                        RightDownchip.ExpandLabel = Curlabel;
                    }

                    if (Downchip != null)
                    {
                        connectionRegion.Enqueue(Downchip);
                        Downchip.ExpandLabel = Curlabel;
                    }
                    if (LeftDownchip != null)
                    {
                        connectionRegion.Enqueue(LeftDownchip);
                        LeftDownchip.ExpandLabel = Curlabel;
                    }
                    if (Leftchip != null)
                    {
                        connectionRegion.Enqueue(Leftchip);
                        Leftchip.ExpandLabel = Curlabel;
                    }
                    if (LeftUpchip != null)
                    {
                        connectionRegion.Enqueue(LeftUpchip);
                        LeftUpchip.ExpandLabel = Curlabel;
                    }
                }
                //if (cnt >= chipNum)
                //    selectChip.Add(item);
            }
            catch (Exception ex)
            {

            }
        }
        public bool ChipNGExpandFromImage(List<ChipInfo> chipInfos, ref string errorMsg)
        {

            bool ret = true;
            if (!expandParam.IsUse)
            {
                return ret;
            }

            HTuple rows = new HTuple();
            HTuple cols = new HTuple();

            try
            {
                //把行列改为二维数组，然后使用遍历的方式进行处理
                int m_wafer_min_row;
                int m_wafer_min_col;
                int m_wafer_max_row;
                int m_wafer_max_col;
                if (chipInfos.Count < 1) { ret = false; return ret; }

                m_wafer_max_row = chipInfos.Select(item => item.m_waferrow).Max();
                m_wafer_max_col = chipInfos.Select(item => item.m_wafercol).Max();
                m_wafer_min_row = chipInfos.Select(item => item.m_waferrow).Min();
                m_wafer_min_col = chipInfos.Select(item => item.m_wafercol).Min();
                int Width = m_wafer_max_col - m_wafer_min_col + 1;
                int Height = m_wafer_max_row - m_wafer_min_row + 1;
                ChipInfo[,] WaferChipinfoArray = new ChipInfo[Height, Width];
                int r, c;
                for (int i = 0; i < chipInfos.Count; i++)
                {
                    r = chipInfos[i].m_waferrow - m_wafer_min_row; //代表列
                    c = chipInfos[i].m_wafercol - m_wafer_min_col; //da
                    if (WaferChipinfoArray[r, c] == null)
                    {
                        WaferChipinfoArray[r, c] = chipInfos[i];
                    }
                }

                List<ExpandMesCol> expandMesCols = new List<ExpandMesCol>();
                List<ChipExpandParam> chipExpandParams = expandParam.BList_ChipExpands.ToList();
                foreach (ChipExpandParam item in chipExpandParams)
                {
                    if (item.isExpand)
                    {
                        ExpandMesCol expandMesCol = new ExpandMesCol();
                        expandMesCol.item = item;
                        for (int i = 0; i < WaferChipinfoArray.GetLength(0); i++)
                        {
                            for (int j = 0; j < WaferChipinfoArray.GetLength(1); j++)
                            {
                                if (WaferChipinfoArray[i, j] != null && WaferChipinfoArray[i, j].WaferErrorLoca == item.NGLog)
                                {
                                    expandMesCol.rows.Add(i);
                                    expandMesCol.cols.Add(j);
                                    expandMesCol.color = WaferChipinfoArray[i, j].NGRegionColor;
                                }
                            }
                        }
                        expandMesCols.Add(expandMesCol);
                    }
                }
                HObject region;
                HObject tran;
                HObject dealRegion;
                HObject diffRegion;
                HOperatorSet.GenEmptyRegion(out dealRegion);
                HOperatorSet.GenEmptyRegion(out diffRegion);
                HOperatorSet.GenEmptyRegion(out region);
                HOperatorSet.GenEmptyRegion(out tran);
                HOperatorSet.SetSystem("clip_region", "false");
                foreach (ExpandMesCol item in expandMesCols)
                {
                    dealRegion.Dispose();
                    HOperatorSet.GenEmptyRegion(out dealRegion);

                    rows.Dispose();
                    rows = new HTuple(item.rows.ToArray());
                    cols.Dispose();
                    cols = new HTuple(item.cols.ToArray());
                    region.Dispose();
                    HOperatorSet.GenRegionPoints(out region, rows, cols);

                    HOperatorSet.Connection(region, out tran);
                    region.Dispose();
                    HOperatorSet.SelectShape(tran, out region, "area", "and", item.item.NGNum, 999999999999999999);


                    if (item.item.ExpandNumRow > 0)
                    {
                        dealRegion.Dispose();
                        HOperatorSet.DilationRectangle1(region, out dealRegion, 1, item.item.ExpandNumRow * 2 + 1);
                        //HOperatorSet.WriteRegion(dealRegion, "D:\\1.hobj");
                        //HOperatorSet.WriteRegion(region, "D:\\12.hobj");
                    }
                    else
                    {
                        HObject tra;
                        HOperatorSet.Union2(region, dealRegion, out tra);
                        dealRegion.Dispose();
                        dealRegion = tra;
                    }
                    if (item.item.ExpandNumCol > 0)
                    {
                        HObject tra;
                        HOperatorSet.DilationRectangle1(dealRegion, out tra, item.item.ExpandNumCol * 2 + 1, 1);
                        dealRegion.Dispose();
                        dealRegion = tra;
                        //HOperatorSet.WriteRegion(dealRegion, "D:\\1.hobj");

                    }
                    tran.Dispose();
                    HOperatorSet.Difference(dealRegion, region, out tran);
                    diffRegion.Dispose();
                    HOperatorSet.Union1(tran, out diffRegion);


                    rows.Dispose();
                    cols.Dispose();
                    HOperatorSet.GetRegionPoints(diffRegion, out rows, out cols);


                    for (int i = 0; i < rows.Length; i++)
                    {
                        if (rows[i] < 0 || rows[i] >= WaferChipinfoArray.GetLength(0))
                        {
                            continue;
                        }
                        if (cols[i] < 0 || cols[i] >= WaferChipinfoArray.GetLength(1))
                        {
                            continue;
                        }

                        if (WaferChipinfoArray[rows[i], cols[i]] != null)
                        {
                            WaferChipinfoArray[rows[i], cols[i]].NGRegionColor = item.color;
                            WaferChipinfoArray[rows[i], cols[i]].WaferErrorLoca = item.item.NGLog;
                            WaferChipinfoArray[rows[i], cols[i]].m_Bin = item.item.ExpandBin;
                            WaferChipinfoArray[rows[i], cols[i]].WaferErrorLocaItem.Add(item.item.NGLog);
                            WaferChipinfoArray[rows[i], cols[i]].WaferErrorLocaBin.Add(item.item.ExpandBin.ToString());

                        }
                    }
                }
                HOperatorSet.SetSystem("clip_region", "true");

                region.Dispose();
                tran.Dispose();
                dealRegion.Dispose();
                diffRegion.Dispose();
                rows.Dispose();
                cols.Dispose();
            }
            catch (Exception ex)
            {
                ret = false;
                errorMsg += "晶粒外扩异常" + ex.Message;
            }
            return ret;
        }
        public bool SaveParam()
        {
            return XMLSerializer<ExpandParam>.Save(expandParam, paramFilePath);
        }
        public bool SaveParam(ExpandParam param)
        {
            return XMLSerializer<ExpandParam>.Save(param, paramFilePath);
        }
        public bool SaveParam(ExpandParam param, string path)
        {
            paramFileDir = path;
            paramFilePath = paramFileDir + "\\" + paramFileName;
            return XMLSerializer<ExpandParam>.Save(param, paramFilePath);
        }
        public bool SaveParam(string fileDir)
        {
            paramFileDir = fileDir;
            paramFilePath = paramFileDir + "\\" + paramFileName;
            return XMLSerializer<ExpandParam>.Save(this.expandParam, paramFilePath);
        }
        public bool LoadParam(string fileDir)
        {
            bool ret = true;
            try
            {
                paramFileDir = fileDir;
                paramFilePath = paramFileDir + "\\" + paramFileName;
                ExpandParam item = null;
                if (File.Exists(paramFilePath))
                {
                    item = XMLSerializer<ExpandParam>.Load(paramFilePath);
                }
                else
                {
                    item = new ExpandParam();
                }
                this.expandParam = item;
            }
            catch(Exception ex)
            {
                ret = false;
            }
            return ret;
        }
        public static CChipExpand Load(string fileDir)
        {
            bool ret = true;
            string _paramFileDir = fileDir;
            string _paramFilePath = _paramFileDir + "\\" + paramFileName;
            CChipExpand cChipExpand = new CChipExpand();
            ExpandParam item = null;
            try
            {
                if(File.Exists(_paramFilePath))
                {
                    item = XMLSerializer<ExpandParam>.Load(_paramFilePath);
                }
                else
                {
                    item = new ExpandParam();
                }
                cChipExpand.expandParam = item;
            }
            catch(Exception ex)
            {
                ret = false;
            }
            return cChipExpand;
        }

        class ExpandMesCol
        {
            public List<double> rows = new List<double>();
            public List<double> cols = new List<double>();
            public int color;

            public ChipExpandParam item;
        }
    }
}
