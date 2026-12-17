using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MotionCard;
using System.Security.Policy;



namespace MotionCard
{
    public partial class FormMove : UserControl
    {
        MotionCard.IMotionCard _Card;

        MotionCardDevice mDevice;

        double speed { get { return (double)numericUpDown_Speed.Value; } }

        public FormMove()
        {
            InitializeComponent();
        }

        Action<double> SetInspectFocusValue;
        Action<int,double> SetMulitFocusValue;
        int curFocusIndex = -1;
        bool mulitFocus = false;
        int RowIndex = -1;
        int ColIndex = -1;
        int FocusIndex = 2;
        int RotateIndex = 3;

        int RowDir = 1;
        int ColDir = 1;
        //public void SetCardObj(MotionCardDevice obj,double rotateValue, double inspectFocusValue,Action<double> a_setMainFocusValue)
        //{
        //    mDevice = obj;
        //    _Card = mDevice._Card;
        //    InspectFocusValue = inspectFocusValue;

        //    RotateValue = rotateValue;
        //    mDevice.UpdatePosAction += UpdateCardPos;
        //    SetInspectFocusValue += a_setMainFocusValue;

        //}
        public void SetCardObj(MotionCardDevice obj, double rotateValue, List<FormMoveFocusInfo> formMoveFocusInfos, Action<int,double> a_setMulitFocusValue)
        {
            mDevice = obj;
            _Card = mDevice._Card;
            FormMoveFocusInfos = formMoveFocusInfos;

            RotateValue = rotateValue;
            mDevice.UpdatePosAction += UpdateCardPos;
            SetMulitFocusValue += a_setMulitFocusValue;
            RowIndex = mDevice.ImageRowAxis;
            ColIndex = mDevice.ImageColumnAxis;
            RowDir = (int)mDevice.RowAxisImageDirection;
            ColDir = (int)mDevice.ColumnAxisImageDirection;
            InitgbxFocus();
            mulitFocus = true;
        }


        public void InitgbxFocus()
        {

            gbx_focusValue.Visible = true;
            gbx_focusValue.Controls.Clear();
            int x = 20;
            int y = 20;
            int i = 0;
            foreach (FormMoveFocusInfo item in FormMoveFocusInfos)
            {
                RadioButton radioButton = new RadioButton();
                radioButton.Text = item.Name;
                radioButton.TabIndex = i;
                Point point = new Point(10, y * i + 10);
                radioButton.CheckedChanged += RadioButton_CheckedChanged;
                radioButton.Location = point;
                gbx_focusValue.Controls.Add(radioButton);
                i++;
            }
            curFocusIndex = -1;
        }


        public void AddFocusInfo(FormMoveFocusInfo formMoveFocusInfo)
        {
            FormMoveFocusInfos.Add(formMoveFocusInfo);
            InitgbxFocus();
        }

        public void DelFocusInfo(int index)
        {
            if (index!=-1)
            {
                FormMoveFocusInfos.RemoveAt(index);
                InitgbxFocus();
            }
      
        }

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            if (radioButton.Checked)
            {
                curFocusIndex = radioButton.TabIndex;
            }

        }

        public void SetCardObj(MotionCardDevice obj)
        {
            mDevice = obj;
            _Card = mDevice._Card;
            mDevice.UpdatePosAction += UpdateCardPos;
            RowIndex = mDevice.ImageRowAxis;
            ColIndex = mDevice.ImageColumnAxis;
        }

        public void UpdateFocusValue(double value)
        {
            InspectFocusValue = value;
        }

        #region 属性定义
        //int ForwardBackAxis = 0;
        //int LeftRightAxis = 1;
        //int CameraFocusAxis = 2;
        //int RotateAxis = 3;

        double RotateValue;
        double InspectFocusValue;

        double SubFocusValue;

        List<FormMoveFocusInfo> FormMoveFocusInfos;
        #endregion

        private void FormMove_Load(object sender, EventArgs e)
        {
        
        }

