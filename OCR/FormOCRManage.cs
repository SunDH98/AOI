using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OPTC;

namespace OcrNS
{
    public partial class FormOCRManage : Form
    {
        public FormOCRManage()
        {
            InitializeComponent ();
            Init ();
        }
        public FormOCRManage(OCRManage obj)
        {
            InitializeComponent ();
            m_OCRManage = obj;
            Init ();
        }
        OCRManage m_OCRManage = new OCRManage ();
        OcrNS.FormVision formOCRUp;
        OcrNS.FormVision formOCRDown;
        OPTCForm OPTCForm;

        bool isContinueCameraUp = false;
        bool isContinueCameraDown = false;
   

        private void Init()
        {
            formOCRUp = new OcrNS.FormVision (m_OCRManage.m_OcrUpObj);
            formOCRDown = new OcrNS.FormVision (m_OCRManage.m_OcrDownObj);
            formOCRUp.Dock = System.Windows.Forms.DockStyle.Fill;
            formOCRUp.Location = new System.Drawing.Point (0, 0);
            formOCRUp.FormBorderStyle = FormBorderStyle.None;
            formOCRUp.TopLevel = false;//
            formOCRUp.Show ();

            formOCRDown.Dock = System.Windows.Forms.DockStyle.Fill;
            formOCRDown.Location = new System.Drawing.Point (0, 0);
            formOCRDown.FormBorderStyle = FormBorderStyle.None;
            formOCRDown.TopLevel = false;
            formOCRDown.Show ();


            OPTCForm = new OPTCForm(m_OCRManage.m_lightControl);
            OPTCForm.Dock = DockStyle.Fill;
            OPTCForm.FormBorderStyle = FormBorderStyle.None;
            OPTCForm.TopLevel = false;
            OPTCForm.Show();
         
            tbp_lightControl.Controls.Add(OPTCForm);



            tabControl_OCR.TabPages.Clear();

            TabPage tab = new TabPage ();
            tab.Name = "tabpage_CamUp";
            tab.Text = "上相机";
            tab.Controls.Add (formOCRUp);
            tabControl_OCR.TabPages.Add (tab);

            TabPage tabDown = new TabPage ();
            tabDown.Name = "tabpage_CamDown";
            tabDown.Text = "下相机";
            tabDown.Controls.Add (formOCRDown);
            tabControl_OCR.TabPages.Add (tabDown);

            propertyGrid_OCRParam.SelectedObject = m_OCRManage.m_OcrManageParam;

            m_OCRManage.m_OCRUpCamera.ImageReceive += formOCRUp.ImageChage;
            //m_OCRManage.m_OCRDownCamera.ImageReceive += formOCRDown.ImageChage;

        }
        public void UpdateForm(OCRManageParam param, List<OPTC.LightGroupParam> lightParams)
        {
            m_OCRManage.m_OcrManageParam = param;
            propertyGrid_OCRParam.SelectedObject = m_OCRManage.m_OcrManageParam;
            OPTCForm.RecipeChange(lightParams);

            m_OCRManage.m_OcrDownObj.MethParam = param.DownOCRMethParam;
            formOCRDown.RecipeChange(param.DownOCRMethParam);
            

            m_OCRManage.m_OcrUpObj.MethParam = param.UpOCRMethParam;
            formOCRUp.RecipeChange(param.UpOCRMethParam);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string strId;
            HObject Image;
            m_OCRManage.Run(out strId, out Image, null, m_OCRManage.m_OcrManageParam, m_OCRManage.m_lightGroupParams, m_OCRManage.m_OcrManageParam.isOffLine);
          
            if (m_OCRManage.m_OcrManageParam.IsEnableOCRUp == true)
            {
                if (formOCRUp != null)
                    if (formOCRUp.hwindow != null)
                    {
                        formOCRUp.ImageChage(Image);
                        m_OCRManage.m_OcrUpObj.DispResult(formOCRUp.hwindow);
                        
                    }
            }
            if (m_OCRManage.m_OcrManageParam.IsEnableOCRDown == true)
                {
                if (formOCRDown != null)
                    if (formOCRDown.hwindow != null)
                    {
                        formOCRDown.ImageChage(Image);
                        m_OCRManage.m_OcrDownObj.DispResult(formOCRDown.hwindow);
                    }
                }
            if(Image != null)
            {
                if(Image.IsInitialized() == true)
                {
                    Image.Dispose ();
                }
            }
            textBox_CurOCRId.Clear ();
            if (strId != null)
                textBox_CurOCRId.Text = strId;
        }

        private void button_ReadImageUp_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog ();
            dlg.Filter = "bmp(*.bmp)|*.bmp|png(*.png)|*.png|jpg(*.jpg)|*.jpg";
            if(dlg.ShowDialog() == DialogResult.OK)
            {
                //m_OCRManage.m_OcrManageParam.StrImageFileUp = dlg.FileName;
                propertyGrid_OCRParam.Refresh ();
                try
                {
                    HalconDotNet.HObject img;
                    HalconDotNet.HOperatorSet.ReadImage (out img, dlg.FileName);
                    
                    formOCRUp.ImageChage (img);
                    //CamShowImgUp (img);
                }
                catch(Exception ex)
                {
                    
                }
               
            }
        }

