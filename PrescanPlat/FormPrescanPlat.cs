 using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrescanPlat
{
    
    public partial class FormPrescanPlat : Form
    {
        public FormPrescanPlat()
        {
            InitializeComponent();
        }
        public FormPrescanPlat(PrescanHelper prescanHelper)
        {
            InitializeComponent();
            globalPrescanHelper = prescanHelper;
            Init();
        }
        PrescanHelper globalPrescanHelper;

        FormFindAngle formFind;
        FormFindWafer formWafer;
        public void Init()
        {
            ppgt_param.SelectedObject = globalPrescanHelper.globalPrescanHelperParam;

            MotionCard.FormMove formMove = new MotionCard.FormMove();
            formMove.SetCardObj(globalPrescanHelper.globalDeviceCol.mCard);
            formMove.Dock = DockStyle.Fill;
            formMove.Show();
            tbp_move.Controls.Add(formMove);


       

            TabPage tbp_findWafer = new TabPage("晶元预扫");
            formWafer = new FormFindWafer(globalPrescanHelper);
            formWafer.TopLevel = false;
            formWafer.Dock = DockStyle.Fill;
            formWafer.FormBorderStyle = FormBorderStyle.None;
            formWafer.Show();
            globalPrescanHelper.A_FindWaferDispImg += formWafer.DispImg;
            tbp_findWafer.Controls.Add(formWafer);
            tbc_fuction.TabPages.Add(tbp_findWafer);

            TabPage tbp_findAnle = new TabPage("寻边转正");
            formFind = new FormFindAngle(globalPrescanHelper);
            formFind.TopLevel = false;
            formFind.Dock = DockStyle.Fill;
            formFind.FormBorderStyle = FormBorderStyle.None;
            formFind.Show();
            globalPrescanHelper.A_FindAngleDispImg += formFind.DispImg;
            tbp_findAnle.Controls.Add(formFind);
            tbc_fuction.TabPages.Add(tbp_findAnle);
        }

        public void RecipeChange(PrescanParam param)
        {
           
            if (globalPrescanHelper.globalPrescanParam != null)
            {
                globalPrescanHelper.globalPrescanParam.Dispose();
            }
            globalPrescanHelper.globalPrescanParam = param;
            formFind.UpdateConfig();
            formWafer.UpdateConfig();
        }

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            globalPrescanHelper.globalPrescanParam.SaveParam();
        }

        private void btn_dualCameraCalibra_Click(object sender, EventArgs e)
        {
            DualCameraCalibration.FormDoubleCameraJudge form = new DualCameraCalibration.FormDoubleCameraJudge(globalPrescanHelper.globalDeviceCol.MainCamera,
                                                                                                               globalPrescanHelper.globalDeviceCol.FindWaferCamera,
                                                                                                               globalPrescanHelper.globalDeviceCol.mCard,
                                                                                                               globalPrescanHelper.globalDeviceCol.GetLightControl(globalPrescanHelper.globalPrescanHelperParam.FindWaferLightControlIndex),
                                                                                                               GetCameraAxisDiff);

            form.ShowDialog();
        }
        public void GetCameraAxisDiff(double rowDiff,double colDiff)
        {
            globalPrescanHelper.globalPrescanHelperParam.AxisDiffRow = rowDiff;
            globalPrescanHelper.globalPrescanHelperParam.AxisDiffColumn = colDiff;
        }

        private void btn_cylinderOn_Click(object sender, EventArgs e)
        {
            string mes="";
            if (!globalPrescanHelper.globalDeviceCol.mCard.SetWaferPlatCylinderWork(true, 1000,ref mes))
            {
                MessageBox.Show(mes);
            }
       
        }

        private void btn_cylinderOff_Click(object sender, EventArgs e)
        {
            string mes = "";
            if (!globalPrescanHelper.globalDeviceCol.mCard.SetWaferPlatCylinderWork(false, 1000,ref mes))
            {
                MessageBox.Show(mes);
            }
         
        }


        private void button1_Click(object sender, EventArgs e)
        {
            globalPrescanHelper.globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelper.globalPrescanHelperParam.PreScanAxis, (double)nud_rotateValue.Value, globalPrescanHelper.globalPrescanHelperParam.PreScanAxisVel);
            globalPrescanHelper.globalDeviceCol.mCard._Card.WaitAllAxisStop(20000);
        }

        private void tbc_fuction_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormPrescanPlat_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (formFind!=null)
            {
                formFind.DisposeData();
                globalPrescanHelper.A_FindAngleDispImg -= formFind.DispImg;
            }
            if (formWafer != null)
            {
                formWafer.DisposeData();
                globalPrescanHelper.A_FindWaferDispImg -= formWafer.DispImg;
            }
        }
    }
}
