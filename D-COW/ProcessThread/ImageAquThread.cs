using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using HalconDotNet;
using System.Runtime.InteropServices;
using CameraFactory;

namespace D_AOISystem
{
    public class ImageAquThread
    {
        public ImageAquThread()
        {
            //Thread imageAqu = new Thread(GetImage);
            //imageAqu.IsBackground = true;
            ////imageAqu.Priority = ThreadPriority.Highest;
            //imageAqu.Name = "图像转换线程";
            //imageAqu.Start();
        }

        IntPtr pImage;
        public void GetImage()
        {
            //3个相机基本是串行工作，无需多开线程
            //这个线程不用再开,
            while (false)
            {
                Thread.Sleep(15);
                //continue;
                if(DataCenter.OriginImageQueue.Count>0)
                {
                   // HW.LogNet.WriteDebug("当前图片数量::" + DataCenter.OriginImageQueue.Count.ToString());
                    ImageStruct imageData;
                    if (DataCenter.OriginImageQueue.TryDequeue(out imageData))
                    {
                        IntPtr pImage = BytesToInptr2(imageData.bytes);

                        HObject hobject;
                        
                        //PtrToHObject(pImage, out hobject, 1, imageData.Width, imageData.Height);

                        if (imageData.pixelformat == PixelFormat.Color)
                        {
                            PtrToHObject (pImage, out hobject, 3, imageData.Width, imageData.Height);
                        }
                        else
                        {
                            PtrToHObject (pImage, out hobject, 1, imageData.Width, imageData.Height);
                        }              
                        //DataCenter.HImageQueue.Enqueue(hobject);
                    }
                }
            }
        }



        public static IntPtr BytesToInptr2(byte[] bytes)
        {
            IntPtr pt;

            System.Runtime.InteropServices.GCHandle handle;

            //保持分配的内存不被回收
            GC.KeepAlive(bytes);
            //将地址转换为int
            handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            pt = handle.AddrOfPinnedObject();
            handle.Free();

            return pt;
        }


        /// <summary>
        /// 将图像指针转换成图片
        /// </summary>
        /// <param name="pImage">图像指针</param>
        /// <param name="hImage">输出图像</param>
        /// <param name="nChanel">图像通道</param>
        /// <param name="nWidth">图像宽度</param>
        /// <param name="nHeight">图像高度</param>
        /// <returns></returns>
        private bool PtrToHObject(IntPtr pImage, out HObject hImage, int nChanel, int nWidth, int nHeight)
        {
            try
            {
                HOperatorSet.GenEmptyObj(out hImage);
                bool bRst = false;

                if (nChanel == 1)
                {
                    // 黑白图像
                    HOperatorSet.GenImage1(out hImage, "byte", nWidth, nHeight, pImage);
                    bRst = true;
                }
                else if (nChanel == 3)
                {
                    // 彩色图案
                    HOperatorSet.GenImageInterleaved(out hImage, pImage, "bgr", nWidth, nHeight, 0, "byte", nWidth, nHeight, 0, 0, -1, 0);
                    bRst = true;
                }
                else
                    bRst = false;

                return bRst;
            }
            catch (HalconException ex)
            {
                HOperatorSet.GenEmptyObj(out hImage);

                string sMsg = "函数PtrToHObject发生异常" + ex.Message;
                return false;
            }
        }


    }
}