        private void button_ReadImageDown_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog ();
            dlg.Filter = "bmp(*.bmp)|*.bmp|png(*.png)|*.png|jpg(*.jpg)|*.jpg";
            if (dlg.ShowDialog () == DialogResult.OK)
            {
                //m_OCRManage.m_OcrManageParam.StrImageFileDown = dlg.FileName;
                propertyGrid_OCRParam.Refresh ();
                try
                {
                    HalconDotNet.HObject img;
                    HalconDotNet.HOperatorSet.ReadImage (out img, dlg.FileName);
                    formOCRDown.ImageChage (img);
                    //CamShowImgDown (img);
                }
                catch (Exception ex)
                {

                }
            }
        }

        private void button_CamUp_Click(object sender, EventArgs e)
        {
            try
            {
                m_OCRManage.m_list_ImageUp.Clear ();
                m_OCRManage.m_listUp_index = 0;
                string StrImageFileUp = "";
                

                FolderBrowserDialog dlg = new FolderBrowserDialog ();
                dlg.SelectedPath = "D:\\";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    StrImageFileUp = dlg.SelectedPath;
                    if (Directory.Exists (StrImageFileUp))
                    {
                        var files = Directory.GetFiles (StrImageFileUp, "*.*", SearchOption.AllDirectories)
                        .Where (s => s.EndsWith (".bmp") || s.EndsWith (".jpg"));
                        //string[] imagefiles = Directory.GetFiles (StrImageFileUp, "*.jpg|*.bmp");
                        foreach (var item in files)
                        {
                            string imagefile = item;
                            HObject ho_Image;
                            HOperatorSet.ReadImage (out ho_Image, imagefile);
                            m_OCRManage.m_list_ImageUp.Add (ho_Image);
                        }
                    }
                }
                
            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.ToString ());
            }           
        }

        private void button_CamDown_Click(object sender, EventArgs e)
        {
            //bool RecordStateUp = m_OCRManage.m_OcrManageParam.IsEnableOCRUp;
            //bool RecordStateDown = m_OCRManage.m_OcrManageParam.IsEnableOCRDown;
            //m_OCRManage.m_OcrManageParam.IsEnableOCRUp = false;
            //m_OCRManage.m_OcrManageParam.IsEnableOCRDown = true;
            //string strId;
            //m_OCRManage.Run (out strId, null, true);
            //textBox_CurOCRId.Clear ();
            //if (strId != null)
            //    textBox_CurOCRId.Text = strId;

            //m_OCRManage.m_OcrManageParam.IsEnableOCRUp = RecordStateUp;
            //m_OCRManage.m_OcrManageParam.IsEnableOCRDown = RecordStateDown;
            try
            {
                m_OCRManage.m_list_ImageDown.Clear ();
                m_OCRManage.m_listDown_index = 0;
                string StrImageFileDown = "";
                FolderBrowserDialog dlg = new FolderBrowserDialog ();
                if (dlg.ShowDialog () == DialogResult.OK)
                {
                    if (Directory.Exists (StrImageFileDown))
                    {
                        var files = Directory.GetFiles (StrImageFileDown, "*.*", SearchOption.AllDirectories)
                        .Where (s => s.EndsWith (".bmp") || s.EndsWith (".jpg"));
                        //string[] imagefiles = Directory.GetFiles (StrImageFileDown, "(*.bmp|*.jpg|*.png)");
                        foreach (var item in files)
                        {
                            string imagefile = item;
                            HObject ho_Image;
                            HOperatorSet.ReadImage (out ho_Image, imagefile);
                            m_OCRManage.m_list_ImageDown.Add (ho_Image);
                        }
                    }
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.ToString ());
            }
        }
        public void CamShowImgUp(HalconDotNet.HObject img)
        {
            if(formOCRUp != null)
            {               
                    this.Invoke (new Action (() =>
                    {
                        formOCRUp.ImageShow (img);
                    }));       
            }
                
        }
        public void CamShowImgDown(HalconDotNet.HObject img)
        {
            if (formOCRDown != null)
            {
                this.Invoke (new Action (() =>
                  {
                      formOCRDown.ImageShow (img);
                  }));
            }
               
        }

        private void button_CamUpContinues_Click(object sender, EventArgs e)
        {
            if(button_CamUpContinues.Text != "上相机连续取图")
            {
                if (m_OCRManage.m_OCRUpCamera != null)
                {
                    m_OCRManage.m_lightControl.SetWorkMode (1);
                    //HW.Instance.lightConfig_2.SortTrigger(2, 1);
                    m_OCRManage.m_OCRUpCamera.SetProperty (CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.ExternalTrigger);
                    m_OCRManage.m_lightControl.TurnOffAll();
                    button_CamUpContinues.Text = "上相机连续取图";
                }
                 
            }
            else
            {
                m_OCRManage.m_lightControl.SetWorkMode (1);
                m_OCRManage.m_OCRUpCamera.SetProperty(CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.ContinuousShot);
                m_OCRManage.m_lightControl.SoftTrigger(OPTC.LightGroupType.OCR上相机, 1);
                button_CamUpContinues.Text = "上相机取图中";
            }
        }

        private void button_CamDownContinues_Click(object sender, EventArgs e)
        {
            if (button_CamDownContinues.Text != "下相机连续取图")
            {
                if (m_OCRManage.m_OCRDownCamera!=null)
                {
                    m_OCRManage.m_lightControl.SetWorkMode (2);
                    m_OCRManage.m_OCRDownCamera.SetProperty (CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.SoftTrigger);
                    button_CamDownContinues.Text = "下相机连续取图";
                }

            }
            else
            {
                m_OCRManage.m_lightControl.SetWorkMode(1);
                m_OCRManage.m_OCRDownCamera.SetProperty (CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.ContinuousShot);
                m_OCRManage.m_lightControl.SoftTrigger(OPTC.LightGroupType.OCR下相机, 1);
                button_CamDownContinues.Text = "下相机取图中";
            }
        }
        //值修改事件
        private void propertyGrid_OCRParam_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            OCRManageParam tmp = m_OCRManage.m_OcrManageParam;
        }
    }
}
