using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Inspection_COT;
using HalconDotNet;

namespace Inspection_COT
{
    class DataAnalyse
    {
        public class DieResultInfo
        {
            /// <summary>
            /// FOV视野中判定为OK的晶粒个数
            /// </summary>
            public int OK_Num = 0;
            /// <summary>
            /// FOV视野中判定为NG的晶粒个数
            /// </summary>
            public int NG_Num = 0;
            /// <summary>
            /// FOV视野中各个区域的NG数量
            /// </summary>
            public int[] RegionNG_Num = new int[10];
        }

        public DieResultInfo dieResultInfo;

        public DataAnalyse()
        {
            dieResultInfo = new DieResultInfo();
        }

        /// <summary>
        /// 启用瑕疵候选条件设定    iCriteria = 0x 0000,0000,0000,0001
        /// </summary>
        HTuple hv_bCMiniumArea = 0;            //启用瑕疵候选条件设定    iCriteria = 0x 0000,0000,0000,0001
        /// <summary>
        /// 启用暗瑕疵判断面积设定 iCriteria = 0x 0000,0000,0000,0010
        /// </summary>
        HTuple hv_bCDarkAreaThd = 0;           //启用暗瑕疵判断面积设定 iCriteria = 0x 0000,0000,0000,0010
        /// <summary>
        /// 启用亮瑕疵判断面积设定 iCriteria = 0x 0000,0000,0000,0100
        /// </summary>
        HTuple hv_bCLightAreaThd = 0;          //启用亮瑕疵判断面积设定 iCriteria = 0x 0000,0000,0000,0100
        /// <summary>
        /// 启用暗瑕疵判断面积比例设定 iCriteria = 0x 0000,0000,0000,1000
        /// </summary>
        HTuple hv_bCDarkAreaRationThd = 0;     //启用暗瑕疵判断面积比例设定 iCriteria = 0x 0000,0000,0000,1000
        /// <summary>
        /// 启用亮瑕疵判断面积比例设定 iCriteria = 0x 0000,0000,0001,0000
        /// </summary>
        HTuple hv_bCLightAreaRationThd = 0;    //启用亮瑕疵判断面积比例设定 iCriteria = 0x 0000,0000,0001,0000
        /// <summary>
        /// 启用暗瑕疵判断数量下限设定,iCriteria = 0x 0000,0000,0010,0000
        /// </summary>
        HTuple hv_bCDarkMinCountThd = 0;       //启用暗瑕疵判断数量下限设定,iCriteria = 0x 0000,0000,0010,0000
        /// <summary>
        /// 启用暗瑕疵判断数量上限设定iCriteria = 0x 0000,0000,0100,0000
        /// </summary>
        HTuple hv_bCDarkMaxCoutThd = 0;        //启用暗瑕疵判断数量上限设定iCriteria = 0x 0000,0000,0100,0000
        /// <summary>
        /// 启用亮瑕疵判断数量下限设定iCriteria = 0x 0000,0000,1000,0000
        /// </summary>
        HTuple hv_bCLightMinCoutThd = 0;       //启用亮瑕疵判断数量下限设定iCriteria = 0x 0000,0000,1000,0000
        /// <summary>
        /// 启用亮瑕疵判断数量上限设定iCriteria = 0x 0000,0001,0000,0000
        /// </summary>
        HTuple hv_bCLightMaxCoutThd = 0;       //启用亮瑕疵判断数量上限设定iCriteria = 0x 0000,0001,0000,0000
        /// <summary>
        /// 启用断开数量判断设定,iCriteria = 0x 0000,0010,0000,0000
        /// </summary>
        HTuple hv_bCBreakNumThd = 0;           //启用断开数量判断设定,iCriteria = 0x 0000,0010,0000,0000
        /// <summary>
        /// 启用断线长度百分比判断设定,iCriteria = 0x 0000,0100,0000,0000
        /// </summary>
        HTuple hv_bCSkletonContLengthRationThd = 0;
        /// <summary>
        /// 启用崩边长度判断设定,SpecialiCriteria = 0x 01;
        /// </summary>
        HTuple hv_bCCrackThd = 0;              //启用崩边长度判断设定,SpecialiCriteria = 0x 01;
        /// <summary>
        /// 启用多晶长度判断设定,SpecialiCriteria = 0x 02;
        /// </summary>
        HTuple hv_bCIncisionThd = 0;           //启用多晶长度判断设定,SpecialiCriteria = 0x 02;


