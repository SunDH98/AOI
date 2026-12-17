using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CameraFactory
{
    public enum AppendParam
    {
        增益,
        曝光,
    }

    public interface IAppendConfigSet
    {
       
        bool AppendConfigSet(AppendParam appendParam, object value,out string mes);

        bool InitConfigSet(out string mes);
    }

    public class CameraAppendParamSet
    {
        public CameraAppendParamSet() { }
        public CameraAppendParamSet(bool enable, int index, double exposure, double gain)
        {
            Enable = enable;
            CameraIndex = index;
            AppendExposureValue = exposure;
            AppendGainValue = gain;
        }

        [DisplayName("是否启用")]
        public bool Enable { get; set; } = false;

        [DisplayName("相机索引")]
        public int CameraIndex { get; set; } = -1;
        [DisplayName("曝光补偿")]
        public double AppendExposureValue { get; set; } = 0;
        [DisplayName("Gain值补偿")]
        public double AppendGainValue { get; set; } = 0;

        public override string ToString()
        {
            return "相机" + CameraIndex;
        }
    }
}
