using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FocusPointAutoCheck
{
    public partial class formfocusValueCheck : Form
    {
        public formfocusValueCheck(FoucsPointAutoCheckHelper foucsPointAutoCheckHelper,CameraWorkOperator.CameraWorkOperator cameraWorkOperator)
        {
            InitializeComponent();
            FoucsPointAutoCheckHelper = foucsPointAutoCheckHelper;


            ppgt_param.SelectedObject = foucsPointAutoCheckHelper.focusPointAutoCheckParam;

            mCameraWorkOperator = cameraWorkOperator;
        }
        public formfocusValueCheck()
        {
            InitializeComponent();
        }
     
        FoucsPointAutoCheckHelper FoucsPointAutoCheckHelper;
        CameraWorkOperator.CameraWorkOperator mCameraWorkOperator;
        private void btn_moveToFocusPoint_Click(object sender, EventArgs e)
        {
            if (!FoucsPointAutoCheckHelper.MoveToFocusLocal(out string mes))
            {
                MessageBox.Show(mes);
            }
        }

        private void btn_setfocusPoint_Click(object sender, EventArgs e)
        {
            if (FoucsPointAutoCheckHelper != null)
            {
                if (DialogResult.OK != MessageBox.Show("是否当前XYR坐标为拍摄位置", "设置坐标", MessageBoxButtons.OKCancel))
                    return;
                FoucsPointAutoCheckHelper.SetFocusLocal();
            }
            else
            {
                MessageBox.Show("未选择点检类型");
            }

        }

        private void formfocusValueCheck_Load(object sender, EventArgs e)
        {
            AutoFocusSystem.FormFocuer FocusForm = new AutoFocusSystem.FormFocuer(FoucsPointAutoCheckHelper.MainAutoFocuser, FoucsPointAutoCheckHelper.MainAutoFocuser.AutoFocusParam, mCameraWorkOperator, FoucsPointAutoCheckHelper.focusPointAutoCheckParam.FocusLocalRotatePoint, FoucsPointAutoCheckHelper.focusPointAutoCheckParam.SettingHeightFocusValue, (value) =>
             {
                 value += FoucsPointAutoCheckHelper.Card.config.AxisParams[2].AxisDiffValue;
                 FoucsPointAutoCheckHelper.Card.config.AxisParams[2].AxisDiffValue = 0;
                 FoucsPointAutoCheckHelper.focusPointAutoCheckParam.SettingHeightFocusValue = value;
             }); ;
            FocusForm.Show();
            FocusForm.FormBorderStyle = FormBorderStyle.None;
            FocusForm.Dock = DockStyle.Fill;
            FocusForm.Owner = this;
            FocusForm.TopLevel = false;
            groupBox1.Controls.Add(FocusForm);
        }

        private void FormfocusValueCheck_FormClosed(object sender, FormClosedEventArgs e)
        {
           
        }
    }
}