        // 各种判断阈值数据
        /// <summary>
        /// 瑕疵候选者最小面积
        /// </summary>
        HTuple hv_CMiniumArea = null;          //瑕疵候选者最小面积
        /// <summary>
        /// 暗瑕疵面积阈值
        /// </summary>
        HTuple hv_CDarkAreaThd = null;         //暗瑕疵面积阈值
        /// <summary>
        /// 亮瑕疵面积阈值
        /// </summary>
        HTuple hv_CLightAreaThd = null;
        /// <summary>
        /// 暗瑕疵面积占比阈值
        /// </summary>
        HTuple hv_CDarkAreaRationThd = null;    //暗瑕疵面积占比阈值
        /// <summary>
        /// 亮瑕疵面积占比阈值
        /// </summary>
        HTuple hv_CLightAreaRationThd = null;
        /// <summary>
        /// 暗瑕疵数量上下限
        /// </summary>
        HTuple hv_CDarkMinCountThd = null, hv_CDarkMaxCoutThd = null;    //暗瑕疵数量上下限阈值，通常用来检测探针痕
        /// <summary>
        /// 亮瑕疵数量上下限
        /// </summary>
        HTuple hv_CLightMinCoutThd = null, hv_CLightMaxCoutThd = null;
        /// <summary>
        /// 断开数阈值
        /// </summary>
        HTuple hv_CBreakNumThd = null;        //断开数量阈值
        /// <summary>
        /// 崩边长度阈值
        /// </summary>
        HTuple hv_CCrackThd = null;           //崩边长度阈值
        /// <summary>
        /// 多晶长度阈值
        /// </summary>
        HTuple hv_CIncisionThd = null;        //多晶长度阈值
        /// <summary>
        /// 正常情况下该区域的面积
        /// </summary>
        HTuple hv_CStandardArea = null;       //正常区域面积
        /// <summary>
        /// 正常情况下该区域的数量
        /// </summary>
        HTuple hv_CStandarRegionNum = null;   //正常的区域数量
        /// <summary>
        /// 区域的骨架长度百分比阈值
        /// </summary>
        HTuple hv_CSkeletonContLengthRationThd = null;

