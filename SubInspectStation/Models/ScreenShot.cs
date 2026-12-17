using HalconDotNet;
using MeasureSystem.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SubInspectStation.Models
{
    public class Cscreenshot
    {
        public Cscreenshot() { }

        public Cscreenshot(string name)
        {
            Name = name;
            screenShotImgSaveName = name;
        }

        public string Name { get; set; }
   
        public List<HObject> screenImgs=new List<HObject>();
        public int imgIndex = 0;
        public string screenShotImgSaveName;
        public List<screenShotParam> screenShotParams = new List<screenShotParam>();


        public bool GenScreenResultImage(string path,out string mes)
        {
            mes = "";
            HObject dumpImage = new HObject();
            HOperatorSet.GenEmptyObj(out dumpImage);
           
            HObject emptyobj;
            HOperatorSet.GenEmptyRegion(out emptyobj);
            HTuple imageWidth = new HTuple();
            HTuple imageHeight = new HTuple();
            HTuple WindowsHandle = new HTuple();
            HTuple font = new HTuple();
            HTuple count = new HTuple();
            HTuple classType=new HTuple();
            try
            {
                if (!screenImgs[0].IsInitialized())
                {
                    mes+="量测结果截图生成异常,要展示图像为空";
                    return false;
                }
                imageWidth.Dispose(); imageHeight.Dispose();
                HOperatorSet.GetImageSize(screenImgs[0], out imageWidth, out imageHeight);
                WindowsHandle.Dispose();
                HOperatorSet.OpenWindow(0, 0, imageWidth, imageHeight, 0, "buffer", "", out WindowsHandle);
                HOperatorSet.SetPart(WindowsHandle, 0, 0, imageHeight, imageWidth);
                HOperatorSet.DispObj(screenImgs[0], WindowsHandle);//显示图片
                HOperatorSet.SetDraw(WindowsHandle, "margin");
                HOperatorSet.SetColor(WindowsHandle, "red");
                font.Dispose();
                HOperatorSet.QueryFont(WindowsHandle, out font);
                HOperatorSet.SetFont(WindowsHandle, "仿宋_GB2312-Bold-15");
              
                string inspectData = Name + "\n";
                foreach (screenShotParam item in screenShotParams)
                {
                    inspectData = Name + "\n";
                    if (item.list_OutputData.Count>0)
                    {
                        foreach (MeasureOutputMes outmes in item.list_OutputData)
                        {
                            inspectData += outmes.StrMethOutName + "_" + outmes.DataType + ":" + outmes.DataValue.ToString("f2") + "\r\n------\r\n";
                        }
                    }
                    else
                    {
                        inspectData += "方法未设置输出显示结果！";
                    }


                    if (item.region != null)
                    {
                        count.Dispose();
                        HOperatorSet.CountObj(item.region, out count);
                        for (int a = 0; a < count; a++)
                        {
                            HObject tran;
                            HOperatorSet.SelectObj(item.region, out tran, a + 1);
                            classType.Dispose();
                            HOperatorSet.GetObjClass(tran, out classType);
                            if (classType.Length > 0 && classType == "xld_cont")
                            {
                                HObject tran2;
                                HOperatorSet.GenRegionContourXld(tran, out tran2, "filled");//新方法获取的轮廓失败sunDH
                                HOperatorSet.DispObj(tran2, WindowsHandle);
                                tran2.Dispose();
                            }
                            else
                            {
                                HOperatorSet.DispObj(tran, WindowsHandle);
                            }
                            tran.Dispose();

                        }

                    }
                    //在区域位置写入值
                    //判断行列是否靠近图像边缘，或者是否已经存在比较靠近的行列
                    int row = (int)item.ImageRow;
                    int col = (int)item.ImageCol;

                    HOperatorSet.DispText(WindowsHandle, inspectData, "image", row, col + 100, "red", new HTuple(), new HTuple());

                }
              
            
                dumpImage.Dispose();
                HOperatorSet.DumpWindowImage(out dumpImage, WindowsHandle);
                HOperatorSet.CloseWindow(WindowsHandle);

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                HOperatorSet.WriteImage(dumpImage, "bmp", 0, path + "\\" + screenShotImgSaveName + ".bmp");
                return true;
            }
            catch (Exception ex)
            {
                mes += Name + "保存量测结果图像失败！！" + ex.Message;
                return false;
            }
            finally
            {
                emptyobj.Dispose();
                imageWidth.Dispose();
                imageHeight.Dispose();
                WindowsHandle.Dispose();
                font.Dispose();
                count.Dispose();
                classType.Dispose();
                dumpImage.Dispose();
            }
        }


        public void SetImage(List<HObject> imgs)
        {
            foreach (HObject item in imgs)
            {
                screenImgs.Add(item.Clone());
            }
        }

        public void DisposeData()
        {
            foreach (HObject item in screenImgs)
            {
                item.Dispose();
            }
            screenImgs.Clear();
            foreach (screenShotParam item in screenShotParams)
            {
                item.DisposeData();
            }
        }
    }
    /// <summary>
    /// 每个方法的截图信息存储
    /// </summary>
    public class screenShotParam
    {
        public double ImageRow = 0;
        public double ImageCol = 0;
        public string FuctionName = "";
        [XmlIgnore]
        public HObject region;
        public string InspectMethor = "";//方法名称
        //检测的输出项
        public List<MeasureOutputMes> list_OutputData = new List<MeasureOutputMes>();



        public void DisposeData()
        {
            region?.Dispose();
            list_OutputData.Clear();
        }
    }
}
