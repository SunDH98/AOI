using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Xml.Serialization;

namespace SubInspectStation.Work.MatchModel
{
    public class CModelParam
    {
        public enum Metric 
        {
            use_polarity,
            ignore_color_polarity, 
            ignore_global_polarity,
            ignore_local_polarity,
        }
        public enum OPtimization
        {
            auto,
            no_pregeneration, 
            none, 
            point_reduction_high, 
            point_reduction_low, 
            point_reduction_medium, 
            pregeneration,
        }
        public enum SubPixel
        {
            none, 
            interpolation, 
            least_squares, 
            least_squares_high, 
            least_squares_very_high, 
            max_deformation1, 
            max_deformation2, 
            max_deformation3, 
            max_deformation4, 
            max_deformation5, 
            max_deformation6,
        }
        [CategoryAttribute ("创建模板信息"), DisplayName ("对比度Min")]
        public int pContrastMin { get; set; } = 20;
        [CategoryAttribute ("创建模板信息"), DisplayName ("对比度Max")]
        public int pContrastMax { get; set; } = 50;
        [CategoryAttribute ("创建模板信息"), DisplayName ("最小组件尺寸")]
        public int pComponent { get; set; } = 20;
        [CategoryAttribute ("创建模板信息"), DisplayName ("金字塔层数")]
        public int pCreatNumLevels { get; set; } = 0;
        [CategoryAttribute ("创建模板信息"), DisplayName ("起始角度")]
        public double pAngleStart { get; set; } = -5;
        [CategoryAttribute ("创建模板信息"), DisplayName ("终末角度")]
        public double pAngleExtent { get; set; } = 10;
        [CategoryAttribute ("创建模板信息"), DisplayName ("极性")]
        public Metric pMetric { get; set; } = Metric.use_polarity;
        [CategoryAttribute ("创建模板信息"), DisplayName ("优化")]
        public OPtimization pOptimization { get; set; } = OPtimization.auto;
        [CategoryAttribute ("创建模板信息"), DisplayName ("最小对比度")]
        public int pMinConstrst { get; set; } = 5;
    