        private void FowardMove_Click(object sender, EventArgs e)
        {
            double dist = (double)MoveDistancenumericUpDown1.Value / 1000;
            dist = dist * RowDir;
          
            _Card.MoveAxisToReletive(RowIndex, -dist, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
        }

        private void BackMove_Click(object sender, EventArgs e)
        {
            double dist = (double)MoveDistancenumericUpDown1.Value / 1000;
            dist = dist * RowDir;
          
            _Card.MoveAxisToReletive(RowIndex, dist, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
        }

        private void LeftMove_Click(object sender, EventArgs e)
        {
            double dist = (double)MoveDistancenumericUpDown1.Value / 1000;
            dist = dist * ColDir;
           
            _Card.MoveAxisToReletive(ColIndex, -dist, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
           
        }

        private void RightMove_Click(object sender, EventArgs e)
        {
            double dist = (double)MoveDistancenumericUpDown1.Value / 1000;
            dist = dist * ColDir;
           
            _Card.MoveAxisToReletive(ColIndex, dist, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
        }

        private void UpMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(FocusIndex, (double)numericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
        }

        private void DownMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(FocusIndex, -(double)numericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
        }
      
        /// <summary>
        /// 逆时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ContraRotate_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(RotateIndex, (double)numericUpDown2.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
        }

        /// <summary>
        /// 顺时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ClockwiseRotate_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(RotateIndex, -(double)numericUpDown2.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            mDevice.UpdatePos();
        }

        private void OpenVacuum_Click(object sender, EventArgs e)
        {
            string mes = "";
            bool haveWafer;
            if (!mDevice.SetCylinder(true, 2000, -1, ref mes, out haveWafer))
            {
                MessageBox.Show("吸真空异常！" + mes, "报警");
            }
        }

        private void CloseVacuum_Click(object sender, EventArgs e)
        {
            string mes = "";
            bool haveWafer;
            if (!mDevice.SetCylinder(false, 1000, -1, ref mes, out haveWafer))
            {
                MessageBox.Show("吸真空异常！" + mes, "报警");
            }
        }

        private void MoveToPutPosition_Click(object sender, EventArgs e)
        {
            string mes;
            if (mDevice.MoveToTakePutPosition(speed, speed, 3, out mes))
            {
                MessageBox.Show(mes, "报警");
            }
            mDevice.UpdatePos();
        }

        private void MoveToFocusPosition_Click(object sender, EventArgs e)
        {
            if (mulitFocus)
            {
                if (curFocusIndex!=-1)
                {
                    _Card.MoveAxisToAbsolute(FocusIndex, FormMoveFocusInfos[curFocusIndex].FocusAxisValue, 5);
                }
                else
                {
                    MessageBox.Show("未选择对焦项");
                }
            }
            else
            {
                _Card.MoveAxisToAbsolute(FocusIndex, InspectFocusValue, 5);
            }
            _Card.WaitAllAxisStop(10000);
            mDevice.UpdatePos();

        }
       
        private void MoveRotatePosition_Click(object sender, EventArgs e)
        {

            double rotateValue = 0;
            if (RotateValue == 0)
            {
                rotateValue = mDevice.CenterPointAixs3;
            }
            else
            {
                rotateValue = RotateValue;
            }

            mDevice.MoveToCentrePosition(speed, speed, 3, rotateValue);
            mDevice.UpdatePos();
        }

        private void MoveZDis1_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = (decimal)mDevice.MoveZDis1;
        }

        private void MoveZDis2_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = (decimal)mDevice.MoveZDis2;
        }

