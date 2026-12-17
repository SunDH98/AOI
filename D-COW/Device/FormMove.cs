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
using PublicFuctionMeth;
using RecipeLibrary;

namespace D_AOISystem
{
    public partial class FormMove : UserControl
    {
        MotionCard.IMotionCard _Card {get {return HW.Instance.mCard._Card;}}

        MotionCardDevice mDevice { get { return HW.Instance.mCard; } }

        double speed { get { return (double)numericUpDown_Speed.Value; } }

        public FormMove()
        {
            InitializeComponent();
        }

  
        int CameraFocusAxis = 2;
        int RotateAxis = 3;
        //double pulse, screw;
        double moveDistance = 1000;
        public bool BaseOnPlat { get; set; } = false;

        private void FormMove_Load(object sender, EventArgs e)
        {
          
        }

        private void FowardMove_Click(object sender, EventArgs e)
        {
            if (BaseOnPlat)
            {
                if (HW.Instance.mCard.RowAxisImageDirection == AxisImageDirection.同向)
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageRowAxis, -moveDistance / 1000, speed);
                }
                else
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageRowAxis, moveDistance / 1000, speed);
                }
            }
            else
            {
                _Card.MoveAxisToReletive(HW.Instance.mCard.ImageRowAxis, moveDistance / 1000, speed);
            }
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        private void BackMove_Click(object sender, EventArgs e)
        {
            if (BaseOnPlat)
            {
                if (HW.Instance.mCard.RowAxisImageDirection == AxisImageDirection.同向)
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageRowAxis, moveDistance / 1000, speed);
                }
                else
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageRowAxis, -moveDistance / 1000, speed);
                }
            }
            else
            {
                _Card.MoveAxisToReletive(HW.Instance.mCard.ImageRowAxis, -moveDistance / 1000, speed);
            }
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        private void LeftMove_Click(object sender, EventArgs e)
        {

            if (BaseOnPlat)
            {
                if (HW.Instance.mCard.RowAxisImageDirection == AxisImageDirection.同向)
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageColumnAxis, -moveDistance / 1000, speed);
                }
                else
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageColumnAxis, moveDistance / 1000, speed);
                }
            }
            else
            {
                _Card.MoveAxisToReletive(HW.Instance.mCard.ImageColumnAxis, moveDistance / 1000, speed);
            }
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        private void RightMove_Click(object sender, EventArgs e)
        {
            if (BaseOnPlat)
            {
                if (HW.Instance.mCard.RowAxisImageDirection == AxisImageDirection.同向)
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageColumnAxis, moveDistance / 1000, speed);
                }
                else
                {
                    _Card.MoveAxisToReletive(HW.Instance.mCard.ImageColumnAxis, -moveDistance / 1000, speed);
                }
            }
            else
            {
                _Card.MoveAxisToReletive(HW.Instance.mCard.ImageColumnAxis, -moveDistance / 1000, speed);
            }
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        private void UpMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(CameraFocusAxis, (double)numericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        private void DownMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(CameraFocusAxis, -(double)numericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        /// <summary>
        /// 设定对焦距离
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_ZPos_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK != MessageBox.Show("是否设置检测焦点", "设置焦点", MessageBoxButtons.OKCancel))
                return;
            //以脉冲为单位
            double zPos = 0;
            _Card.GetAxisPosition(2, ref zPos);
            RecipeData.Instance.recipeBasic.FocusPos = zPos;
        }
      
        /// <summary>
        /// 逆时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ContraRotate_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(RotateAxis, (double)numericUpDown2.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        /// <summary>
        /// 顺时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ClockwiseRotate_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(RotateAxis, -(double)numericUpDown2.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            HW.Instance.mCard.UpdatePos();
        }

        private void OpenVacuum_Click(object sender, EventArgs e)
        {
            string mes = "";
            bool haveWafer;
         

            if (!mDevice.SetCylinder(true, 3000, -1, ref mes, out haveWafer))
            {
                MessageBox.Show("吸真空异常！" + mes, "报警");

            }
        }

        private void CloseVacuum_Click(object sender, EventArgs e)
        {
            string mes = "";
            bool haveWafer;

            if (!mDevice.SetCylinder(false, 3000, -1, ref mes, out haveWafer))
            {
                MessageBox.Show("吸真空异常！" + mes, "报警");

            }
        }

        private void MoveToPutPosition_Click(object sender, EventArgs e)
        {
            string mes;
            if (mDevice.MoveToTakePutPosition(speed, speed, 3, out mes))
            {
                Log.Error(mes);
            }
            HW.Instance.mCard.UpdatePos();
        }

        private void MoveToFocusPosition_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToAbsolute(CameraFocusAxis, (double)RecipeData.Instance.recipeBasic.FocusPos, 5);
            _Card.WaitAllAxisStop(10000);
            HW.Instance.mCard.UpdatePos();
        }
      
        private void MoveRotatePosition_Click(object sender, EventArgs e)
        {
            //int WaitTime = 5000;
            //if (!mDevice.SetCylinder(1, WaitTime)) //吸合气缸
            //{
            //    MessageBox.Show("吸真空异常！", "报警");
            //}

            //_Card.MoveAxisToAbsolute(CameraFocusAxis, (double)RecipeData.Instance.FocusPos, speed);
            //_Card.WaitAllAxisStop(5000);
            double rotateValue = 0;
            if (RecipeData.Instance.recipeBasic.RotateTypeValue==0)
            {
                rotateValue = HW.Instance.mCard.CenterPointAixs3;
            }
            else
            {
                rotateValue = RecipeData.Instance.recipeBasic.RotateTypeValue;
            }

            mDevice.MoveToCentrePosition(speed, speed, 3, rotateValue);
            HW.Instance.mCard.UpdatePos();
        }
        

        private void MoveZDis1_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = (decimal)HW.Instance.mCard.MoveZDis1;
        }

        private void MoveZDis2_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = (decimal)HW.Instance.mCard.MoveZDis2;
        }

        private void MoveZDis3_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = (decimal)HW.Instance.mCard.MoveZDis3;
        }

        private void MoveQDis1_Click(object sender, EventArgs e)
        {
            numericUpDown2.Value = (decimal)HW.Instance.mCard.MoveQDis1;
        }

        private void MoveQDis2_Click(object sender, EventArgs e)
        {
            numericUpDown2.Value = (decimal)HW.Instance.mCard.MoveQDis2;
        }

        private void MoveQDis3_Click(object sender, EventArgs e)
        {
            numericUpDown2.Value = (decimal)HW.Instance.mCard.MoveQDis3;
        }

        private void MoveDis1_Click(object sender, EventArgs e)
        {
            moveDistance = HW.Instance.mCard.MoveXYDis1;
            if (BaseOnPlat)
            {
                moveDistance = 0 - moveDistance;
            }
        }

        private void MoveDis2_Click(object sender, EventArgs e)
        {
            moveDistance = HW.Instance.mCard.MoveXYDis2;
            if (BaseOnPlat)
            {
                moveDistance = 0 - moveDistance;
            }
        }

        private void MoveDis3_Click(object sender, EventArgs e)
        {
            moveDistance = HW.Instance.mCard.MoveXYDis3;
            if (BaseOnPlat)
            {
                moveDistance = 0 - moveDistance;
            }
        }

        private void MoveDis4_Click(object sender, EventArgs e)
        {
            moveDistance = HW.Instance.mCard.MoveXYDis4;
            if (BaseOnPlat)
            {
                moveDistance = 0 - moveDistance;
            }
        }

        private void MoveDis5_Click(object sender, EventArgs e)
        {
            moveDistance = HW.Instance.mCard.MoveXYDis5;
            if (BaseOnPlat)
            {
                moveDistance = 0 - moveDistance;
            }
        }

        private void MoveDistancenumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            moveDistance = Convert.ToDouble(MoveDistancenumericUpDown1.Value);
        }

        private void cbx_baseOnImage_CheckedChanged(object sender, EventArgs e)
        {
            BaseOnPlat = cbx_baseOnImage.Checked;
        }
    }
}
