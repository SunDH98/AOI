using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainFlow
{
    public enum RobotType
    {
        下手臂=1,
        上手臂=2
    }
    public enum AxisType
    {
        R1 = 1,
        R2 = 2,
        Z = 3,
        T = 4
    }
    public partial class RobotControl : UserControl
    {
        Command cmd;


        public RobotControl()
        {
            InitializeComponent();
            comboBox_robotType.DataSource = Enum.GetNames(typeof(RobotType));
            comboBox_axisType.DataSource = Enum.GetNames(typeof(AxisType));
            cbx_workPoints.DataSource = Enum.GetNames(typeof(RobotWorkPoint));
        }



        public void AttachObject(Command cmd)
        {
            this.cmd = cmd;

            comboBox_CstIdx.DataBindings.Add(new Binding("SelectedIndex", this, "cstNo"));
            comboBox_WaferIdx.DataBindings.Add(new Binding("SelectedIndex", this, "waferNo"));
            comboBox_WaferSize.DataBindings.Add(new Binding("Text", this, "waferSize"));
           
        }
    

        /// <summary>
        /// 料框ID
        /// </summary>
        public int cstNo { set; get; } = 1;
        public int waferNo { set; get; } = 1;
        public int waferSize { set; get; } = 4;

        public AxisType axisType { set; get; } = AxisType.R1;
        public RobotType robotType { set; get; } = RobotType.下手臂;
        public RobotWorkPoint workPoint { set; get; } = RobotWorkPoint.载台工作位;
        private async void button_PutWafer_Click(object sender, EventArgs e)
        {
            //异步调用
            if (cstNo == 8 || cstNo == 9)
            {
                List<string> rst = await cmd.SendCmdAsynch(string.Format("#PUT {0},{1},{2}", cstNo, 1, (int)robotType));
            }
            else
            {
                List<string> rst = await cmd.SendCmdAsynch(string.Format("#PUT {0},{1},{2}", cstNo, waferNo, (int)robotType));
            }
            //以下可以分析返回值操作
        }

        private async void button_GetWafer_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#GET {0},{1},{2}", cstNo, waferNo, (int)robotType));
        }

        private async void button_Init_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#ORG"));

            if(rst.Count>0)
            {
                MessageBox.Show("初始化失败");
            }
            else
            {
                MessageBox.Show("初始化成功");
            }
        }

        private async void button_ClrAlarm_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#CLR"));
        }

        private async void button_Stop_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#AES"),false);
          
        }

        private async void button_Mapping_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#MAP {0}", cstNo));

            rst = await cmd.SendCmdAsynch(string.Format("#MCD {0}", cstNo));

            if (rst == null) return;

            string rt = "";
            foreach (var item in rst)
            {
                rt += item;
            }

            MessageBox.Show("结果为" + rt);
        }

    
        private async void button_JogP_MouseDown(object sender, MouseEventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#JOG {0},{1}", (int)axisType, 1), false);
        }

        private async void button_JogP_MouseUp(object sender, MouseEventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#ASS"), false);
        }

        private async void button_JogD_MouseDown(object sender, MouseEventArgs e)
        {
            int axisNo = comboBox_axisType.SelectedIndex+1;
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#JOG {0},{1}", (int)axisType, -1), false);
        }

        private async void button_JogD_MouseUp(object sender, MouseEventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#ASS"), false);
        }


        private async void button_upOpen_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#GRIP {0},{1}",2, 1), false);
        }

        private async void button_upClose_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#GRIP {0},{1}",2, 0), false);
        }

        private async void btn_downOpen_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#GRIP {0},{1}", 1, 1), false);
        }

        private async void btn_downClose_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#GRIP {0},{1}", 1, 0), false);
        }

        private async void button_SetSpeed_Click(object sender, EventArgs e)
        {
            int speed = Convert.ToInt16(nud_speed.Value);
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#WJSS {0}", speed), false);
        }

        private async void button_MoveInc_Click(object sender, EventArgs e)
        {
            
            int moveDist = Convert.ToInt32(txt_moveDist.Text);
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#LMI {0},{1}", (int)axisType, moveDist), false);
        }

        private async void btn_home_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#HOME {0}", (int)axisType), false);
        }

        private async void btn_readyPoint_Click(object sender, EventArgs e)
        {

            List<string> rst = await cmd.SendCmdAsynch(string.Format("#GRDY {0},{1},{2}", cstNo, waferNo, (int)robotType), false);
        }

        private async void btn_moveWorkPoint_Click(object sender, EventArgs e)
        {
           
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#POM {0}", (int)workPoint), false);
        }

        private async void btn_enableOn_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#ENABLE {0}", (int)axisType), false);
        }

        private async void btn_enableOff_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#DISABLE {0}", (int)axisType), false);
        }

        private void btn_moreSet_Click(object sender, EventArgs e)
        {
            RobotParamForm robotParamForm = new RobotParamForm(this.cmd);
            robotParamForm.Show();
        }

        private void comboBox_ArmNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            robotType = (RobotType)Enum.Parse(typeof(RobotType), comboBox_robotType.SelectedItem.ToString());
        }

        private void comboBox_AxisNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            axisType = (AxisType)Enum.Parse(typeof(AxisType), comboBox_axisType.SelectedItem.ToString());
        }

        private void cbx_workPoints_SelectedIndexChanged(object sender, EventArgs e)
        {
            workPoint = (RobotWorkPoint)Enum.Parse(typeof(RobotWorkPoint), cbx_workPoints.SelectedItem.ToString());
        }

        private async void btn_pause_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#PAUSE"), false);
        }

        private async void Brtn_align_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#YALG {0}", waferSize), false);
        }

        private async void Btn_alignHome_Click(object sender, EventArgs e)
        {
            List<string> rst = await cmd.SendCmdAsynch(string.Format("#YORG {0}", waferSize), false);
        }
    }
}
