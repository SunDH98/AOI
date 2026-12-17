using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aligner
{
    public enum WaferSize
    {
        inch_0 = 0,
        inch_2 = 2,
        inch_4 = 4,
        inch_5 = 5,
        inch_6 = 6,
        inch_8 = 8,
    }

    public enum WaferType
    {
        None = 0,
        //凹口
        notch = 1,
        //平边
        flat = 2,
    }

    public enum CommandInstruction
    {

        ORG, //回零          
        DWL, //设置轴偏移指令参数         
             //UWL, //读取设置的轴偏移参数           
        ALG, //执行寻边           
        RST,//回到待命状态

        WFS, //设置片大小

        WFT, //设置片类型

        VVN, //打开真空

        VVF, //关闭真空

        LON, //打开LED

        LOF, //关闭LED

        WCH, //检测wafer是否存在

        ALS, //寻边，然后移动到指定的内部参数值位置

        ASS, //减速停止

        AES, //急停

        ERR, //获取错误状态

        DRT, //复位错误状态

        IDO, //检查控制器的状态, 16hex bit0: run , bit1: stop, bit2: check origin status, bit4: error status, bit5: bit6: vacuum on

        VSO, //运行速度
             //ALX, //寻边后,移动或旋转到指定的位置

        // CEN, //移动到中心
    }


    public enum WaferOffsetPostionNum
    {
        Num_1 = 1,
        Num_2,
        Num_3,
        Num_4,
        Num_5,
        Num_6,
        Num_7,
        Num_8,
        Num_9,
        Num_10,
    }
    //常用错误码
    public enum ErrorTableNo
    {
        No_NoData,//没有获取到错误信息
        No_000, //无错误
        No_002, //回零未完成
        No_003, //真空异常
        No_004, //突发异常停止
        No_216, //wafer超出感应器操作位
        No_217, //回零存在wafer
    }

    public enum AlignerType
    {
        HGAlgner,
        HansAlgner,
        GazerAligner
    }
    public enum AlignerParamType
    {
        WafeSize,
        WafeType,
        AlignerOffsetPosition,
        AlignerXOffset,
        AlignerYOffset,
        AlignerROffset,
        bAlignerSpeedEnable,
        AlignerXSpeed,
        AlignerYSpeed,
        AlignerRSpeed,
        AlignerZSpeed,
    }
}
