/**********************************************

      类 名 称:DataType
      命名空间:D_COW
      创建时间:2021/4/14 15:05:35
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DataStructure;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem
{

    public class SingalImageChips
    {
        public List<ChipInfo> ChipList = new List<ChipInfo>();
    }

    public class ImageDataList
    {
        public List<ImageDataConvert> imageList = new List<ImageDataConvert>();
    }

    public class ImageDataConvert : IDisposable
    {

        public ImageDataConvert() { }
        public ImageDataConvert(int row, int column, double positionrow, double positioncol, HObject hoImage, int CameraID_, int ImageID_, int PCID_, string ImagePath_, string cassetID, string waferID, string RecipeName, string station)
        {
            Row = row;
            Column = column;
            ho_Image = hoImage;
            CameraID = CameraID_;

            ImageID = ImageID_;
            PCID = PCID_;
            ImagePath = ImagePath_;

            this.positionrow = positionrow;
            this.positioncol = positioncol;

            this.CassetID = cassetID;
            this.WaferID = waferID;
            this.RecipeName = RecipeName;
            this.WorkStation = station;


        }
        public ImageDataConvert(int row, int column, double positionrow, double positioncol, CameraFactory.ImageStruct imgeData, int CameraID_, int ImageID_, int PCID_, string ImagePath_, string cassetID, string waferID, string RecipeName, string station,int lightIndex)
        {
            Row = row;
            Column = column;
            //ho_Image = ho_Image;
            m_ImageData = imgeData;

            CameraID = CameraID_;

            ImageID = ImageID_;
            PCID = PCID_;
            ImagePath = ImagePath_;
            LightIndex = lightIndex;
            this.positionrow = positionrow;
            this.positioncol = positioncol;
            this.CassetID = cassetID;
            this.WaferID = waferID;
            this.RecipeName = RecipeName;
            this.WorkStation = station;
        }
        public ImageDataConvert(int row, int column,HObject image, int CameraID_, int ImageID_, int PCID_, string ImagePath_, string cassetID, string waferID, string RecipeName, string station)
        {
            Row = row;
            Column = column;
            CameraID = CameraID_;
            ho_Image = image;
            ImageID = ImageID_;
            PCID = PCID_;
            ImagePath = ImagePath_;

            this.CassetID = cassetID;
            this.WaferID = waferID;
            this.RecipeName = RecipeName;
            this.WorkStation = station;
        }
        public ImageDataConvert(int row, int column, double positionrow, double positioncol, int CameraID_, int ImageID_, int PCID_, string ImagePath_, string cassetID, string waferID, string RecipeName, string station)
        {
            Row = row;
            Column = column;
      
            CameraID = CameraID_;

            ImageID = ImageID_;
            PCID = PCID_;
            ImagePath = ImagePath_;

            this.positionrow = positionrow;
            this.positioncol = positioncol;

            this.CassetID = cassetID;
            this.WaferID = waferID;
            this.RecipeName = RecipeName;
            this.WorkStation = station;


        }
        public ImageDataConvert(int row, int column, CameraFactory.ImageStruct imgeData, int CameraID_, int ImageID_, int PCID_, string ImagePath_,string cassetID, string waferID, string RecipeName,string station)
        {
            Row = row;
            Column = column;
            //ho_Image = ho_Image;
            m_ImageData = imgeData;

            CameraID = CameraID_;

            ImageID = ImageID_;
            PCID = PCID_;
            ImagePath = ImagePath_;

            this.CassetID = cassetID;
            this.WaferID = waferID;
            this.RecipeName = RecipeName;
            this.WorkStation = station;
        }
    

        public string CassetID = "";
        public string WorkStation = "";
        public string WaferID = "";
        public int LightIndex = -1;
        public string RecipeName = "";

        public string ImageSendMes = "";



        /// <summary>
        /// 拍照时的行、列序列
        /// </summary>
        public int Row, Column;
   
        /// <summary>
        /// 图片源数据
        /// </summary>
        public CameraFactory.ImageStruct m_ImageData = new CameraFactory.ImageStruct();
        /// <summary>
        /// 采集图像的相机对应的ID
        /// </summary>
        public int CameraID;

        public int ImageRowCount;
        public int ImageColumnCount;
        public int PCID;
        public string ImagePath;
        //拍照时的机械行列位置位置
        public double positionrow = 0.0, positioncol = 0.0;
        public int PositionNo = 0;//位置编号，为了分配图片准备

        

        public HObject ho_Image;
        /// <summary>
        /// 图像ID
        /// </summary>
        public int ImageID;

        public int PositionIndex;               //  位置索引,记录当前图片所在点位
        
        public void SetImageMes(string mes)
        {
            ImageSendMes = mes;
        }
        
        public void Dispose()
        {
            m_ImageData.Using = false;
            if (ho_Image!=null)
            {
                ho_Image.Dispose();
            }
          
        }
    }
}
