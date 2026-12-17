/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：8be22f0d-e35a-4e94-b691-400d34cb9214
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/5/25 14:07:10
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Flow_Control_UC;
using System.Threading;
using DScriptPlus;

namespace D_AOISystem
{
    public class Auto
    {
        public ScriptTextcs script = new ScriptTextcs();



        public FlowControl fc;
        public DscriptPlus js;

        public Action<DscriptPlus> ObjectBind;

        //定义10个上升沿，和是个定时器（应用之前请实例化）
        public TrigUp[] tripUp = new TrigUp[100];

        public TimeS[] timeS = new TimeS[100];

        //局部变量
        public bool[] LB = Enumerable.Repeat<bool>(false, 500).ToArray();
        public int[] LW = Enumerable.Repeat<int>(0, 100).ToArray();
        public double[] LD = Enumerable.Repeat<double>(0, 100).ToArray();

        //使用独立定时器
        public System.Windows.Forms.Timer t1 = new System.Windows.Forms.Timer();
        public int NextStep
        {
            set
            {
                fc.NextStep = value;
            }
        }

        public int CurrentStep
        {
            get
            {
                return fc.CurrentStep;
            }

        }

        public Auto(FlowControl fc, DscriptPlus js)
        {
            this.fc = fc;
            this.js = js;

 
            js.ObjectAttach += ObjectAttachMethod;//脚本对象关联

            js.SendCommentAction += SendComment;

            fc.FlowStop += FlowStop;
            
            //实例化上升沿和定时器
            InitTimer();

            //定时器更新
            t1.Interval = 100;
            t1.Tick += t1_Tick;
            t1.Start();

        }
        
        public void Wait(bool isok)
        {
            fc.WaitFinish(isok);
        }
        public void Wait(Func<bool> predicate)
        {
            fc.WaitFinish(predicate);
        }
        void FlowStop()
        {

        }

        void SendComment(Dictionary<int,string> StepCommnet)
        {
            fc.stepComment = StepCommnet;
        }


        int oldstep = -1;
        public void UpdateUI()
        {

            if (fc.CurrentStep == oldstep) return;

            if (fc.CurrentStep == -1) return;

            js.ShowStep(fc.CurrentStep);

            oldstep = fc.CurrentStep;
        }


        private void t1_Tick(object sender, EventArgs e)
        {
            fc.UpdateUI();

            UpdateUI();//是否让脚本跳步显示

            foreach (var item in timeS)
            {
                item.Update();
            }
        }

        //对象关联
        private void ObjectAttachMethod()
        {

            //调试对象传入
            script.auto = this;

            js.Engine.auto = this;
            //界面脚本绑定
            js.AddObject("auto", this);


            if (ObjectBind != null)
            {
                ObjectBind(js);
            }

        }


        private void InitTimer()
        {
            for (int i = 0; i < tripUp.Length; i++)
            {
                tripUp[i] = new TrigUp();
            }

            for (int i = 0; i < timeS.Length; i++)
            {
                timeS[i] = new TimeS();
            }
        }


        public void Start()
        {

            //自动控制流程关联
            if (fc != null)
            {
                fc.CommentAnalyze();
                fc.AutoRun += AutoR;  //事件绑定
                //fc.FlowStop += FcStop;//触发停止函数
                //fc.StatueSwitch += StatueSwitch; //手自动变化
                fc.Auto.Start(); //打开扫描循环
            }
        }

        //被绑定之后，就会循环执行，流程执行函数
        private void AutoR()
        {

            if (js.isCompileOk != true) return;    //编译出错就退出

            try
            {
                ////正常使用
                js.Engine.start();

                //调试脚本循环
                //script.start();

            }
            catch (Exception ex)
            {
                if (js.outShow != null) js.outShow.Print(ex.ToString());
                js.isCompileOk = false;
            }

            CheckAll();//定时器和上升沿检查，此项必要

            if (fc.isPause) fc.CurrentStep = 10000;//如果暂定，就跳到-1空步
            if (fc.isStop)
            {
                fc.CurrentStep = 10;//如果暂定，就跳到-1空步
            }
        }


        /// <summary>
        /// 上升沿和定时器检查
        /// </summary>
        private void CheckAll()
        {
            foreach (TrigUp item in tripUp)
            {
                if (item != null) item.Check();

            }

            foreach (TimeS item in timeS)
            {
                if (item != null) item.Check();
            }
        }

    }
}
