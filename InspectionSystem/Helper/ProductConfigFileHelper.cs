using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Windows;
using Inspection_COT;
using HalconDotNet;
using System.Windows.Forms;

namespace Inspection.Helper
{
    class ProductConfigFileHelper
    {
        public ProductConfigFileHelper()
        { 
            
        }

        /// <summary>
        /// 判断字符串是否为数字
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool IsInt(string value)
        {
            return Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        /// <summary>
        /// 判断指定目录下面是否有完整的配置文件，仅判别2 * SameTypeFileNum + 1个xml文件的情况，完整返回true,并返回不带ProductID的文件地址和ProductID
        /// </summary>
        /// <param name="sProductFullPath"></param>带有ProductID的文件路径
        /// <param name="SameTypeFileNum"></param>同类型的xml配置文件的个数
        /// <param name="sProductSetPath"></param>
        /// <param name="iProductID"></param>
        /// <returns></returns>
        public bool CheckConfigFile(string sProductFullPath,int SameTypeFileNum,out string sProductSetPath,out string iProductID)
        {
            try
            {
                DirectoryInfo dinfo = new DirectoryInfo(sProductFullPath);
                //获取最后一个文件夹的名称
                string LastFolderName = dinfo.Name;
                //string sProductPath = dinfo.Parent.FullName + "\\";
                //配置文件的最后一层文件夹必须为数字
                //if (!IsInt(LastFolderName))
                //{
                //    MessageBox.Show("确保配置文件路径的正确,配置文件一般为数字结尾的文件夹下");
                //    sProductSetPath = string.Empty;
                //    iProductID = "-1";
                //    return false;
                //}

                if (!File.Exists(sProductFullPath + "\\inspProduct.xml") && !File.Exists(sProductFullPath + "\\InspProduct.xml"))
                {
                    MessageBox.Show("对应配置文件目录下不存在inspProduct文件");
                    sProductSetPath = string.Empty;
                    iProductID = "-1";
                    return false;
                }

                //默认配置文件中有三个配置文件，且文件的顺序为Glue,Glass,HD
                for (int i = 1; i <= SameTypeFileNum; i++)
                {
                    if (!File.Exists(sProductFullPath +"InspImage" + i.ToString() + ".xml"))
                    {
                        MessageBox.Show("对应配置文件目录下不存在inspImage" + i.ToString() + "文件");
                        sProductSetPath = string.Empty;
                        iProductID = "-1";
                        return false;
                    }
                }
                for (int i = 1; i <= SameTypeFileNum; i++)
                {
                    if (!File.Exists(sProductFullPath + "InspCriteria" + i.ToString() + ".xml"))
                    {
                        MessageBox.Show("对应配置文件目录下不存在inspCriteria" + i.ToString() + "文件");
                        sProductSetPath = string.Empty;
                        iProductID = "-1";
                        return false;
                    }
                }
                iProductID = dinfo.Name;
                sProductSetPath = dinfo.Parent.FullName + "\\";
                return true;
            }
            catch (SystemException ex)
            {
                //LogRegister.RegisterLogMessage("TestModel CheckConfigFile " + ex.Message, RegisterMessageType.Error, ErrorLogFilePath);
                MessageBox.Show(ex.Message);
                sProductSetPath = string.Empty;
                iProductID = "-1";
                return false;
            }
        }


        /// <summary>
        /// 初始化配置文件
        /// </summary>
        /// <param name="sProductSetPath"></param>文件根目录，不包括配置文件的数值部分
        /// <param name="iProductID"></param>配置文件的ProductID数值
        /// <param name="ListInspImage"></param>
        /// <param name="ListInspCriteria"></param>
        /// <param name="ErrorLogFilePath"></param>异常日志保存路径
        /// <returns></returns>
        public bool InitInspectPara(string sProductSetPath, int iProductID, ref InspProduct inspProduct,ref List<InspImage> ListInspImage, ref List<InspCriteria> ListInspCriteria, string ErrorLogFilePath)
        {
            try
            {
                InspImage inspImage = new InspImage();
                InspCriteria inspCriteria = new InspCriteria();

                //先清除List数据，防止之前文件的干扰
                ListInspImage.Clear();
                ListInspCriteria.Clear();

                //读入Product配置文件内容
                InspProduct.SaveLoadInspProduct(sProductSetPath + iProductID.ToString() + "\\", false, ref inspProduct);
                inspProduct.strSource = sProductSetPath + iProductID.ToString() + "\\";


                //多张图片读入配置文件情况
                for (int i = 0; i < inspProduct.iNumImagesPerFOV; i++)
                {
                    inspCriteria = new Inspection_COT.InspCriteria();
                    InspCriteria.SaveLoadInspCriteria(sProductSetPath + iProductID.ToString() + "\\", false, inspProduct.iListCaptureIndex[i], ref inspCriteria);
                    ListInspCriteria.Add(inspCriteria);

                    inspImage = new Inspection_COT.InspImage();
                    InspImage.SaveLoadInspImage(sProductSetPath + iProductID.ToString() + "\\", false, inspProduct.iListCaptureIndex[i], ref inspImage);
                    ListInspImage.Add(inspImage);
                }
                return true;
            }
            catch (SystemException ex)
            {
                LogRegister.RegisterLogMessage("TestModel InitInspectPara " + ex.Message, RegisterMessageType.Error, ErrorLogFilePath);
                MessageBox.Show(ex.Message);
                return false;
            }
        }




    }
}
