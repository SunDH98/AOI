using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaferEditor
{
    public class CMapSpotCheck
    {
        //public CMapSpotCheck( )
        //{

        //}
        public CMapSpotCheck(List<CParamSpotCheck>  param)
        {
            mListSpotCheckParam = param;
        }

        //直接默认初始化9组数据
        private List<CParamSpotCheck> mListSpotCheckParam  = new List<CParamSpotCheck>( 9 );

        /// <summary>
        /// 获取值
        /// </summary>
        /// <returns></returns>
        public List<CParamSpotCheck> GetSpotGroup()
        {
            List<CParamSpotCheck> listParam = new List<CParamSpotCheck>();
            foreach(CParamSpotCheck item in mListSpotCheckParam)
            {
                listParam.Add(item);
            }
            return listParam;
        }
        /// <summary>
        /// 设置值
        /// </summary>
        /// <param name="param"></param>
        public void SetSpotGroup(List<CParamSpotCheck> param)
        {
            if(mListSpotCheckParam != null)
            {
                //mListSpotCheckParam.Clear();
            }
            else
            {
                mListSpotCheckParam = new List<CParamSpotCheck>();
            }
            mListSpotCheckParam = param;
            //foreach (CParamSpotCheck item in param)
            //{
            //    mListSpotCheckParam.Add(item);
            //}
            // mListSpotCheckParam = param;
        }
        public CParamSpotCheck GetSpotGroup(int index)
        {
            CParamSpotCheck param = null;
            if (mListSpotCheckParam.Count > index)
            {
                param = mListSpotCheckParam[index];
            }
            return param;
        }
        public bool SetSpotGroup(CParamSpotCheck param, int index)
        {
            if(mListSpotCheckParam.Count > index)
            {
                mListSpotCheckParam[index] = param;
                return true;
            }
            return false;
        }
    }

    public class CParamSpotCheck
    {
        public int Index { get; set; } = 0;
        public bool IsUse { get; set; } = false;
        public double AxisX { get; set; } = 0;
        public double AxisY { get; set; } = 0;
        public double WaferSpotSize { get; set; } = 0.1;

        //第几行第几列应该是一个集合，也就是每组需要走多少行多少列，那就要记录起始行列，结束行列。这个应该是计算出的
        public int RowIndexStart { get; set; } = 0;
        public int ColIndexStart { get; set; } = 0;
        public int RowIndexEnd { get; set; } = 0;
        public int ColIndexEnd { get; set; } = 0;

        public CParamSpotCheck Clone()
        {
            CParamSpotCheck param = null;

            param = DataStructure.XMLSerializer<CParamSpotCheck>.Clone(this);

            return param;
        }
    }
    //用于计算坐标和行列的参数，即配方晶粒参数，以及中心坐标


}
