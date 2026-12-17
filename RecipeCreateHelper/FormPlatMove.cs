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
using RecipeLibrary;

namespace RecipeCreateHelper
{
    public partial class FormPlatMove : UserControl
    {
        /// <summary>
        /// 控制卡对象
        /// </summary>
        IMotionCard _Card;
        MotionCardDevice CardDevice;
        RecipeData Recipe;
        double speed { get { return (double)numericUpDown_Speed.Value; } }

        public FormPlatMove(MotionCardDevice cardDevice, RecipeData recipe)
        {
            InitializeComponent();
            CardDevice = cardDevice;
            _Card = cardDevice._Card;
            Recipe = recipe;
        }

        int ForwardBackAxis = 0;
        int LeftRightAxis = 1;
        int CameraFocusAxis = 2;
        int RotateAxis = 3;
       

        public void UpdateLoca()
        {
            _Card.WaitAllAxisStop(5000);

            List<string> curPos;
            CardDevice.GetCurPos(out curPos);
            lbl_0AxisLoca.Text = string.Format("X:{0},Y:{1},Z:{2},A:{3}", curPos[0], curPos[1], curPos[2], curPos[3]);
            lbl_0AxisLoca.Text = curPos[0];
            for (int i = 0; i < curPos.Count; i++)
            {
                if (i==0)
                {
                    lbl_0AxisLoca.Text = curPos[0];
                }
                else if (i==1)
                {
                    lbl_1AxisLoca.Text = curPos[1];
                }
                else if (i==2)
                {
                    lbl_2AxisLoca.Text = curPos[2];
                }
                else if (i==3)
                {
                    lbl_3AxisLoca.Text = curPos[3];
                }
            }
        }

        private void FowardMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(ForwardBackAxis, (double)MoveDistancenumericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);

            UpdateLoca();

        }
           



        private void BackMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(ForwardBackAxis, -(double)MoveDistancenumericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            UpdateLoca();
        }

        private void LeftMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(LeftRightAxis, -(double)MoveDistancenumericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            UpdateLoca();
        }

        private void RightMove_Click(object sender, EventArgs e)
        {

            _Card.MoveAxisToReletive(LeftRightAxis, (double)MoveDistancenumericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);

            UpdateLoca();
        }

        private void UpMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(CameraFocusAxis, (double)numericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            UpdateLoca();
        }

        private void DownMove_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToReletive(CameraFocusAxis, -(double)numericUpDown1.Value / 1000, speed);
            _Card.WaitAllAxisStop(5000);
            UpdateLoca();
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
            Recipe.recipeBasic.FocusPos = zPos;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK != MessageBox.Show("是否设置量测焦点", "设置焦点", MessageBoxButtons.OKCancel))
                return;
            double zPos = 0;
            _Card.GetAxisPosition(2, ref zPos);
            Recipe.recipeBasic.MeasureFocusPos = zPos;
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
            UpdateLoca();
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
            UpdateLoca();
        }

        private void OpenVacuum_Click(object sender, EventArgs e)
        {
            string mes = "";
            bool haveWafer;
            if (!CardDevice.SetCylinder(true, 2000, -1, ref mes, out haveWafer)) //吸合气缸
            {
                MessageBox.Show("吸真空异常！" + mes, "报警");
            }
        }

        private void CloseVacuum_Click(object sender, EventArgs e)
        {
            string mes = "";
            bool haveWafer;
            if (CardDevice.SetCylinder(false, 2000, -1, ref mes, out haveWafer))
            {
                MessageBox.Show("关闭真空异常！" + mes, "报警");
            }
        }

        private void MoveToPutPosition_Click(object sender, EventArgs e)
        {
            string mes;
            if (!CardDevice.MoveToTakePutPosition(speed, speed, 3, out mes))
            {
                MessageBox.Show(mes);   
            }
            UpdateLoca();
        }

        private void MoveToFocusPosition_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToAbsolute(CameraFocusAxis, (double)Recipe.recipeBasic.FocusPos, 5);
            _Card.WaitAllAxisStop(10000);
            UpdateLoca();
        }
        private void button_Measure_Click(object sender, EventArgs e)
        {
            _Card.MoveAxisToAbsolute(CameraFocusAxis, (double)Recipe.recipeBasic.MeasureFocusPos, 5);
            _Card.WaitAllAxisStop(10000);
            UpdateLoca();
        }
        private void MoveRotatePosition_Click(object sender, EventArgs e)
        {
            double rotateValue = 0;
            if (Recipe.recipeBasic.RotateTypeValue == 0)
            {
                rotateValue = CardDevice.CenterPointAixs3;
            }
            else
            {
                rotateValue = Recipe.recipeBasic.RotateTypeValue;
            }
            CardDevice.MoveToCentrePosition(speed, speed, 3, rotateValue);
            UpdateLoca();
        }
    }
}
