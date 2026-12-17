namespace EquipSecsNet
{
    partial class MianView
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MianView));
            this.buttonComunication = new System.Windows.Forms.Button();
            this.buttonVariable = new System.Windows.Forms.Button();
            this.buttonAlarm = new System.Windows.Forms.Button();
            this.buttonEvent = new System.Windows.Forms.Button();
            this.buttonConstant = new System.Windows.Forms.Button();
            this.buttonRemoteContrl = new System.Windows.Forms.Button();
            this.buttonTerminalMessages = new System.Windows.Forms.Button();
            this.buttonAutoFlow = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelControlState = new System.Windows.Forms.Label();
            this.labelCommState = new System.Windows.Forms.Label();
            this.groupBoxShow = new System.Windows.Forms.GroupBox();
            this.panelShow = new System.Windows.Forms.Panel();
            this.buttonRecipe = new System.Windows.Forms.Button();
            this.buttonApplicationDemo = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBoxShow.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonComunication
            // 
            this.buttonComunication.BackColor = System.Drawing.Color.Transparent;
            this.buttonComunication.Location = new System.Drawing.Point(20, 90);
            this.buttonComunication.Margin = new System.Windows.Forms.Padding(4);
            this.buttonComunication.Name = "buttonComunication";
            this.buttonComunication.Size = new System.Drawing.Size(250, 40);
            this.buttonComunication.TabIndex = 0;
            this.buttonComunication.Text = "通讯";
            this.buttonComunication.UseVisualStyleBackColor = false;
            this.buttonComunication.Click += new System.EventHandler(this.buttonComunication_Click);
            // 
            // buttonVariable
            // 
            this.buttonVariable.BackColor = System.Drawing.Color.Transparent;
            this.buttonVariable.Location = new System.Drawing.Point(20, 140);
            this.buttonVariable.Margin = new System.Windows.Forms.Padding(4);
            this.buttonVariable.Name = "buttonVariable";
            this.buttonVariable.Size = new System.Drawing.Size(250, 40);
            this.buttonVariable.TabIndex = 1;
            this.buttonVariable.Text = "变量";
            this.buttonVariable.UseVisualStyleBackColor = false;
            this.buttonVariable.Click += new System.EventHandler(this.buttonVarriable_Click);
            // 
            // buttonAlarm
            // 
            this.buttonAlarm.BackColor = System.Drawing.Color.Transparent;
            this.buttonAlarm.Location = new System.Drawing.Point(20, 290);
            this.buttonAlarm.Margin = new System.Windows.Forms.Padding(4);
            this.buttonAlarm.Name = "buttonAlarm";
            this.buttonAlarm.Size = new System.Drawing.Size(250, 40);
            this.buttonAlarm.TabIndex = 2;
            this.buttonAlarm.Text = "警报";
            this.buttonAlarm.UseVisualStyleBackColor = false;
            this.buttonAlarm.Click += new System.EventHandler(this.buttonAlarm_Click);
            // 
            // buttonEvent
            // 
            this.buttonEvent.BackColor = System.Drawing.Color.Transparent;
            this.buttonEvent.Location = new System.Drawing.Point(20, 240);
            this.buttonEvent.Margin = new System.Windows.Forms.Padding(4);
            this.buttonEvent.Name = "buttonEvent";
            this.buttonEvent.Size = new System.Drawing.Size(250, 40);
            this.buttonEvent.TabIndex = 3;
            this.buttonEvent.Text = "事件";
            this.buttonEvent.UseVisualStyleBackColor = false;
            this.buttonEvent.Click += new System.EventHandler(this.buttonEvent_Click);
            // 
            // buttonConstant
            // 
            this.buttonConstant.BackColor = System.Drawing.Color.Transparent;
            this.buttonConstant.Location = new System.Drawing.Point(20, 190);
            this.buttonConstant.Margin = new System.Windows.Forms.Padding(4);
            this.buttonConstant.Name = "buttonConstant";
            this.buttonConstant.Size = new System.Drawing.Size(250, 40);
            this.buttonConstant.TabIndex = 5;
            this.buttonConstant.Text = "常量";
            this.buttonConstant.UseVisualStyleBackColor = false;
            this.buttonConstant.Click += new System.EventHandler(this.buttonConstant_Click);
            // 
            // buttonRemoteContrl
            // 
            this.buttonRemoteContrl.BackColor = System.Drawing.Color.Transparent;
            this.buttonRemoteContrl.Location = new System.Drawing.Point(20, 340);
            this.buttonRemoteContrl.Margin = new System.Windows.Forms.Padding(4);
            this.buttonRemoteContrl.Name = "buttonRemoteContrl";
            this.buttonRemoteContrl.Size = new System.Drawing.Size(250, 40);
            this.buttonRemoteContrl.TabIndex = 6;
            this.buttonRemoteContrl.Text = "远程控制";
            this.buttonRemoteContrl.UseVisualStyleBackColor = false;
            this.buttonRemoteContrl.Click += new System.EventHandler(this.buttonRemoteContrl_Click);
            // 
            // buttonTerminalMessages
            // 
            this.buttonTerminalMessages.BackColor = System.Drawing.Color.Transparent;
            this.buttonTerminalMessages.Location = new System.Drawing.Point(20, 390);
            this.buttonTerminalMessages.Margin = new System.Windows.Forms.Padding(4);
            this.buttonTerminalMessages.Name = "buttonTerminalMessages";
            this.buttonTerminalMessages.Size = new System.Drawing.Size(250, 40);
            this.buttonTerminalMessages.TabIndex = 7;
            this.buttonTerminalMessages.Text = "终端消息";
            this.buttonTerminalMessages.UseVisualStyleBackColor = false;
            this.buttonTerminalMessages.Click += new System.EventHandler(this.buttonTerminalMessages_Click);
            // 
            // buttonAutoFlow
            // 
            this.buttonAutoFlow.BackColor = System.Drawing.Color.Transparent;
            this.buttonAutoFlow.Location = new System.Drawing.Point(20, 680);
            this.buttonAutoFlow.Margin = new System.Windows.Forms.Padding(4);
            this.buttonAutoFlow.Name = "buttonAutoFlow";
            this.buttonAutoFlow.Size = new System.Drawing.Size(250, 40);
            this.buttonAutoFlow.TabIndex = 8;
            this.buttonAutoFlow.Text = "自动流程演示";
            this.buttonAutoFlow.UseVisualStyleBackColor = false;
            this.buttonAutoFlow.Click += new System.EventHandler(this.buttonAutoFlow_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.labelControlState);
            this.groupBox1.Controls.Add(this.labelCommState);
            this.groupBox1.Location = new System.Drawing.Point(300, -5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1180, 50);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            // 
            // labelControlState
            // 
            this.labelControlState.AutoSize = true;
            this.labelControlState.Location = new System.Drawing.Point(571, 22);
            this.labelControlState.Name = "labelControlState";
            this.labelControlState.Size = new System.Drawing.Size(119, 16);
            this.labelControlState.TabIndex = 1;
            this.labelControlState.Text = "控制状态：离线";
            // 
            // labelCommState
            // 
            this.labelCommState.AutoSize = true;
            this.labelCommState.Location = new System.Drawing.Point(35, 22);
            this.labelCommState.Name = "labelCommState";
            this.labelCommState.Size = new System.Drawing.Size(119, 16);
            this.labelCommState.TabIndex = 0;
            this.labelCommState.Text = "通讯状态：禁用";
            // 
            // groupBoxShow
            // 
            this.groupBoxShow.Controls.Add(this.panelShow);
            this.groupBoxShow.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBoxShow.Location = new System.Drawing.Point(300, 70);
            this.groupBoxShow.Name = "groupBoxShow";
            this.groupBoxShow.Size = new System.Drawing.Size(1180, 660);
            this.groupBoxShow.TabIndex = 11;
            this.groupBoxShow.TabStop = false;
            // 
            // panelShow
            // 
            this.panelShow.Location = new System.Drawing.Point(5, 20);
            this.panelShow.Name = "panelShow";
            this.panelShow.Size = new System.Drawing.Size(1170, 635);
            this.panelShow.TabIndex = 0;
            // 
            // buttonRecipe
            // 
            this.buttonRecipe.BackColor = System.Drawing.Color.Transparent;
            this.buttonRecipe.Location = new System.Drawing.Point(20, 440);
            this.buttonRecipe.Margin = new System.Windows.Forms.Padding(4);
            this.buttonRecipe.Name = "buttonRecipe";
            this.buttonRecipe.Size = new System.Drawing.Size(250, 40);
            this.buttonRecipe.TabIndex = 12;
            this.buttonRecipe.Text = "配方";
            this.buttonRecipe.UseVisualStyleBackColor = false;
            this.buttonRecipe.Click += new System.EventHandler(this.buttonRecipe_Click);
            // 
            // buttonApplicationDemo
            // 
            this.buttonApplicationDemo.BackColor = System.Drawing.Color.Transparent;
            this.buttonApplicationDemo.Location = new System.Drawing.Point(20, 630);
            this.buttonApplicationDemo.Margin = new System.Windows.Forms.Padding(4);
            this.buttonApplicationDemo.Name = "buttonApplicationDemo";
            this.buttonApplicationDemo.Size = new System.Drawing.Size(250, 40);
            this.buttonApplicationDemo.TabIndex = 13;
            this.buttonApplicationDemo.Text = "应用示例";
            this.buttonApplicationDemo.UseVisualStyleBackColor = false;
            this.buttonApplicationDemo.Click += new System.EventHandler(this.buttonApplicationDemo_Click);
            // 
            // MianView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1484, 733);
            this.Controls.Add(this.buttonApplicationDemo);
            this.Controls.Add(this.buttonRecipe);
            this.Controls.Add(this.groupBoxShow);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonAutoFlow);
            this.Controls.Add(this.buttonTerminalMessages);
            this.Controls.Add(this.buttonRemoteContrl);
            this.Controls.Add(this.buttonConstant);
            this.Controls.Add(this.buttonEvent);
            this.Controls.Add(this.buttonAlarm);
            this.Controls.Add(this.buttonVariable);
            this.Controls.Add(this.buttonComunication);
            this.Font = new System.Drawing.Font("宋体", 12F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MianView";
            this.Text = "SECS/GEM";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MianView_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBoxShow.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonComunication;
        private System.Windows.Forms.Button buttonVariable;
        private System.Windows.Forms.Button buttonAlarm;
        private System.Windows.Forms.Button buttonEvent;
        private System.Windows.Forms.Button buttonConstant;
        private System.Windows.Forms.Button buttonRemoteContrl;
        private System.Windows.Forms.Button buttonTerminalMessages;
        private System.Windows.Forms.Button buttonAutoFlow;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelCommState;
        private System.Windows.Forms.Label labelControlState;
        private System.Windows.Forms.GroupBox groupBoxShow;
        private System.Windows.Forms.Panel panelShow;
        private System.Windows.Forms.Button buttonRecipe;
        private System.Windows.Forms.Button buttonApplicationDemo;
    }
}

