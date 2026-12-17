using DeepL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using DeepL;
using HalconDotNet;
using System.Drawing;

namespace CryDefectReview
{
    public class DeepClassicMeth
    {
        DeepClassicMethParam inspectParam=new DeepClassicMethParam();


        public void InitDeepParam(string modelPath)
        {
            if (inspectParam.ins.DLModelHandleInfer.IsInitialized())
            {
                inspectParam.ins.Dispose();
            }
            inspectParam.param.ModelFilename = modelPath;
            inspectParam.ins.LoadModel(inspectParam.param);
        }
        public bool IsInitParam()
        {
            if (inspectParam.ins.DLModelHandleInfer.IsInitialized())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Inspect(HObject img,out List<int> defectBin)
        {
            defectBin = new List<int>();
            try
            {
                HTuple result = inspectParam.ins.Infer(img, inspectParam.param);

                HDict resultDict = new HDict(result.H);
                if (inspectParam.ins.dlType == DLTypeEnum.Detection || inspectParam.ins.dlType == DLTypeEnum.DetectionWithAngle)
                {
                    //解析对象
                    SEResult sample = (SEResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(SEResult), resultDict);

                    HObject area = new HObject();
                    HObject tran = new HObject();
                    double row, col, length1, length2, phi;
                    defectBin = sample.bbox_class_id;
                    for (int a = 0; a < sample.bbox_class_id.Count; a++)
                    {
                        if (sample.bbox_row.Count > 0)
                        {
                            row = sample.bbox_row[a];
                            col = sample.bbox_col[a];
                            length1 = sample.bbox_length1[a];
                            length2 = sample.bbox_length2[a];
                            phi = sample.bbox_phi[a];
                            tran.Dispose();
                            HOperatorSet.GenRectangle2(out tran, row, col, phi, length1, length2);
                            area.Dispose();

                        }
                        else
                        {
                            area.Dispose();
                        }
                    }
                    area.Dispose();
                    tran.Dispose();
                }
                else if (inspectParam.ins.dlType == DLTypeEnum.Classify)
                {
                    ClassifyResult sample = (ClassifyResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(ClassifyResult), resultDict);

                 
                }
            }
            catch (Exception ex)
            {

            }
        }
        public void Inspect(HObject img, out string defectName,out double score)
        {
            defectName = "";
            score = 0;
            try
            {
                HTuple result = inspectParam.ins.Infer(img, inspectParam.param);

                HDict resultDict = new HDict(result.H);
                if (inspectParam.ins.dlType == DLTypeEnum.Detection || inspectParam.ins.dlType == DLTypeEnum.DetectionWithAngle)
                {
                    //解析对象
                    SEResult sample = (SEResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(SEResult), resultDict);

                    HObject area = new HObject();
                    HObject tran = new HObject();
                    double row, col, length1, length2, phi;
                    for (int a = 0; a < sample.bbox_class_id.Count; a++)
                    {
                        if (sample.bbox_row.Count > 0)
                        {
                            row = sample.bbox_row[a];
                            col = sample.bbox_col[a];
                            length1 = sample.bbox_length1[a];
                            length2 = sample.bbox_length2[a];
                            phi = sample.bbox_phi[a];
                            tran.Dispose();
                            HOperatorSet.GenRectangle2(out tran, row, col, phi, length1, length2);
                            area.Dispose();

                        }
                        else
                        {
                            area.Dispose();
                        }
                    }
                    area.Dispose();
                    tran.Dispose();
                }
                else if (inspectParam.ins.dlType == DLTypeEnum.Classify)
                {
                    ClassifyResult sample = (ClassifyResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(ClassifyResult), resultDict);
                    defectName = sample.classification_class_names[0];
                    score = sample.classification_confidences[0];
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void Dispose()
        {
            inspectParam.ins.Dispose();
        }
    }

    public class DeepClassicMethParam
    {
        //推断参数
        public DInferParam param = new DInferParam();
        //模型推断对象
        [XmlIgnore]
        public DInfer ins = new DInfer();
    }
    /// <summary>
    /// 一张图对应的样本对象
    /// </summary>
    public class SEResult : IDisposable
    {
        public List<Color> colors = new List<Color>() {Color.Yellow,Color.Aqua,Color.Magenta,Color.OrangeRed,Color.LimeGreen,
        Color.SteelBlue,Color.Purple,Color.Violet,Color.DarkGoldenrod,Color.Blue,Color.Red,Color.Firebrick,Color.Cyan,Color.Navy};

        public List<double> bbox_row1 { set; get; } = new List<double>();
        public List<double> bbox_col1 { set; get; } = new List<double>();
        public List<double> bbox_row2 { set; get; } = new List<double>();
        public List<double> bbox_col2 { set; get; } = new List<double>();
        public List<int> bbox_label_id { set; get; } = new List<int>();

        //有可能是实例分割

        public List<HObject> mask { set; get; } = new List<HObject>();


        //也可能是带角度矩形
        public List<double> bbox_row { set; get; } = new List<double>();
        public List<double> bbox_col { set; get; } = new List<double>();
        public List<double> bbox_length1 { set; get; } = new List<double>();
        public List<double> bbox_length2 { set; get; } = new List<double>();
        public List<double> bbox_phi { set; get; } = new List<double>();



        //为了解析深度学习结果用的***********************************************

        public List<int> bbox_class_id { set; get; } = new List<int>();
        public List<string> bbox_class_name { set; get; } = new List<string>();
        public List<double> bbox_confidence { set; get; } = new List<double>();


        public void Dispose()
        {
            foreach (var item in mask)
            {
                item.Dispose();
            }
        }
    }

    public class ClassifyResult
    {
        public List<double> classification_confidences { set; get; } = new List<double>();

        public List<int> classification_class_ids { set; get; } = new List<int>();

        public List<string> classification_class_names { set; get; } = new List<string>();
    }
}
