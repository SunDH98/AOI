using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Measurement
{
    public partial class SettingParameter : Form
    {
        CowInspectItem m_InspectItem = null;
        VisionInspectPlat m_InspectPlat = null;
        InspectItemParam m_InspectItemParam = new InspectItemParam ();
        //窗口名
        SettingParamName m_sWindowName;
        string m_sReionName;
        string m_sMethName;

        public MatchParam m_MatchParam = null;

        public SettingParameter(SettingParamName sWindowName)
        {
            InitializeComponent();
            m_sWindowName = sWindowName;           
        }

        public SettingParameter(SettingParamName sWindowName, ref CowInspectItem InspectItem)
        {
            InitializeComponent();
            m_sWindowName = sWindowName;
            m_InspectItem = InspectItem;
            Init();
        }
        public SettingParameter(SettingParamName sWindowName, ref CowInspectItem InspectItem, string sRegionName)
        {
            InitializeComponent();
            m_sWindowName = sWindowName;
            m_InspectItem = InspectItem;
            m_sReionName = sRegionName;
            Init();
        }
        public SettingParameter(SettingParamName sWindowName, ref CowInspectItem InspectItem,string sRegionName,string sMethName)
        {
            InitializeComponent();
            m_sWindowName = sWindowName;
            m_InspectItem = InspectItem;
            m_sReionName = sRegionName;
            m_sMethName = sMethName;
            Init();
        }
        public SettingParameter(SettingParamName sWindowName, ref VisionInspectPlat InspectPlat)
        {
            InitializeComponent ();
            m_sWindowName = sWindowName;
            m_InspectPlat = InspectPlat;
            Init ();
        }
        public SettingParameter (SettingParamName sWindowName, ref MatchParam matchParam)
        {
            InitializeComponent ();
            m_sWindowName = sWindowName;
            m_MatchParam = matchParam;
            Init ();
        }

        private bool Init()
        {
            try
            {
                switch(m_sWindowName)
                {
                    case SettingParamName.模板参数设置:
                        if(m_MatchParam != null)
                        {
                            propertyGrid_InspData.SelectedObject = m_MatchParam;
                            propertyGrid_InspData.Refresh ();
                        }
                        break;
                    case SettingParamName.模板参数修改:
                        if (m_InspectItem != null)
                        {
                            propertyGrid_InspData.SelectedObject = m_InspectItem.matchMeth.matchParam;
                            propertyGrid_InspData.Refresh();
                        }      
                        break;
                    case SettingParamName.检测项参数修改:
                        if(m_InspectItem != null)
                        {
                            propertyGrid_InspData.SelectedObject = m_InspectItem.inspectItemParam;
                            //记录修改前的参数值
                            m_InspectItemParam.bUseToInspect = m_InspectItem.inspectItemParam.bUseToInspect;
                            m_InspectItemParam.bUseToMatch = m_InspectItem.inspectItemParam.bUseToMatch;
                            m_InspectItemParam.bUseToMoreCysInsp = m_InspectItem.inspectItemParam.bUseToMoreCysInsp;
                            m_InspectItemParam.UseImageIndex = m_InspectItem.inspectItemParam.UseImageIndex;
                            m_InspectItemParam.ItemLightTime = m_InspectItem.inspectItemParam.ItemLightTime;

                            propertyGrid_InspData.Refresh();
                        }
                        break;
                    case SettingParamName.区域参数修改:
                        break;
                    case SettingParamName.方法参数修改:
                        foreach(var item in m_InspectItem.regions)
                        {
                            if(item.RegionName == m_sReionName)
                            {
                               
                                foreach(var methItem in item.InspectMeths)
                                {
                                    if(methItem.GetBaseParam().MethName == m_sMethName)
                                    {
                                        propertyGrid_InspData.SelectedObject = methItem.GetInspectParam();
                                        propertyGrid_InspData.Refresh();
                                    }
                                }
                            }
                        }
                        break;
                    case SettingParamName.方法分析参数修改:
                        foreach (var item in m_InspectItem.regions)
                        {
                            if (item.RegionName == m_sReionName)
                            {
                                foreach (var methItem in item.InspectMeths)
                                {
                                    if (methItem.GetBaseParam ().MethName == m_sMethName)
                                    {
                                        propertyGrid_InspData.SelectedObject = methItem.GetJudgeParam ();
                                        propertyGrid_InspData.Refresh ();
                                    }
                                }
                            }
                        }
                        break;
                    case SettingParamName.检测系统参数:
                        if(m_InspectPlat != null)
                        {
                            propertyGrid_InspData.SelectedObject = m_InspectPlat.GetSystemParam ();
                            propertyGrid_InspData.Refresh ();
                        }
                        break;
                    default:
                        break;
                }
               
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace + ex.Message);
                return false;
            }
        }

        private void SaveModelParam_button_Click(object sender, EventArgs e)
        {
            try
            {
                switch (m_sWindowName)
                {
                    case SettingParamName.模板参数设置:
                        if (m_MatchParam != null)
                        {                         
                            propertyGrid_InspData.Refresh ();
                        }
                        break;
                    case SettingParamName.模板参数修改:
                        if (m_InspectItem != null)
                        {
                            propertyGrid_InspData.Refresh();
                            m_InspectItem.matchMeth.SaveParam();
                        }
                        break;
                    case SettingParamName.检测项参数修改:
                        if (m_InspectItem != null)
                        {
                            propertyGrid_InspData.Refresh();
                            //if(m_InspectItemParam.UseToInspect != m_InspectItem.inspectItemParam.UseToInspect)
                            //{
                            //}
                            m_InspectItem.SaveParam();
                        }
                        break;
                    case SettingParamName.区域参数修改:
                        if (m_InspectItem != null)
                        {
                            ;
                        }
                        break;
                    case SettingParamName.方法参数修改:
                        if(m_InspectItem != null)
                        {
                            foreach (var item in m_InspectItem.regions)
                            {
                                if (item.RegionName == m_sReionName)
                                {
                                    foreach (var methItem in item.InspectMeths)
                                    {
                                        if (methItem.GetBaseParam().MethName == m_sMethName)
                                        {
                                            propertyGrid_InspData.Refresh();
                                            methItem.SaveParam(methItem.GetInspectParam(), methItem.GetJudgeParam(), methItem.GetBaseParam());                                            
                                        }
                                    }
                                }
                            }
                        }                        
                        break;
                    case SettingParamName.方法分析参数修改:
                        if (m_InspectItem != null)
                        {
                            foreach (var item in m_InspectItem.regions)
                            {
                                if (item.RegionName == m_sReionName)
                                {
                                    foreach (var methItem in item.InspectMeths)
                                    {
                                        if (methItem.GetBaseParam ().MethName == m_sMethName)
                                        {
                                            propertyGrid_InspData.Refresh ();
                                            methItem.SaveParam (methItem.GetInspectParam (), methItem.GetJudgeParam (), methItem.GetBaseParam ());
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case SettingParamName.检测系统参数:                       
                        if(m_InspectPlat != null)
                        {
                            propertyGrid_InspData.Refresh ();
                            InspectSystemParam sys =  (InspectSystemParam)propertyGrid_InspData.SelectedObject;
                            m_InspectPlat.SetSystemParam (sys);
                            m_InspectPlat.SaveSysParam ();
                        }
                        break;
                    default:
                        break;
                }
                MessageBox.Show("修改成功！");              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace + ex.Message);
                
            }
        }
    }
}
