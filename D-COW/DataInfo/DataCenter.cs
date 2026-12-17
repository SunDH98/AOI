/**********************************************

      类 名 称:DataCenter
      命名空间:D_COW
      创建时间:2021/4/14 14:45:50
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using CameraFactory;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using DataStructure;
using System.ComponentModel;

namespace D_AOISystem
{
    public class DataCenter
    {
        public static int SnapPosALL = 0;

        public static string CurrentCassetID = "";
        public static string CurrentWaferID = "";
        public static string CurrentRecipeName = "";


        //public static BindingList<WaferStatue> WaferList = new BindingList<WaferStatue>();


        public static void ClearData()
        {
            SnapPositionCount = 0;
            FinishDealImageCount = 0;
            IsInspectFinish = false;
            SortFinshChip.Clear();


            ImageStruct some;
            while (OriginImageQueue.TryDequeue(out some))
            {
                some.Using = false;
            }
            ImageDataConvert two;
            while (SnapPositionQueue.TryDequeue(out two))
            {
                two.Dispose();
            }

            List<ImageDataConvert> three;
            while (ImageDataListQueue.TryDequeue(out three))
            {
                foreach (ImageDataConvert item in three)
                {
                    item.Dispose();
                }
            }
        }


        /// <summary>
        /// 拍照位置点位计数
        /// </summary>
        public static int SnapPositionCount = 0;

        /// <summary>
        /// 已经处理过的点位
        /// </summary>
        public static int FinishDealImageCount = 0;


        /// <summary>
        /// 检测完成
        /// </summary>
        public static bool IsInspectFinish;

        /// <summary>
        /// 原始图像队列
        /// </summary>
        public static ConcurrentQueue<ImageStruct> OriginImageQueue = new ConcurrentQueue<ImageStruct>();
        /// <summary>
        /// 原始图像队列
        /// </summary>
        public static ConcurrentQueue<ImageStruct> OriginImageBackQueue = new ConcurrentQueue<ImageStruct>();

        /// <summary>
        /// 单张图片的队列集合
        /// </summary>
        public static ConcurrentQueue<ImageDataConvert> SnapPositionQueue = new ConcurrentQueue<ImageDataConvert>();
     

        /// <summary>
        /// 单个位置的图片组队列，给算法处理
        /// </summary>
        public static ConcurrentQueue<List<ImageDataConvert>> ImageDataListQueue = new ConcurrentQueue<List<ImageDataConvert>>();

        /// <summary>
        /// 单个位置的图片组队列，用于存图
        /// </summary>
        public static ConcurrentQueue<List<ImageDataConvert>> ImageDataListForSaveImageQueue = new ConcurrentQueue<List<ImageDataConvert>>();

        /// <summary>
        /// 单个位置的图片组队列，用于存图
        /// </summary>
        public static ConcurrentQueue<List<ImageDataConvert>> ImageDataListForWait = new ConcurrentQueue<List<ImageDataConvert>>();

        /// <summary>
        /// 多图排序之后的结果信息
        /// </summary>
        public static List<ChipInfo> SortFinshChip = new List<ChipInfo>();
        

    }
}