        //从[高金字塔数， 低金字塔数]从高到低进行金字塔数匹配
        [CategoryAttribute ("寻找模板信息"), DisplayName ("最低金字塔层数")]
        public int pFindMldNumLevelsMin { get; set; } = 2;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("最高金字塔层数")]
        public int pFindMldNumLevelsMax { get; set; } = 4;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("最大重叠度")]
        public double pFindMldMaxOverlap { get; set; } = 0;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("亚像素")]
        public SubPixel pFindMldSubPixel { get; set; } = SubPixel.least_squares;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("贪婪值")]
        public double pFindMldGreediness { get; set; } = 0.9;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("起始角度")]
        public double pFindMldAngleStart { get; set; } = -5;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("终末角度")]
        public double pFindMldAngleExtent { get; set; } = 10;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("模板分数")]
        public double pFindMldScore { get; set; } = 0.5;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("匹配个数")]
        public int pFindMldNum { get; set; } = 1;


        [XmlIgnore]
        public HTuple m_hvModelID = new HTuple();
        [XmlIgnore]
        public HTuple m_hvModelRefCenter = new HTuple();
        [XmlIgnore]
        public HObject m_hoModelImage = new HObject();
        [XmlIgnore]
        public HObject m_hoModelRegion = new HObject();
        [XmlIgnore]
        public HObject m_hoSearchRegion = new HObject();
        [XmlIgnore]
        public HObject m_AffineAimRegion = new HObject();


        public bool GetModelRegion(HObject img, out HObject Region)
        {
            HOperatorSet.GenEmptyObj(out Region);
            if (img == null && img.IsInitialized() == false)
                return false;

            HTuple rows = new HTuple(), cols = new HTuple(), phis = new HTuple(), scores = new HTuple();
            HObject ho_Region = new HObject();
            try
            {
                rows.Dispose(); cols.Dispose(); phis.Dispose(); scores.Dispose();
                bool bret = FindModel(img, out rows, out cols, out phis, out scores);
                Region = m_AffineAimRegion.Clone();
                if (bret != true && rows.Length <= 0)
                {
                    return false;
                }
                if (ho_Region != null && ho_Region.IsInitialized() == true)
                {
                    HTuple hv_Hom2dMatric;
                    HObject AffineRegion;
                    GenHomMatrix(rows[0], cols[0], phis[0], out hv_Hom2dMatric);
                    HOperatorSet.AffineTransRegion(ho_Region, out AffineRegion, hv_Hom2dMatric, "nearest_neighbor");
                    Region.Dispose();
                    Region = AffineRegion;
                    hv_Hom2dMatric.Dispose();

                }
                rows.Dispose();
                cols.Dispose();
                phis.Dispose();
                scores.Dispose();
                ho_Region.Dispose();

            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }
        public bool FindModel(HObject image, out HTuple rows, out HTuple cols, out HTuple angles, out HTuple scores)
        {
            rows = new HTuple();
            cols = new HTuple();
            angles = new HTuple();
            scores = new HTuple();
            try
            {
                if (m_hvModelID == null)
                    return false;
                if (image == null || image.IsInitialized() == false)
                    return false;

                HTuple AngleStart = pFindMldAngleStart;
                HTuple AngleExtent = pFindMldAngleExtent;
                HTuple MinScore = pFindMldScore;
                HTuple NumMatchs = pFindMldNum;
                HTuple MaxOverlap = pFindMldMaxOverlap;
                HTuple SubPixel = "least_squares";
                switch (pFindMldSubPixel)
                {
                    case CModelParam.SubPixel.interpolation:
                        SubPixel = "interpolation";
                        break;
                    case CModelParam.SubPixel.least_squares:
                        SubPixel = "least_squares";
                        break;
                    case CModelParam.SubPixel.least_squares_high:
                        SubPixel = "least_squares_high";
                        break;
                    case CModelParam.SubPixel.least_squares_very_high:
                        SubPixel = "least_squares_very_high";
                        break;
                    case CModelParam.SubPixel.max_deformation1:
                        SubPixel = "max_deformation_1";
                        break;
                    case CModelParam.SubPixel.max_deformation2:
                        SubPixel = "max_deformation_2";
                        break;
                    case CModelParam.SubPixel.max_deformation3:
                        SubPixel = "max_deformation_3";
                        break;
                    case CModelParam.SubPixel.max_deformation4:
                        SubPixel = "max_deformation_4";
                        break;
                    case CModelParam.SubPixel.max_deformation5:
                        SubPixel = "max_deformation_5";
                        break;
                    case CModelParam.SubPixel.max_deformation6:
                        SubPixel = "max_deformation_6";
                        break;
                    case CModelParam.SubPixel.none:
                        SubPixel = "none";
                        break;
                    default:
                        SubPixel = "least_squares";
                        break;
                }
                HTuple NumLevels = new HTuple(pFindMldNumLevelsMin).TupleConcat(pFindMldNumLevelsMax);
                HTuple Greediness = pFindMldGreediness;
                HObject hoSearchImage;
                if (m_hoSearchRegion != null)
                {
                    if (m_hoSearchRegion.IsInitialized() == true)
                    {
                        HOperatorSet.ReduceDomain(image, m_hoSearchRegion, out hoSearchImage);
                    }
                    else
                    {
                        hoSearchImage = image.Clone();
                    }
                }
                else
                {
                    hoSearchImage = image.Clone();
                }
                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();
                HOperatorSet.FindShapeModel(hoSearchImage, m_hvModelID, AngleStart, AngleExtent, MinScore, NumMatchs, MaxOverlap, SubPixel, NumLevels, Greediness, out rows, out cols, out angles, out scores);

                hoSearchImage.Dispose();

                AngleStart.Dispose();
                AngleExtent.Dispose();
                MinScore.Dispose();
                NumMatchs.Dispose();
                MaxOverlap.Dispose();
                SubPixel.Dispose();

                if (rows.Length < 1)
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

        public bool GenHomMatrix(HTuple Row, HTuple Col, HTuple Phi, out HTuple HomMat2dMatrix)
        {
            HomMat2dMatrix = new HTuple();
            try
            {
                if (Row.Length < 1 || Col.Length < 1 || Phi.Length < 1)
                    return false;
                if (m_hvModelRefCenter == null || m_hvModelRefCenter.Length < 3)
                    return false;
                HTuple hvHomMat2dIdentity, hvHomMat2dTranslate, hvHomMat2dRotate;
                HOperatorSet.HomMat2dIdentity(out hvHomMat2dIdentity);
                HOperatorSet.HomMat2dTranslate(hvHomMat2dIdentity, Row[0] - m_hvModelRefCenter[0], Col[0] - m_hvModelRefCenter[1], out hvHomMat2dTranslate);
                HOperatorSet.HomMat2dRotate(hvHomMat2dTranslate, Phi[0], Row[0], Col[0], out hvHomMat2dRotate);
                HomMat2dMatrix.Dispose();
                HomMat2dMatrix = hvHomMat2dRotate;
                hvHomMat2dIdentity.Dispose();
                hvHomMat2dTranslate.Dispose();
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
    }
}
