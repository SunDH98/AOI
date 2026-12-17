using HalconDotNet;
using MeasureSystem.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static InspectionSystem.InspectMeths.MeasureItem;

namespace MeasureSystem.Models
{
    public abstract class MeasureModel
    {
        public MeasureModel() { }
        public MeasureModel(string name, Color color)
        {
            this.Name = name;
            this.ItemColor = color;
        }
        [CategoryAttribute("子项参数"), DisplayName("名称")]
        public string Name { get; set; }

        /// <summary>
        /// 该检测区域的颜色
        /// </summary>
        [XmlIgnore]
        [CategoryAttribute("子项参数"), DisplayName("颜色")]
        public Color ItemColor
        {
            get { return Color.FromArgb(_RegionColor); }
            set { _RegionColor = value.ToArgb(); }
        }

        [XmlElement("RegionColor")]
        public int _RegionColor;

        [XmlIgnore]
        public HObject MeasureModelShape = new HObject();


        [CategoryAttribute("范围数据"), DisplayName("测量长度1")]
        public double MeasureLength1 { get; set; } = 40;
        [CategoryAttribute("范围数据"), DisplayName("测量长度2")]
        public double MeasureLength2 { get; set; } = 2;


        private double dMeasureSigma = 1;
        [Category("提取方法"), DisplayName("Sigma")]
        public double MeasureSigma
        {
            get { return dMeasureSigma; }
            set { if (value >= 0.4 && value <= 100) dMeasureSigma = value; }
        }
        private int nMeasureThreshold = 20;
        [Category("提取方法"), DisplayName("灰阶")]
        public int MeasureThreshold
        {
            get { return nMeasureThreshold; }
            set { if (value >= 1 && value <= 255) nMeasureThreshold = value; }
        }
        [Category("提取方法"), DisplayName("边缘选择")]
        public PointSelect MeasureSelect { get; set; } = PointSelect.所有;

        [Category("提取方法"), DisplayName("极性")]
        public Transition MeasureTransition { get; set; } = Transition.所有;
        [Category("提取方法"), DisplayName("卡尺数目")]
        public int calipersNum { get; set; } = 10;
    }

    public class LineMeasureModel:MeasureModel
    {
        public LineMeasureModel() { }
      
        public LineMeasureModel(string name, Color color):base(name,color)
        {
           
        }

        [CategoryAttribute("测量范围线"), DisplayName("起点行")]
        public double LineBeginRow { get; set; } = 100;
        [CategoryAttribute("测量范围线"), DisplayName("起点列")]
        public double LineBeginCol { get; set; } = 100;
        [CategoryAttribute("测量范围线"), DisplayName("线终点行")]
        public double LineEndRow { get; set; } = 400;
        [CategoryAttribute("测量范围线"), DisplayName("线终点列")]
        public double LineEndCol { get; set; } = 400;
    

        public bool GetMeasureModelMes(HObject img,out HObject ho_Contours,out HObject measureRegion,out HObject measurePoint,out string mes)
        {
            mes = "";
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out measureRegion);
            HOperatorSet.GenEmptyObj(out measurePoint);
            HTuple hv_index = new HTuple();
            HTuple hv_metrologyHandle;
            HOperatorSet.CreateMetrologyModel(out hv_metrologyHandle);
            try
            {
                try
                {
                    hv_index.Dispose();
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, LineBeginRow, LineBeginCol, LineEndRow, LineEndCol, MeasureLength1, MeasureLength2, MeasureSigma, MeasureThreshold, null, null, out hv_index);
                }
                catch (Exception ex)
                {
                    mes += "创建测量模型失败，请检查绘制的区域是否过短，而测量长度2值是否过大";
                    return false;
                }

