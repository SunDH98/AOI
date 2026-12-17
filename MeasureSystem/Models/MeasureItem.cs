using HalconDotNet;
using MeasureSystem.Enums;
using MeasureSystem.Meths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MeasureSystem.Models
{
    public class MeasureItem
    {  
        /// <summary>
        /// 检测项参数
        /// </summary>
        public MeasureItemParam _ItemParam = new MeasureItemParam();

        /// <summary>
        /// 当前检测项名称
        /// </summary>
        public string InspectItemName = "第几道光";

        /// <summary>
        /// 当前检测项路径
        /// </summary>
        public string InspectItemPath;

        /// <summary>
        /// 检测方法的集合
        /// </summary>
        public List<Meths.IMeasureMeth> _MeasureMeths = new List<Meths.IMeasureMeth>();
        /// <summary>
        /// 初始化状态
        /// </summary>
        [XmlIgnore]
        public InitStatus initStatus;
        public MeasureItem(string platPath, string inspectItemName)
        {
            try
            {
                InspectItemPath = platPath + "\\" + inspectItemName;
                InspectItemName = inspectItemName;
             
                if (InitParam())
                {
                  
                    for (int i = 0; i < _ItemParam.MeasureMeths.Count; i++)
                    {
                        AddNewInspectMeth(_ItemParam.MethsType[i], _ItemParam.MeasureMeths[i], true);
                    }
                    initStatus = InitStatus.初始化完成;
                }

                initStatus = InitStatus.初始化完成;
            }
            catch (Exception ex)
            {
                Log.Error(inspectItemName + "初始化异常");
                Log.Exception(ex);
                initStatus = InitStatus.量测项初始化异常;
            }
        }
        /// <summary>
        /// 进行检测
        /// </summary>
        /// <param name="img"></param>
        /// <param name="matchResult"></param>
        /// <param name="inspectResult"></param>
        /// <param name="runMode"></param>
        /// <returns></returns>
        public void StartInspect(HObject img, MeasureResult inspectResult,  CommonDatas commonDatas, RunMode runMode)
        {
            HTuple imgChannel=new HTuple();
            List<HObject> inspectImgs = new List<HObject>();

            InspectionSystem.CryMatchPoint cryMatchPoint;
            for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
            {
                cryMatchPoint = inspectResult.CryInspectMes[i].mCryInspectPoint.GetSelectMatchData(_ItemParam.FollowMatchName);
                if (cryMatchPoint != null)
                {
                    inspectResult.CryInspectMes[i].Homat2D.Dispose();
                    cryMatchPoint.GetCryHomat2D(out inspectResult.CryInspectMes[i].Homat2D);
                }
                else
                {
                    inspectResult.CryInspectMes[i].Result = false;
                }
            }
         
            imgChannel.Dispose();
            HOperatorSet.CountChannels(img, out imgChannel);
            inspectImgs.Add(img);
            if (imgChannel == 3)
            {
                HObject red, green, blue, gray;
                InspectionSystem.VisionInspectPlat.RgbToGray(img, out red, out green, out blue, out gray);
                inspectImgs.Add(red);
                inspectImgs.Add(green);
                inspectImgs.Add(blue);
                inspectImgs.Add(gray);
            }
            foreach (IMeasureMeth meth in _MeasureMeths)
            {
                //设置当前检测区域
                commonDatas.CurrentInspectMethName = meth.GetBaseParam().MethName;
                //输入的图像应该是对应光的图像，(对每个区域进行检测，使用区域内部配置的方法)
                meth.StartInspect(inspectImgs,  inspectResult,  commonDatas, runMode);
            }




            imgChannel.Dispose();
            for (int i = 0; i < inspectImgs.Count; i++)
            {
                if (i == (int)ImageType.原图)
                {
                    continue;
                }
                inspectImgs[i].Dispose();
            }
            inspectImgs.Clear();
        }

        /// <summary>
        /// 添加新的检测方法
        /// </summary>
        /// <param name="inspectMethType"></param>
        public bool AddNewInspectMeth(MeasureMethType MethType, string methName, bool isInit = false)
        {
            IMeasureMeth item=null;
            try
            {
                switch (MethType)
                {
                    case MeasureMethType.圆形检测:
                        item = new Meth_CircularMeasure(InspectItemPath, methName);
                        break;
                    case MeasureMethType.线宽检测:
                        item = new Meth_LineToLineDis(InspectItemPath, methName);
                        break;
                    case MeasureMethType.多拟合圆检测:
                        item = new Meth_CircleDistances(InspectItemPath, methName);
                        break;
                    case MeasureMethType.拟合线宽检测:
                        item = new Meth_FitLineWidth(InspectItemPath, methName);
                        break;
                    case MeasureMethType.圆心距检测:
                        item = new Meth_CircularToCircularDist(InspectItemPath, methName);
                        break;
                    case MeasureMethType.位置偏移检测:
                        item = new Meth_PositionOffset(InspectItemPath, methName);
                        break;
                    default:
                        {
                            System.Windows.Forms.MessageBox.Show("生成方法对象,不存在方法:" + MethType.ToString());
                            item = null;
                            return false;
                        }
                }
                if (!isInit)
                {
                    _ItemParam.MeasureMeths.Add(methName);
                    _ItemParam.MethsType.Add(MethType);
                }
            
                _MeasureMeths.Add(item);
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("添加方法:" + MethType.ToString() + "_" + methName + "失败:"+ex.Message);
                return false;
            }
        }


        public bool DelInspectMeth(int index)
        {
            try
            {
              
                _ItemParam.MeasureMeths.RemoveAt(index);
                _ItemParam.MethsType.RemoveAt(index);
                IMeasureMeth measureMeth = _MeasureMeths[index];
                measureMeth.DisposeData();
                _MeasureMeths.RemoveAt(index);
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("删除方法:" + index + ex.Message);
                return false;
            }
        }
        public void UpdateInspectMethPath(string newRegionPath)
        {
            foreach (var item in _MeasureMeths)
            {
                item.UpdateInspectMethPath(newRegionPath);
            }
        }
        public bool DeleteParamFile()
        {
            try
            {
                if (Directory.Exists(InspectItemPath))
                {
                    Directory.Delete(InspectItemPath, true);
                }
            }
            catch (Exception ex)
            {

                return false;
            }
            return true;
        }

        /// <summary>
        /// 根据名称返回检测方法
        /// </summary>
        /// <param name="name"></param>
        public IMeasureMeth GetInspectMethByName(string name)
        {
            foreach (var item in _MeasureMeths)
            {
                if (item.GetBaseParam().MethName == name)
                {
                    return item;
                }
            }
            return null;
        }
        /// <summary>
        /// 参数初始化
        /// </summary>
        private bool InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(MeasureItemParam));

                if (File.Exists(InspectItemPath + "\\" + "MeasureItemParam.xml"))
                {
                    using (Stream stream = new FileStream(InspectItemPath + "\\" + "MeasureItemParam.xml", FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        _ItemParam = xs.Deserialize(stream) as MeasureItemParam;
                        stream.Close();
                    }
                    return true;
                }
                else
                {
                    initStatus = InitStatus.检测项参数文件不存在;
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error(InspectItemName + "初始化参数异常"+ex.Message);
                return false;
            }

        }
        /// <summary>
        /// 保存检测项参数，以及匹配参数
        /// </summary>
        public void SaveParam()
        {
            try
            {
                try
                {
                    if (!Directory.Exists(InspectItemPath))
                    {
                        Directory.CreateDirectory(InspectItemPath);
                    }
                    XmlSerializer xs = new XmlSerializer(typeof(MeasureItemParam));

                    using (Stream stream = new FileStream(InspectItemPath + "\\" + "MeasureItemParam.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        xs.Serialize(stream, _ItemParam);
                        stream.Close();
                    }
                }
                catch (FileNotFoundException ex)
                {
                    Log.Error(InspectItemName + "保存参数异常");
                    Log.Exception(ex);
                }

                foreach (var item in _MeasureMeths)
                {
                    item.SaveParam();
                }
            }
            catch (Exception ex)
            {
                Log.Error(InspectItemName + "保存参数异常");
                Log.Exception(ex);
            }
        }

        public void DisposeData()
        {
            foreach (IMeasureMeth item in _MeasureMeths)
            {
                item.DisposeData();
            }
        }
    }


    public class MeasureItemParam
    {

        /// <summary>
        /// 使用定位模板名称
        /// </summary>
        public string FollowMatchName = "主定位";
        /// <summary>
        /// 该检测项是否进行检测
        /// </summary>
        public bool UseToInspect = true;

        /// <summary>
        /// 该检测项有哪些区域。
        /// </summary>
        public List<string> MeasureMeths = new List<string>();
        /// <summary>
        /// 检测方法类型
        /// </summary>
        public List<MeasureMethType> MethsType = new List<MeasureMethType>();
 
    }
}