        private void MoveZDis3_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = (decimal)mDevice.MoveZDis3;
        }

        private void MoveQDis1_Click(object sender, EventArgs e)
        {
            numericUpDown2.Value = (decimal)mDevice.MoveQDis1;
        }

        private void MoveQDis2_Click(object sender, EventArgs e)
        {
            numericUpDown2.Value = (decimal)mDevice.MoveQDis2;
        }

        private void MoveQDis3_Click(object sender, EventArgs e)
        {
            numericUpDown2.Value = (decimal)mDevice.MoveQDis3;
        }

        private void MoveDis1_Click(object sender, EventArgs e)
        {
            MoveDistancenumericUpDown1.Value = (decimal)mDevice.MoveXYDis1;
        }

        private void MoveDis2_Click(object sender, EventArgs e)
        {
            MoveDistancenumericUpDown1.Value = (decimal)mDevice.MoveXYDis2;
        }

        private void MoveDis3_Click(object sender, EventArgs e)
        {
            MoveDistancenumericUpDown1.Value = (decimal)mDevice.MoveXYDis3;
        }

        private void MoveDis4_Click(object sender, EventArgs e)
        {
            MoveDistancenumericUpDown1.Value = (decimal)mDevice.MoveXYDis4;
        }

        private void MoveDis5_Click(object sender, EventArgs e)
        {
            MoveDistancenumericUpDown1.Value = (decimal)mDevice.MoveXYDis5;
        }

        //晶粒当前坐标和移动的偏移值
        private double AxisRow = 0;
        private double AxisCol = 0;
        private double AxisZ = 0;
        private double AxisA = 0;

        private double WaferCurRowAxis = 0;
        private double WaferCurColAxis = 0;
        private double WaferCurZAxis = 0;
        private double WaferCurAAxis = 0;

        private double WaferCurRowOffset = 0;
        private double WaferCurColOffset = 0;
        private double WaferCurZOffset = 0;
        private double WaferCurAOffset = 0;

        public void UpdateCardPos(List<string> PosEs)
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    mDevice.WaitMutlAxisStop(new int[] { RowIndex, ColIndex, FocusIndex, RotateIndex }, 15000);
                    List<string> curPos;
                    System.Threading.Thread.Sleep(500);
                    mDevice.GetCurPos(out curPos);
                    label_AxisText.Text = string.Format("R:{0},C:{1},Z:{2},A:{3}", curPos[0], curPos[1], curPos[2], curPos[3]);
                    double.TryParse(curPos[0], out AxisRow);
                    double.TryParse(curPos[1], out AxisCol);
                    double.TryParse(curPos[2], out AxisZ);
                    double.TryParse(curPos[3], out AxisA);
                    WaferCurRowOffset = AxisRow - WaferCurRowAxis;
                    WaferCurColOffset = AxisCol - WaferCurColAxis;
                    WaferCurAOffset = AxisA - WaferCurAAxis;
                    WaferCurZOffset = AxisZ - WaferCurZAxis;
                    lbl_rAxisDif.Text = string.Format("R:{0}", WaferCurRowOffset.ToString("f4"));
                    lbl_cAxisDif.Text = string.Format("C:{0}", WaferCurColOffset.ToString("f4"));
                    lbl_aAxisDif.Text = string.Format("A:{0}", WaferCurAOffset.ToString("f4"));
                    lbl_zAxisDif.Text = string.Format("Z:{0}", WaferCurZOffset.ToString("f4"));
                }));
            }
            catch (Exception ex)
            {
                //刷新错误
            }
        }

        private void btn_setCurFocus_Click(object sender, EventArgs e)
        {
            if (curFocusIndex != -1)
            {
                if (DialogResult.OK != MessageBox.Show("是否设置"+ FormMoveFocusInfos[curFocusIndex].Name + "焦点", "设置焦点", MessageBoxButtons.OKCancel))
                    return;
                //以脉冲为单位
                double zPos = 0;
                _Card.GetAxisPosition(2, ref zPos);
                FormMoveFocusInfos[curFocusIndex].FocusAxisValue = zPos;
                if (SetMulitFocusValue != null)
                {
                    SetMulitFocusValue(curFocusIndex,zPos);
                }
            }
            
        }

        private void btn_resetDif_Click(object sender, EventArgs e)
        {
            lbl_rAxisDif.Text = string.Empty;
            lbl_cAxisDif.Text = string.Empty;
            lbl_aAxisDif.Text = string.Empty;
        }

        private void btn_getLocal_Click(object sender, EventArgs e)
        {
            mDevice.WaitMutlAxisStop(new int[] { RowIndex, ColIndex, FocusIndex, RotateIndex }, 15000);
            List<string> curPos;
            System.Threading.Thread.Sleep(500);
            mDevice.GetCurPos(out curPos);
            label_AxisText.Text = string.Format("R:{0},C:{1},Z:{2},A:{3}", curPos[0], curPos[1], curPos[2], curPos[3]);
            double.TryParse(curPos[0], out WaferCurRowAxis);
            double.TryParse(curPos[1], out WaferCurColAxis);
            double.TryParse(curPos[2], out WaferCurZAxis);
            double.TryParse(curPos[3], out WaferCurAAxis);
            lbl_rAxisDif.Text = string.Format("0.0");
            lbl_cAxisDif.Text = string.Format("0.0");
            lbl_zAxisDif.Text = string.Format("0.0");
            lbl_aAxisDif.Text = string.Format("0.0");
        }

        private void cbx_baseOnImage_CheckedChanged(object sender, EventArgs e)
        {

        }
    }

    public class FormMoveFocusInfo
    {
        public FormMoveFocusInfo(string name,double focusAxisValue)
        {
            Name = name;
            FocusAxisValue = focusAxisValue;
        }  
        public string Name { get; set; }
        public double FocusAxisValue { get; set; } 
    }
}
