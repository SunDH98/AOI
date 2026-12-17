/**********************************************

      类 名 称:SettingForm
      命名空间:D_COW
      创建时间:2021/5/9 14:39:17
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using CameraFactory;
using NetWorkHelper.TCP;
using RecipeLibrary;
using ScannerFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_AOISystem
{
    public partial class SettingForm : Form
    {
        public object setObject;


        public SettingForm()
        {
            InitializeComponent();
        }


        public SettingForm(object hw, string name)
        {
            InitializeComponent();
            this.Text = name;
            AnalyzeObject(hw);

            setObject = hw;
        }
        public SettingForm(object hw, string name,LoginManage.PriorityEnum userPriority)
        {
            InitializeComponent();
            this.Text = name;
            UserPriority = userPriority;
            AnalyzeObject(hw);

            setObject = hw;
        }
        /// <summary>
        /// 当前用户的权限
        /// </summary>
        LoginManage.PriorityEnum UserPriority = LoginManage.PriorityEnum.Operator;
        public void AnalyzeObject(object hw)
        {
            Type typeHw = hw.GetType();
            PropertyInfo[] properties = typeHw.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);

            foreach (var item in properties)
            {
                Type type = item.PropertyType;
                if ((int)UserPriority < (int)LoginManage.PriorityEnum.Manager)
                {
                    if (type == typeof(CameraManager) || type == typeof(MotionCard.MotionCardDevice) || type == typeof(TcpServer) || type == typeof(ITcpClient) || type == typeof(CommunicationSerial.CSerialManage)|| type == typeof(ScannerFactory.ScannerManager) || type == typeof(SystemParam) || type == typeof(MainFlow.StationParam))
                    {
                        continue;
                    }
                }
                else if (UserPriority < LoginManage.PriorityEnum.SuperMan)
                {

                }

                Attribute attrib = item.GetCustomAttribute(typeof(DisplayNameAttribute));
                if (attrib != null)
                {
                    TreeNode tn = new TreeNode();
                    tn.Name = item.Name;
                    tn.Tag = item.GetValue(hw);
                    tn.Text = ((DisplayNameAttribute)attrib).DisplayName;
                    treeView1.Nodes.Add(tn);
                }
            }




        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            splitContainer1.Panel2.Controls.Clear();

            object fieldObject = e.Node.Tag;

            Type type = fieldObject.GetType();

            if (type == typeof(CameraManager))
            {
                CameraForm form = new CameraFactory.CameraForm((CameraManager)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else if (type == typeof(MotionCard.MotionCardDevice))
            {
                MotionCard.MotionCardDeviceForm form = new MotionCard.MotionCardDeviceForm((MotionCard.MotionCardDevice)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else if (type == typeof(TcpServer))
            {
                TcpServerForm form = new TcpServerForm((TcpServer)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else if (type == typeof(ITcpClient))
            {
                TcpClientForm form = new TcpClientForm((ITcpClient)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else if( type == typeof(CommunicationSerial.CSerialManage))
            {
                CommunicationSerial.formSerial form = new CommunicationSerial.formSerial ((CommunicationSerial.CSerialManage)fieldObject);
                AddFormToControl (splitContainer1.Panel2, form);
            }
            else if (type == typeof(IntranetReader.ReaderManager))
            {
                IntranetReader.FormReader form = new IntranetReader.FormReader((IntranetReader.ReaderManager)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else if (type == typeof(MachineRunState.MachineStateHelper))
            {
                MachineRunState.FormMachineStateData form = new MachineRunState.FormMachineStateData((MachineRunState.MachineStateHelper)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else if (type == typeof(PublicFuctionMeth.FileDelete.FileDeleteManager))
            {
                PublicFuctionMeth.FileDelete.FormAutoDeleteDir form = new PublicFuctionMeth.FileDelete.FormAutoDeleteDir((PublicFuctionMeth.FileDelete.FileDeleteManager)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else if (type == typeof(ScannerFactory.ScannerManager))
            {
                FormScanners form = new FormScanners((ScannerManager)fieldObject);
                AddFormToControl(splitContainer1.Panel2, form);
            }
            else
            {
                PropertyGrid propertyGrid1 = new PropertyGrid();
                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                propertyGrid1.SelectedObject = fieldObject;
                AddFormToControl(splitContainer1.Panel2, propertyGrid1);
            }
            //else if(type == typeof(CameraManager))

        }


        /// <summary>
        /// 添加窗体到控件
        /// </summary>
        /// <param name="Owner"></param>
        /// <param name="subForm"></param>
        /// <param name="dock"></param>
        private void AddFormToControl(Control Owner, Form subForm, DockStyle dock = DockStyle.Fill)
        {
            subForm.TopMost = true;
            subForm.TopLevel = false;
            subForm.FormBorderStyle = FormBorderStyle.None;
            subForm.Dock = dock;
            subForm.Show();
            Owner.Controls.Add(subForm);
        }

        private void AddFormToControl(Control Owner, Control subForm, DockStyle dock = DockStyle.Fill)
        {
            subForm.Dock = dock;
            Owner.Controls.Add(subForm);
        }

        private void SettingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            for (int i = 0; i < splitContainer1.Panel2.Controls.Count; i++)
            {
                if (splitContainer1.Panel2.Controls[i] is Form)
                {
                    Form form = (Form)splitContainer1.Panel2.Controls[i];
                    form.Close();
                }

            }
            if (setObject!=null)
            {
                HW hw = setObject as HW;
                RecipeData rd = setObject as RecipeData;

                if(hw!=null)
                {
                    HW.Save();
                    return;
                }

                if(rd!=null)
                {
                    RecipeData.Save(HW.Instance.RecipeParam.CurrentProject);
                    return;
                }
            }
        }
    }

}
