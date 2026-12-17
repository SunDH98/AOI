using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace MotionCard
{
    public partial class MotionCardUC : UserControl
    {
        public IMotionCard Card;
        MotionCardManager manager = new MotionCardManager();
        MotionCardConfig CardConfig=new MotionCardConfig();
        string path = Application.StartupPath + "\\MotionCardConfig.xml";
        Timer t1 = new Timer();
        double pos = 0;

        public int CurrentAxis = 0;

        //int CurrentAixs { get { return int.Parse(comboBox_AxisID.Text); } }

        private void comboBox_AxisID_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentAxis = int.Parse(comboBox_AxisID.Text);
            textBox_SPEL.Text = CardConfig.AxisParams[CurrentAxis].PelPos.ToString();
            textBox_SMEL.Text = CardConfig.AxisParams[CurrentAxis].MelPos.ToString();
        }


        public MotionCardUC()
        {
            InitializeComponent();

            if(File.Exists(path))
            {
                CardConfig = XMLSerializer<MotionCardConfig>.Load(path);  
            }
            else
            {
                XMLSerializer<MotionCardConfig>.Save(CardConfig, path);
            }


            propertyGrid1.SelectedObject = CardConfig;

            t1.Tick += T1_Tick;
            t1.Interval = 50;

            //foreach (string item in Enum.GetNames(typeof(MCardType)))
            //{
            //    comboBox_CardTye.Items.Add(item);
            //}
        }

        public void AttachForm(MotionCardManager mCard )
        {
            Card = mCard._Card;
            CardConfig = mCard.config;
            manager = mCard;

            propertyGrid1.SelectedObject = null;
            propertyGrid1.SelectedObject = CardConfig;
        }

        private void T1_Tick(object sender, EventArgs e)
        {
            Card.GetAxisPosition(CurrentAxis, ref pos);
            textBox_Pos.Text = pos.ToString();

        }

        public void button_OpenCard_Click(object sender, EventArgs e)
        {

            OpenCard();

        }

        public void OpenCard()
        {
            try
            {

                manager.InitMotionCard();
                Card = manager._Card;

                textBox_SPEL.Text = CardConfig.AxisParams[CurrentAxis].PelPos.ToString();
                textBox_SMEL.Text = CardConfig.AxisParams[CurrentAxis].MelPos.ToString();


                groupBox1.Enabled = true;
                groupBox2.Enabled = true;
                groupBox5.Enabled = true;
                groupBox6.Enabled = true;

            }
            catch (Exception ex)
            {
                
                MessageBox.Show("打开轴卡失败,\n"+ ex.ToString());
                throw;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            XMLSerializer<MotionCardConfig>.Save(CardConfig, path);

            Card.SetAxisParameters(CurrentAxis);

        }

        public void button_Init_Click(object sender, EventArgs e)
        {
            CardInit();
        }

        public void CardInit()
        {

            if (Card.Initialize() && Card.Open())
            {

                for (int i = 0; i < CardConfig.AxisCount; i++)
                {
                    if (!comboBox_AxisID.Items.Contains(i))
                    {
                        comboBox_AxisID.Items.Add(i);
                    }
                }

                for (int i = 0; i < CardConfig.AxisCount; i++)
                {
                    Card.SetAxisParameters(i);
                }

                comboBox_AxisID.Enabled = true;
                t1.Start();
            }
            else
            {
                //throw new Exception("");
                MessageBox.Show("轴卡初始化失败！");
            }
        }


        public void UpadteFormMain()
        {
            for (int i = 0; i < CardConfig.AxisCount; i++)
            {
                if (!comboBox_AxisID.Items.Contains(i))
                {
                    comboBox_AxisID.Items.Add(i);
                }
            }

            comboBox_AxisID.Enabled = true;

            groupBox1.Enabled = true;
            groupBox2.Enabled = true;
            groupBox5.Enabled = true;
            groupBox6.Enabled = true;
        }

        public void ServoOnAll()
        {
            for (int i = 0; i < CardConfig.AxisCount; i++)
            {
                Card.AxisPower(i, true);
            }
        }

        private void button_SvON_Click(object sender, EventArgs e)
        {
            Card.AxisPower(CurrentAxis, true);
        }

        private void button_SvOFF_Click(object sender, EventArgs e)
        {
            Card.AxisPower(CurrentAxis, false);
        }

        private void button_AlarmClr_Click(object sender, EventArgs e)
        {
            //Card.ResetStatus();
            Card.ResetAxisStatus(CurrentAxis);
        }



        private void button_JogN_MouseDown(object sender, MouseEventArgs e)
        {
            Card.StartJOGMove(CurrentAxis, Direction.Negative,int.Parse(textBox_Vel.Text));
        }

        private void button_JogN_MouseUp(object sender, MouseEventArgs e)
        {
            Card.StopJOGMove(CurrentAxis);
        }

        private void button_JogP_MouseDown(object sender, MouseEventArgs e)
        {
            Card.StartJOGMove(CurrentAxis, Direction.Positive,int.Parse(textBox_Vel.Text));
        }

        private void button_JogP_MouseUp(object sender, MouseEventArgs e)
        {
            Card.StopJOGMove(CurrentAxis);
        }



        private void button_Action_Click(object sender, EventArgs e)
        {
            if (Card.IsMoving(CurrentAxis))
            {
                Card.StopAxis(CurrentAxis);
                return;
            }

            double tarPos = double.Parse(textBox_Targe.Text);

            if(radioButton_INC.Checked)
            {
                //Card.MoveAxisToReletive(CurrentAixs, tarPos, CardConfig.AxisParams[CurrentAixs].MaxVelocity);
                Card.MoveAxisToReletive(CurrentAxis, tarPos, int.Parse(textBox_Vel.Text));
            }
            else
            {
                if (CardConfig.AxisParams[CurrentAxis].isHomed == 0)
                    return;//没有回原点

                //Card.MoveAxisToAbsolute(CurrentAixs, tarPos, CardConfig.AxisParams[CurrentAixs].MaxVelocity);
                Card.MoveAxisToAbsolute(CurrentAxis, tarPos, int.Parse(textBox_Vel.Text));
            }
        }

        private void button_IO_ON_Click(object sender, EventArgs e)
        {
            Card.WriteIO(int.Parse(textBox_IO.Text), 1);
        }

        private void button_IO_OFF_Click(object sender, EventArgs e)
        {
            Card.WriteIO(int.Parse(textBox_IO.Text), 0);
        }

        private void button_IO_Read_Click(object sender, EventArgs e)
        {
            int rst;
            Card.ReadIO(int.Parse(textBox_IO.Text), out rst);
            textBox_IO_statue.Text = rst.ToString();
        }

        private void button_Stop_Click(object sender, EventArgs e)
        {
            Card.StopAxis(CurrentAxis);
        }

        private void button_home_Click(object sender, EventArgs e)
        {
            if (Card.IsMoving(CurrentAxis))
            {
                return;
            }

            Card.SetHomeStatue(CurrentAxis, false);
            if(Card.GoHomeAxis(CurrentAxis))
            {
                bool isOk = false;

                new Action(() =>
                {
                    while(Card.IsMoving(CurrentAxis))
                    {
                        System.Threading.Thread.Sleep(50);
                    }

                    Card.SetHomeStatue(CurrentAxis, true);

                    isOk = true;

                }).BeginInvoke(new AsyncCallback((s) => { }), isOk);
            }
        }

        public bool ReScanField()
        {
            if (Card.Initialize() && Card.ScanField() && Card.Open())
            {

                foreach (int item in comboBox_AxisID.Items)
                {
                    Card.ResetAxisStatus(item);
                }


                MessageBox.Show("扫描总线成功");
                return true;
            }
            else
            {
                MessageBox.Show("扫描总线失败");
                return false;
            }
        }

        private void button_ScanField_Click(object sender, EventArgs e)
        {
            ReScanField();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CardConfig.AxisParams[CurrentAxis].PelPos = double.Parse(textBox_SPEL.Text);
            Card.SetAxisParameters(CurrentAxis);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CardConfig.AxisParams[CurrentAxis].PelPos = double.Parse(textBox_Pos.Text);
            Card.SetAxisParameters(CurrentAxis);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            CardConfig.AxisParams[CurrentAxis].MelPos = double.Parse(textBox_SMEL.Text);
            Card.SetAxisParameters(CurrentAxis);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CardConfig.AxisParams[CurrentAxis].MelPos = double.Parse(textBox_Pos.Text);
            Card.SetAxisParameters(CurrentAxis);
        }

        private void button_AppalyPara_Click(object sender, EventArgs e)
        {
            Card.SetAxisParameters(CurrentAxis);
        }
    }
}
