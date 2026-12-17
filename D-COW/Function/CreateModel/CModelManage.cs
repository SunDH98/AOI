using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace D_AOISystem.Function.CreateModel
{
    public class CModelManage
    {
        public CModelManage() 
        {       
        
        }
        public CModelParam m_ModelParam = new CModelParam ();
        private int m_nPreInstallRegionNum = 0;

        [XmlIgnore]
        private HTuple m_hvModelID = null;
        [XmlIgnore]
        public HObject m_hoModelImage = null;
        [XmlIgnore]
        public HObject m_hoModelRegion = null;
        [XmlIgnore]
        public List<HObject> m_ListHoPreInstallRegion = new List<HObject> ();
        [XmlIgnore]
        public HObject m_hoSearchRegion = null;
        //模板参考中点坐标,用于变换到找到模板后的区域[r,c,a]
        [XmlIgnore]
        private HTuple m_hvModelRefCenter = null;

        public bool InspectModel(HObject image,HObject modelRegion, out HObject region)
        {
            HOperatorSet.GenEmptyObj (out region);
            try {
                if (image == null || image.IsInitialized () != true)
                    return false;
                if (modelRegion == null || modelRegion.IsInitialized () == false)
                    return false;
                HObject ho_ReduceImage;
                HOperatorSet.ReduceDomain (image, modelRegion, out ho_ReduceImage);
                HObject ho_ModelImage;
                HOperatorSet.InspectShapeModel (ho_ReduceImage, out ho_ModelImage, out region, 1, ((new HTuple (m_ModelParam.pContrastMin)).TupleConcat(m_ModelParam.pContrastMax)).TupleConcat(m_ModelParam.pComponent));
                ho_ModelImage.Dispose ();
            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.ToString ());
                return false;
            }
            return true;
        }
        public bool CreateModel(HObject image, HObject modelRegion)
        {
            try {
                if (image == null || image.IsInitialized () == false
                    || modelRegion == null || modelRegion.IsInitialized () == false)
                    return false;
                //清空当前模板
                ClearModel ();
                HObject modelImage;
                HOperatorSet.ReduceDomain (image, modelRegion, out modelImage);
                HTuple NumLevels = m_ModelParam.pCreatNumLevels;
                HTuple AngleStart = m_ModelParam.pAngleStart;
                HTuple AngleEnd = m_ModelParam.pAngleExtent;
                HTuple AngleStep = "auto";
                HTuple Optimization = "auto";
                switch (m_ModelParam.pOptimization)
                {
                    case CModelParam.OPtimization.auto:
                        Optimization = "auto";
                        break;
                    case CModelParam.OPtimization.none:
                        Optimization = "none";
                        break;
                    case CModelParam.OPtimization.no_pregeneration:
                        Optimization = "no_pregeneration";
                        break;
                    case CModelParam.OPtimization.point_reduction_high:
                        Optimization = "point_reduction_high";
                        break;
                    case CModelParam.OPtimization.point_reduction_low:
                        Optimization = "point_reduction_low";
                        break;
                    case CModelParam.OPtimization.point_reduction_medium:
                        Optimization = "point_reduction_medium";
                        break;
                    case CModelParam.OPtimization.pregeneration:
                        Optimization = "pregeneration";
                        break;
                    default:
                        Optimization = "auto";
                        break;
                }
                HTuple Metric = "use_polarity";
                switch (m_ModelParam.pMetric)
                {
                    case CModelParam.Metric.ignore_color_polarity:
                        Metric = "ignore_color_polarity";
                        break;
                    case CModelParam.Metric.ignore_global_polarity:
                        Metric = "ignore_global_polarity";
                        break;
                    case CModelParam.Metric.ignore_local_polarity:
                        Metric = "ignore_local_polarity";
                        break;
                    case CModelParam.Metric.use_polarity:
                        Metric = "use_polarity";
                        break;
                    default:
                        Metric = "use_polarity";
                        break;
                }
                HTuple Contrast = (new HTuple (m_ModelParam.pContrastMin).TupleConcat (m_ModelParam.pContrastMax)).TupleConcat (m_ModelParam.pComponent);
                HTuple MinContrast = m_ModelParam.pMinConstrst;
                HOperatorSet.CreateShapeModel (modelImage, NumLevels, AngleStart, AngleEnd, AngleStep, Optimization, Metric, Contrast, MinContrast,
                 out m_hvModelID);
                HTuple CenterRow, CenterCol, CenterPhi, CenterLen1, CenterLen2;
                HOperatorSet.SmallestRectangle2 (modelRegion, out CenterRow, out CenterCol, out CenterPhi, out CenterLen1, out CenterLen2);
                if(CenterRow.Length > 0 )
                {
                    m_hvModelRefCenter = (new HTuple (CenterRow).TupleConcat (CenterCol)).TupleConcat (CenterPhi);
                }
                m_hoModelRegion = modelRegion.Clone();
                m_hoModelImage = image.Clone();
                CenterRow.Dispose();
                CenterCol.Dispose();
                CenterPhi.Dispose();
                CenterLen1.Dispose ();
                CenterLen2.Dispose ();
                if (modelImage != null)
                    modelImage.Dispose();
            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.ToString ());
                return false;
            }
            return true;
        }
        public bool ClearModel()
        {
            try {
                if (m_hvModelID == null)
                    return true;
                HOperatorSet.ClearShapeModel (m_hvModelID);
                m_hvModelID.Dispose ();
                m_hvModelID = null;
                //if(m_hvModelRefCenter != null)
                //    m_hvModelRefCenter.Dispose ();
                //m_hvModelRefCenter = null;
                //foreach(HObject item in m_ListHoPreInstallRegion)
                //{
                //    if (item != null)
                //        item.Dispose();
                //}
                //if (m_hoSearchRegion != null)
                //    m_hoSearchRegion.Dispose();
                //m_hoSearchRegion = null;
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool DisposeData()
        {
            try
            {
                if (m_hvModelRefCenter != null)
                    m_hvModelRefCenter.Dispose();
                m_hvModelRefCenter = null;
                foreach (HObject item in m_ListHoPreInstallRegion)
                {
                    if (item != null)
                        item.Dispose();
                }
                if (m_hoSearchRegion != null)
                    m_hoSearchRegion.Dispose();
                m_hoSearchRegion = null;
                if (m_hoModelImage != null)
                    m_hoModelImage.Dispose();
                if (m_hoModelRegion != null)
                    m_hoModelRegion.Dispose();
                if (m_hvModelID != null)
                {
                    HOperatorSet.ClearShapeModel(m_hvModelID);
                    m_hvModelID.Dispose();
                    m_hvModelID = null;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool FindModel (HObject image, out HTuple rows, out HTuple cols, out HTuple angles, out HTuple scores)
        {
            rows = new HTuple ();
            cols = new HTuple ();
            angles = new HTuple ();
            scores = new HTuple ();
            try {
                if (m_hvModelID == null)
                    return false;
                if (image == null || image.IsInitialized () == false)
                    return false;

                HTuple AngleStart = m_ModelParam.pFindMldAngleStart;
                HTuple AngleExtent = m_ModelParam.pFindMldAngleExtent;
                HTuple MinScore = m_ModelParam.pFindMldScore;
                HTuple NumMatchs = m_ModelParam.pFindMldNum;
                HTuple MaxOverlap = m_ModelParam.pFindMldMaxOverlap;
                HTuple SubPixel = "least_squares";
                switch (m_ModelParam.pFindMldSubPixel)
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
                HTuple NumLevels = new HTuple (m_ModelParam.pFindMldNumLevelsMax).TupleConcat (m_ModelParam.pFindMldNumLevelsMin);
                HTuple Greediness = m_ModelParam.pFindMldGreediness;
                HObject hoSearchImage = null;
                if(m_hoSearchRegion != null)
                {
                    if(m_hoSearchRegion.IsInitialized() == true)
                    {
                        HOperatorSet.ReduceDomain (image, m_hoSearchRegion, out hoSearchImage);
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
               
                HOperatorSet.FindShapeModel (hoSearchImage, m_hvModelID, AngleStart, AngleExtent, MinScore, NumMatchs, MaxOverlap, SubPixel, NumLevels,
                                Greediness, out rows, out cols, out angles, out scores);
                

                if(hoSearchImage != null)
                {
                    hoSearchImage.Dispose ();
                }
                if (rows.Length < 1)
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                //MessageBox.Show (ex.ToString());
                return false;
            }
            return true;
        }
        public bool GetModelRefCenter(out HTuple hvRefCenter)
        {
            hvRefCenter = m_hvModelRefCenter;
            return true;
        }
        public bool SetPreInstallRegion(List<HObject> listObj)
        {
            m_ListHoPreInstallRegion = listObj;
            if (m_ListHoPreInstallRegion != null && m_ListHoPreInstallRegion.Count > 0)
                m_nPreInstallRegionNum = m_ListHoPreInstallRegion.Count;
            return true;
        }
        public bool GetPreInstallRegion(out List<HObject> listObj)
        {
            listObj = m_ListHoPreInstallRegion;
            return true;
        }
        public bool GetModelRegion(out HObject region)
        {
            region = m_hoModelRegion;
            return true;
        }
        public bool GetSearchRegion(out HObject region)
        {
            region = m_hoSearchRegion;
            return true;
        }
        public bool GetModelID(out HTuple modelID)
        {
            modelID = m_hvModelID;
            return true;
        }
        public bool GenHomMatrix(HTuple Row, HTuple Col, HTuple Phi, out HTuple HomMat2dMatrix)
        {
            HomMat2dMatrix = new HTuple ();
            try {
                if (Row.Length < 1 || Col.Length < 1 || Phi.Length < 1)
                    return false;
                if (m_hvModelRefCenter == null || m_hvModelRefCenter.Length < 3)
                    return false;
                HTuple hvHomMat2dIdentity, hvHomMat2dTranslate, hvHomMat2dRotate;
                HOperatorSet.HomMat2dIdentity (out hvHomMat2dIdentity);
                HOperatorSet.HomMat2dTranslate (hvHomMat2dIdentity, Row[0] - m_hvModelRefCenter[0], Col[0] - m_hvModelRefCenter[1], out hvHomMat2dTranslate);
                HOperatorSet.HomMat2dRotate (hvHomMat2dTranslate, Phi[0], Row[0], Col[0], out hvHomMat2dRotate);
                HomMat2dMatrix = hvHomMat2dRotate;
                hvHomMat2dIdentity.Dispose ();
                hvHomMat2dTranslate.Dispose ();
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool Save(string Savepath, string index)
        {
            try {
                string paramSavePath = Savepath + "\\" + "Model_"+ index + "\\";
                if (!Directory.Exists(paramSavePath))
                    Directory.CreateDirectory(paramSavePath);
                //保存模板
                string paramSaveModelIDName = paramSavePath + "ModelID.match";
                if (m_hvModelID != null)
                    HOperatorSet.WriteShapeModel (m_hvModelID, paramSaveModelIDName);
                //保存模板参考位置参数
                string paramSaveModelRefParamName = paramSavePath + "ModelRefParam.param";
                if (m_hvModelRefCenter != null)
                    HOperatorSet.WriteTuple (m_hvModelRefCenter, paramSaveModelRefParamName);
                //保存模板图片
                string paramSaveModelImageName = paramSavePath + "ModelImage.jpg";
                if (m_hoModelImage != null)
                    if ( m_hoModelImage.IsInitialized () != false)
                        HOperatorSet.WriteImage (m_hoModelImage, "jpg", 0, paramSaveModelImageName);
                //保存模板区域
                string paramSaveModelRegionName = paramSavePath + "ModelRegion.hobj";
                if (m_hoModelRegion != null )
                    if( m_hoModelRegion.IsInitialized () != false)
                        HOperatorSet.WriteObject (m_hoModelRegion, paramSaveModelRegionName);
                //保存搜索区域
                string paramSaveSearchRegionName = paramSavePath + "SearchRegion.hobj";
                if (m_hoSearchRegion != null)
                    if (m_hoSearchRegion.IsInitialized () != false)
                        HOperatorSet.WriteObject (m_hoSearchRegion, paramSaveSearchRegionName);
                 
                //保存检测区域               
                for(int i = 0; i < m_ListHoPreInstallRegion.Count; i++)
                {
                    string paramSavePreInstallRegion = paramSavePath + "PreInstallRegion_" + i.ToString() + ".hobj";
                    HOperatorSet.WriteObject (m_ListHoPreInstallRegion[i], paramSavePreInstallRegion);
                }
                m_nPreInstallRegionNum = m_ListHoPreInstallRegion.Count;
                string paramSavePreInstallRegionName = paramSavePath + "PreInstallRegion_Num.tup";
                HOperatorSet.WriteTuple(m_nPreInstallRegionNum, paramSavePreInstallRegionName);


                string paramSaveFullName = paramSavePath + "ModelParam.xml";
                XMLSerializer<CModelManage>.Save (this, paramSaveFullName);
                
            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.ToString ());
            }
            return true;
        }
        public bool Load(string Loadpath, string index)
        {
            try {
                HOperatorSet.SetSystem ("clip_region", "false");

                string paramSavePath = Loadpath + "\\" + "Model_" + index + "\\";
                if (File.Exists (paramSavePath))
                {
                    return false;
                }
                //加载模板参数
                string paramSaveFullName = paramSavePath + "ModelParam.xml";
                CModelManage obj = null;
                obj = XMLSerializer<CModelManage>.Load (paramSaveFullName);
                if (obj != null)
                {
                    this.m_ModelParam = obj.m_ModelParam;
                    this.m_nPreInstallRegionNum = obj.m_nPreInstallRegionNum;
                }
                DisposeData();
                //加载模板
                string paramSaveModelIDName = paramSavePath + "ModelID.match";
                if (File.Exists (paramSaveModelIDName))
                    HOperatorSet.ReadShapeModel (paramSaveModelIDName, out m_hvModelID);
                //加载模板参考坐标
                string paramSaveModelRefParamName = paramSavePath + "ModelRefParam.param";
                if (File.Exists (paramSaveModelRefParamName))
                    HOperatorSet.ReadTuple (paramSaveModelRefParamName, out m_hvModelRefCenter);
                //加载模板图片
                string paramSaveModelImageName = paramSavePath + "ModelImage.jpg";
                if (File.Exists (paramSaveModelImageName))
                    HOperatorSet.ReadImage (out m_hoModelImage, paramSaveModelImageName);
                //加载模板区域
                string paramSaveModelRegionName = paramSavePath + "ModelRegion.hobj";
                if (File.Exists (paramSaveModelRegionName))
                    HOperatorSet.ReadObject (out m_hoModelRegion, paramSaveModelRegionName);
                //保存搜索区域
                string paramSaveSearchRegionName = paramSavePath + "SearchRegion.hobj";
                if (File.Exists (paramSaveSearchRegionName))
                {
                    HOperatorSet.ReadObject(out m_hoSearchRegion, paramSaveSearchRegionName);
                }
                string paramSavePreInstallRegionName = paramSavePath + "PreInstallRegion_Num.tup";
                if(File.Exists(paramSavePreInstallRegionName))
                {
                    HTuple num;
                    HOperatorSet.ReadTuple( paramSavePreInstallRegionName, out num);
                    m_nPreInstallRegionNum = num;
                }
               

                //加载检测区域
                for (int i = 0; i < m_nPreInstallRegionNum; i++)
                {
                    HObject ho_Region;
                    string paramSavePreInstallRegion = paramSavePath + "PreInstallRegion_" + i.ToString () + ".hobj";
                    if (File.Exists (paramSavePreInstallRegion))
                    {
                        HOperatorSet.ReadObject (out ho_Region, paramSavePreInstallRegion);
                        m_ListHoPreInstallRegion.Add (ho_Region);
                    }                        
                }
                m_nPreInstallRegionNum = m_ListHoPreInstallRegion.Count;

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                MessageBox.Show (ex.ToString ());
            }
            return true;
        }

    }
}
