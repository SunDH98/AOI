using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectDataSummary
{
    public partial class FormDebugInfo : UserControl
    {
        public FormDebugInfo()
        {
            InitializeComponent();
          
        }
       
       public void UpdateMes(WaferDebugParam waferDebugParam)
        {
            lbx_imageSendInfo.Items.Clear();
            foreach (var item in waferDebugParam.ImageFileInfoSendList)
            {
                lbx_imageSendInfo.Items.Add(item);
            }
            lbx_unKnowData.Items.Clear();
            foreach (var item in waferDebugParam.UnKnowRecData)
            {
                lbx_unKnowData.Items.Add(item);
            }
            lbx_noSendData.Items.Clear();
            foreach (var item in waferDebugParam.ImageFileInfoListCopy)
            {
                lbx_noSendData.Items.Add(item);
            }
            txt_numToSend.Text = waferDebugParam.SendImgNum.ToString();
            txt_sendNum.Text = waferDebugParam.SendTimes.ToString();

            foreach (var item in waferDebugParam.slaveColDatas)
            {
                TabPage tbp_slave = new TabPage();

                tbp_slave.Text = item.ClientName;
                FormSlaveDataCol obj = new FormSlaveDataCol(item);
                obj.TopLevel = false;
                obj.Dock = DockStyle.Fill;
                tbp_slave.Controls.Add(obj);
                obj.Show();
                tbc_slaveData.TabPages.Add(tbp_slave);

            }
        }
    }
}
