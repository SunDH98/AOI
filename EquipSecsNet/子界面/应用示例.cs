using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EquipSecsNet
{
    public partial class ApplicationDemoView : Form
    {
        public ApplicationDemoView()
        {
            InitializeComponent();

            comboBoxEquipProcessState.SelectedIndex = 0;
        }


        // Alarm：设备初始化失败
        private void buttonEquipInitFail_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.AlarmSet((int)AlarmEnum.EquipInitFail, true);           
        }

        // Alarm：设备初始化失败问题已经恢复正常
        private void buttonEquipInitFailClear_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.AlarmSet((int)AlarmEnum.EquipInitFail, false);           
        }

        // Alarm：运动轴移动失败
        private void buttonAxisMoveFail_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.AlarmSet((int)AlarmEnum.AxisMoveFail, true);           
        }

        // Alarm：运动轴移动失败问题已经恢复正常
        private void buttonAxisMoveFailClear_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.AlarmSet((int)AlarmEnum.AxisMoveFail, false);          
    
        }

        // Alarm：CCD出错
        private void buttonCCDError_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.AlarmSet((int)AlarmEnum.CCDError, true);            
        }

        // Alarm：CCD出错问题已经恢复正常
        private void buttonCCDErrorClear_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.AlarmSet((int)AlarmEnum.CCDError, false);

        }

        // Variable：设备状态
        private void buttonSetEquipProcessState_Click(object sender, EventArgs e)
        {
            int nState = comboBoxEquipProcessState.SelectedIndex;
            JngSecs.m_pSecs.VariableSet((int)VariableEnum.PreProcessState, nState.ToString());            
        }


        // Variable：配方名称
        private void buttonSetRecipe_Click(object sender, EventArgs e)
        {
            string pRecipe = textBoxRecipe.Text;
            JngSecs.m_pSecs.VariableSet((int)VariableEnum.RecipeName, pRecipe);           
        }

        // Variable：条码
        private void buttonSetBarcode_Click(object sender, EventArgs e)
        {
            string pBarcode = textBoxBarcode.Text;
            JngSecs.m_pSecs.VariableSet((int)VariableEnum.Barcode, pBarcode);            
        }

        // Variable：加工功率
        private void buttonSetProcessPower_Click(object sender, EventArgs e)
        {
            string pProcessPower = textBoxProcessPower.Text;
            JngSecs.m_pSecs.VariableSet((int)VariableEnum.ProcessPower, pProcessPower);           
        }

        // Variable：加工电压
        private void buttonSetProcessVoltage_Click(object sender, EventArgs e)
        {
            string pProcessVoltage = textBoxProcessVoltage.Text;
            JngSecs.m_pSecs.VariableSet((int)VariableEnum.ProcessVoltage, pProcessVoltage);           
        }

        // Variable：设备气压
        private void buttonSetEquipmentAirPressure_Click(object sender, EventArgs e)
        {
            string pEquipmentAirPressure = textBoxEquipmentAirPressure.Text;
            JngSecs.m_pSecs.VariableSet((int)VariableEnum.EquipmentAirPressure, pEquipmentAirPressure);            
        }

        // Event：开始作业
        private void buttonWorkStart_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.EventPos((int)EventEnum.WorkStart);           
        }

        // Event：扫码成功
        private void buttonReadBarcodeSucceed_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.EventPos((int)EventEnum.ReadBarcodeSucceed);            
        }

        // Event：处理开始
        private void buttonProcessStart_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.EventPos((int)EventEnum.ProceesStart);           
        }

        // Event：处理完成
        private void buttonProcessComplate_Click(object sender, EventArgs e)
        {
            JngSecs.m_pSecs.EventPos((int)EventEnum.ProceesComplate);           
        }
       

    }
}
