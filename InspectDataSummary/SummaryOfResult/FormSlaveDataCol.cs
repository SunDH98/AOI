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
    public partial class FormSlaveDataCol : Form
    {
        public FormSlaveDataCol(WaferClientColData waferClientColData)
        {
            InitializeComponent();
            WaferClientColData = waferClientColData;
            Init();
        }
        WaferClientColData WaferClientColData;
        private void Init()
        {
            lbx_sendImgInfo.Items.Clear();
            foreach (var item in WaferClientColData.ImageFileInfoSendList)
            {
                lbx_sendImgInfo.Items.Add(item);
            }
            lbx_recImgInfo.Items.Clear();
            foreach (var item in WaferClientColData.ImageFileInfoRecList)
            {
                lbx_recImgInfo.Items.Add(item);
            }
            this.Text = WaferClientColData.ClientName + "_" + WaferClientColData.ClientIP;
            lbl_sendNum.Text = "发送数目:" + WaferClientColData.ImageFileInfoSendList.Count;
            lbl_reciveNum.Text = "接受数目:" + WaferClientColData.ImageFileInfoRecList.Count;
        }
    }
}
