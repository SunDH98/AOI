using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace DeviceControlProj
{
    public class LibScap
    {
        public enum scap_level
        {
            scap_interface,
            scap_device,
            scap_camera
        }
        public struct cxp_std_features
        {
            //相机只读信息，从genapi接口读取
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string device_vendor_name;       //相机公司,如"Adimec" 
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string device_model_name;        //相机型号，如"Q-12A180-Fm/CXP-6"
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string device_serial_number;     //相机序列号，如"100001"
            //相机可写配置项，从genapi接口读取
            public Int64 width;      //宽	
            public Int64 height;     //高
            public Int64 format;     //图像格式数值
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string format_str;   //图像格式，字符串版（兼容性强），如"Mono8" 对应的值，有的相机参照cxp标准，有的相机参照PFNC标准。直接使用名称兼容性强
            public Int64 offset_x;   //ROI OffsetX 偏移
            public Int64 offset_y;   //ROI OffsetY 偏移
            //...
        }
        public struct cxp_ds_info
        {
            public UInt64 num_announced;            //申明缓存数量
            public UInt64 num_queued;               //当前排队数量
            public UInt64 payload_size;             //实际出流一帧大小
            public byte is_grabbing;                //当前是否开启抓流
            public byte defines_payloadsize;        //厂家是否定义了payload_size, true则payload_size由生产者提供
            public UInt64 announce_min;             //用户需要申明缓存数量的最小值
        }
        public struct cxp_buf_info
        {
            public Int64 offset_x;           //宽	
            public Int64 offset_y;            //高
            public Int64 width;
            public Int64 height;
            public Int64 format;            //图像格式数值
            //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            //public string format_str;       //图像格式字符串
            //功能性
            public IntPtr p_base;           //数据指针
            public IntPtr p_private;        //私有指针
            public UInt64 buf_size;         //数据大小
            public UInt64 timestamp;        //时间戳
            public UInt64 frame_id;         //帧编号
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string tl_type;          //tl类型，目前是"CXP"
        }
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_init();
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern void scap_done();
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern IntPtr scap_create_by_card(UInt32 card_index);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_close_by_card(IntPtr h_cap);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_set_param_by_file(IntPtr h_cap, scap_level cap_level, IntPtr config_file);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void scap_callback(IntPtr p_cb_contex, IntPtr h_buf, IntPtr p_base, UInt64 size);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_start_capture(IntPtr h_cap, scap_callback frame_cb, IntPtr p_cb_context, UInt32 buf_count, UInt64 cap_count, bool with_control);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_back_buffer(IntPtr h_cap, IntPtr h_buf);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_stop_capture(IntPtr h_cap);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_set_string(IntPtr h_cap, scap_level cap_level, IntPtr pFeature, IntPtr pStr);

#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_set_command(IntPtr h_cap, scap_level cap_level, IntPtr pFeature);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_set_integer(IntPtr h_cap, scap_level cap_level,IntPtr pFeature, Int64 iValue);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_set_float(IntPtr h_cap, scap_level cap_level,IntPtr pFeature, double fValue);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern int scap_get_last_error(IntPtr h_cap);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern int scap_get_last_error_info(IntPtr sErrText, ref UInt64 size);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_get_camera_info(IntPtr h_cap, ref cxp_std_features p_camera_info, bool fast_mode = true);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        //获取流信息
        public static extern bool scap_get_data_stream_info(IntPtr h_cap, ref cxp_ds_info p_ds_info, bool fast_mode = true);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        //获取buf相关信息(宽、高、大小、格式等)
        public static extern bool scap_get_buf_info(IntPtr h_cap, IntPtr h_buf, ref cxp_buf_info buf_info, bool fast_mode = true);
#if DEBUG
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("CEasyCapS.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        public static extern bool scap_get_string(IntPtr h_cap, scap_level cap_level, IntPtr pFeature, IntPtr pStr, UInt64 size);


    }
}