                string strTran = EnumExtensions.GetDescription(MeasureTransition);
                string strSelect = EnumExtensions.GetDescription(MeasureSelect);
                HTuple imgWidth, imgHeight;
                HOperatorSet.GetImageSize(img, out imgWidth, out imgHeight);
                HOperatorSet.SetMetrologyModelImageSize(hv_metrologyHandle, imgWidth, imgHeight);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "measure_transition", strTran);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "measure_select", strSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "num_measures", calipersNum);
                HOperatorSet.ApplyMetrologyModel(img, hv_metrologyHandle);

                ho_Contours.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_metrologyHandle, "all", "all", 1);

                HTuple measurePointRow;
                HTuple measurePointCol;
                measureRegion.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out measureRegion, hv_metrologyHandle, hv_index, strTran, out measurePointRow, out measurePointCol);
                measurePoint.Dispose();
                HOperatorSet.GenCrossContourXld(out measurePoint, measurePointRow, measurePointCol,8,new HTuple(45).TupleRad());

                hv_metrologyHandle.Dispose();
                hv_index.Dispose();
                imgWidth.Dispose();
                imgHeight.Dispose();
                measurePointRow.Dispose();
                measurePointCol.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                mes+="创建线测量对象出现异常"+ex.Message;
                return false;
            }
          
        }

    }

    public class Rec2MeasureModel : MeasureModel
    {
        public Rec2MeasureModel() { }

        public Rec2MeasureModel(string name, Color color) : base(name, color)
        {

        }

        [CategoryAttribute("测量范围数据"), DisplayName("中心行")]
        public double CenterRow { get; set; } = 100;
        [CategoryAttribute("测量范围数据"), DisplayName("中心列")]
        public double CenterCol { get; set; } = 100;
        [CategoryAttribute("测量范围数据"), DisplayName("角度")]
        public double CenterPhi { get; set; } = 400;
        [CategoryAttribute("测量范围数据"), DisplayName("矩形范围长度1")]
        public double RectangelLength1 { get; set; } = 400;
        [CategoryAttribute("测量范围数据"), DisplayName("矩形范围长度2")]
        public double RectangelLength2 { get; set; } = 10;
        [CategoryAttribute("测量范围数据"), DisplayName("测量长度1")]
        public double MeasureLength1 { get; set; } = 40;
        [CategoryAttribute("测量范围数据"), DisplayName("测量长度2")]
        public double MeasureLength2 { get; set; } = 2;

    }

    public class CircleMeasureModel : MeasureModel
    {
        public CircleMeasureModel() { }

        public CircleMeasureModel(string name, Color color) : base(name, color)
        {

        }

        [CategoryAttribute("范围数据"), DisplayName("中心行"), ReadOnly(true)]
        public double CenterRow { get; set; } = 100;
        [CategoryAttribute("范围数据"), DisplayName("中心列"), ReadOnly(true)]
        public double CenterCol { get; set; } = 100;
        [CategoryAttribute("范围数据"), DisplayName("半径"), ReadOnly(true)]
        public double Radius { get; set; } = 400;


        private double dMeasureMinScore = 0.7;
        [Category("提取方法"), DisplayName("拟合最小分值")]
        public double MeasureMinScore
        {
            get { return dMeasureMinScore; }
            set { if (value > 0 || value < 1) dMeasureMinScore = value; }
        }
        public bool GetMeasureModelMes(HObject img, out HObject ho_Contours, out HObject measureRegion, out HObject measurePoint,out string mes)
        {
            mes = "";
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out measureRegion);
            HOperatorSet.GenEmptyObj(out measurePoint);
            HTuple hv_metrologyHandle;
            HOperatorSet.CreateMetrologyModel(out hv_metrologyHandle);
            HTuple hv_index=new HTuple();
            try
            {
                try
                {
                    hv_index.Dispose();
                    HOperatorSet.AddMetrologyObjectCircleMeasure(hv_metrologyHandle, CenterRow, CenterCol, Radius, MeasureLength1, MeasureLength2, MeasureSigma, MeasureThreshold, null, null, out hv_index);
                }
                catch (Exception ex)
                {
                    mes += "创建测量模型失败，请检查绘制的区域是否过短，而测量长度2值是否过大";
                    return false;
                }

                string strTran = EnumExtensions.GetDescription(MeasureTransition);
                string strSelect = EnumExtensions.GetDescription(MeasureSelect);
                HTuple imgWidth, imgHeight;
                HOperatorSet.GetImageSize(img, out imgWidth, out imgHeight);
                HOperatorSet.SetMetrologyModelImageSize(hv_metrologyHandle, imgWidth, imgHeight);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "measure_transition", strTran);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "measure_select", strSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "num_measures", calipersNum);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "min_score", MeasureMinScore);
                HOperatorSet.ApplyMetrologyModel(img, hv_metrologyHandle);

                ho_Contours.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_metrologyHandle, "all", "all", 1);

                HTuple measurePointRow;
                HTuple measurePointCol;
                HOperatorSet.GetMetrologyObjectMeasures(out measureRegion, hv_metrologyHandle, hv_index, strTran, out measurePointRow, out measurePointCol);
                measurePoint.Dispose();
                HOperatorSet.GenCrossContourXld(out measurePoint, measurePointRow, measurePointCol, 8, new HTuple(45).TupleRad());
                imgWidth.Dispose();
                imgHeight.Dispose();
                measurePointRow.Dispose();
                measurePointCol.Dispose();

                return true;
            }
            catch (Exception ex)
            {
                mes += "创建圆测量对象出现异常" + ex.Message;
                return false;
            }
           
        
        }
    }
}