        /// <summary>
        /// 判断所有的区域，进行区域判别情况的数据统计
        /// </summary>
        /// <param name="ResultDataList"></param>
        /// <param name="inspImage"></param>
        /// <param name="inspCriteria"></param>
        /// <param name="dieResultInfo"></param>
        public void JudgeAllRegionData(List<InspectionFlow.InspResultData> ResultDataList, ref InspImage inspImage, ref InspCriteria inspCriteria, ref DieResultInfo dieResultInfo)
        {
            int[] ResultStatus = new int[ResultDataList.Count];

            for (int j = 0; j < inspImage.mNumRegions; j++)
            {
                //判断参数选择设定
                hv_bCMiniumArea = inspCriteria.DefectThdList[j].iCriteria & (0x01);               //启用瑕疵候选条件设定    iCriteria = 0x 0000,0000,0000,0001
                hv_bCDarkAreaThd = inspCriteria.DefectThdList[j].iCriteria & (0x02);              //启用暗瑕疵判断面积设定 iCriteria = 0x 0000,0000,0000,0010
                hv_bCLightAreaThd = inspCriteria.DefectThdList[j].iCriteria & (0x04);             //启用亮瑕疵判断面积设定 iCriteria = 0x 0000,0000,0000,0100
                hv_bCDarkAreaRationThd = inspCriteria.DefectThdList[j].iCriteria & (0x08);        //启用暗瑕疵判断面积比例设定 iCriteria = 0x 0000,0000,0000,1000
                hv_bCLightAreaRationThd = inspCriteria.DefectThdList[j].iCriteria & (0x10);      //启用亮瑕疵判断面积比例设定 iCriteria = 0x 0000,0000,0001,0000
                hv_bCDarkMinCountThd = inspCriteria.DefectThdList[j].iCriteria & (0x20);         //启用暗瑕疵判断数量下限设定,iCriteria = 0x 0000,0000,0010,0000
                hv_bCDarkMaxCoutThd = inspCriteria.DefectThdList[j].iCriteria & (0x40);          //启用暗瑕疵判断数量上限设定iCriteria = 0x 0000,0000,0100,0000
                hv_bCLightMinCoutThd = inspCriteria.DefectThdList[j].iCriteria & (0x80);         //启用亮瑕疵判断数量下限设定iCriteria = 0x 0000,0000,1000,0000
                hv_bCLightMaxCoutThd = inspCriteria.DefectThdList[j].iCriteria & (0x100);        //启用亮瑕疵判断数量上限设定iCriteria = 0x 0000,0001,0000,0000
                hv_bCBreakNumThd = inspCriteria.DefectThdList[j].iCriteria & (0x200);            //启用断开数量判断设定,iCriteria = 0x 0000,0010,0000,0000 
                hv_bCSkletonContLengthRationThd = inspCriteria.DefectThdList[j].iCriteria & (0x400); //启用断线长度百分百判断设定,iCriteria = 0x 0000,0100,0000,0000 
                
                //读入各个阈值参数,
                hv_CMiniumArea = inspCriteria.DefectThdList[j].hv_MiniunArea;
                hv_CDarkAreaThd = inspCriteria.DefectThdList[j].hv_DarkAreaThd;
                hv_CLightAreaThd = inspCriteria.DefectThdList[j].hv_LightAreaThd;
                hv_CDarkAreaRationThd = inspCriteria.DefectThdList[j].hv_DarkAreaRationThd / 100;
                hv_CLightAreaRationThd = inspCriteria.DefectThdList[j].hv_LightAreaRationThd / 100;
                hv_CDarkMinCountThd = inspCriteria.DefectThdList[j].hv_DarkMinCountThd;
                hv_CDarkMaxCoutThd = inspCriteria.DefectThdList[j].hv_DarkMaxCountThd;
                hv_CLightMinCoutThd = inspCriteria.DefectThdList[j].hv_LightMinCountThd;
                hv_CLightMaxCoutThd = inspCriteria.DefectThdList[j].hv_LightMaxCountThd;
                hv_CBreakNumThd = inspCriteria.DefectThdList[j].hv_BreakNumThd;
                hv_CStandardArea = inspCriteria.DefectThdList[j].hv_StandardArea;
                hv_CStandarRegionNum = inspCriteria.DefectThdList[j].hv_StandardRegionNum;
                hv_CSkeletonContLengthRationThd = inspCriteria.DefectThdList[j].hv_SkletonContLengthRationThd / 100;

                #region 各个条件的判别
                for (int n = 0; n < ResultDataList.Count; n++)
                {
                    if (0x02 == hv_bCDarkAreaThd)
                    {
                        if (ResultDataList[n].DarkMaxAreaArray[j] > hv_CDarkAreaThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x04 == hv_bCLightAreaThd)
                    {
                        if (ResultDataList[n].LightMaxAreaArray[j] > hv_CLightAreaThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x08 == hv_bCDarkAreaRationThd)
                    {
                        if (ResultDataList[n].DarkAreaRationArray[j] > hv_CDarkAreaRationThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x10 == hv_bCLightAreaRationThd)
                    {
                        if (ResultDataList[n].LightAreaRationArray[j] > hv_CLightAreaRationThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x20 == hv_bCDarkMinCountThd)
                    {
                        if (ResultDataList[n].DarkNumArray[j] < hv_CDarkMinCountThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x40 == hv_bCDarkMaxCoutThd)
                    {
                        if (ResultDataList[n].DarkNumArray[j] > hv_CDarkMaxCoutThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x80 == hv_bCLightMinCoutThd)
                    {
                        if (ResultDataList[n].LightNumArray[j] < hv_CLightMinCoutThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x100 == hv_bCLightMaxCoutThd)
                    {
                        if (ResultDataList[n].LightNumArray[j] > hv_CLightMaxCoutThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    //断开数部分还需要其它的测试才能加入此判别，目前相当于屏蔽了此判断
                    if (0x200 == hv_bCBreakNumThd)
                    {
                        if (ResultDataList[n].CrackNum[j] >= hv_CStandarRegionNum + hv_CBreakNumThd)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }

                    if (0x400 == hv_bCSkletonContLengthRationThd)
                    {
                        if (ResultDataList[n].LineRation[j] <= hv_CSkeletonContLengthRationThd.D)
                        {
                            dieResultInfo.RegionNG_Num[j] += 1;
                            ResultStatus[n] = 1;
                            goto END_UNIT;
                        }
                    }
                #endregion
                END_UNIT:
                    ;
                }
            }
            foreach (var v in ResultStatus)
            {
                if (v == 1)
                {
                    dieResultInfo.NG_Num += 1;
                }
            }
            dieResultInfo.OK_Num = ResultDataList.Count - dieResultInfo.NG_Num;

        }     
        
   
    }
}
