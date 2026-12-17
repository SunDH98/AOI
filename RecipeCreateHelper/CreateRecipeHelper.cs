using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PublicFuctionMeth;
using RecipeLibrary;
using HalconDotNet;
using OutReportManager;
using InspectionSystem;
using System.ComponentModel;

namespace RecipeCreateHelper
{
    public class CreateRecipeHelper
    {
        /// <summary>
        /// 当前工作阶段
        /// </summary>
        WorkStage curWorkStage;
        /// <summary>
        /// 当前工作步骤
        /// </summary>
        int curWorkStep = 0;


        public WorkStage GetStage()
        {
            return curWorkStage;
        }

        public int GetStep()
        {
            return curWorkStep;
        }
        public void NextStep()
        {
            switch (curWorkStage)
            {
                case WorkStage.配方设置:
                    {
                        curWorkStep++;
                        if (curWorkStep>(int)配方设置.完成)
                        {
                            curWorkStep = 0;
                        }
                    }
                    break;
                case WorkStage.获取图像:
                    {
                        curWorkStep++;
                        if (curWorkStep > (int)获取图像.完成)
                        {
                          
                            curWorkStep = 0;
                        }
                        break;
                    }
                case WorkStage.参数配置:
                    {
                        curWorkStep++;
                        if (curWorkStep > (int)参数配置.完成)
                        {
                            curWorkStep = 0;
                            
                        }
                        break;
                    }
                case WorkStage.保存设置:
                    {
                        curWorkStep++;
                        if (curWorkStep > (int)保存设置.完成)
                        {
                            curWorkStep = 0;
                        }
                        break;
                    }
                   
                default:
                    break;
            }
        }
        public void NextStage()
        {
            curWorkStage++;
            curWorkStep = 0;
        }
        public void GotoAimStep(WorkStage stage, int step)
        {
            for (int i = (int)curWorkStage; i > (int)stage+1; i--)
            {
                switch ((WorkStage)i)
                {
                    case WorkStage.配方设置:
                        {
                            for (int a = 0; a < (int)配方设置.完成 + 1; a++)
                            {
                                ClearStep((WorkStage)i, a);
                            }
                            break;
                        }
                    case WorkStage.获取图像:
                        {
                            for (int a = 0; a < (int)获取图像.完成 + 1; a++)
                            {
                                ClearStep((WorkStage)i, a);
                            }
                            break;
                        }
                    case WorkStage.参数配置:
                        {
                            for (int a = 0; a < (int)参数配置.完成 + 1; a++)
                            {
                                ClearStep((WorkStage)i, a);
                            }
                            break;
                        }
                    case WorkStage.保存设置:
                        {
                            for (int a = 0; a < (int)保存设置.完成 + 1; a++)
                            {
                                ClearStep((WorkStage)i, a);
                            }
                            break;
                        }
                    default:
                        break;
                }
            }
        
            switch (stage + 1)
            {
                case WorkStage.配方设置:
                    {
                        for (int a = step; a < curWorkStep + 1; a++)
                        {
                            ClearStep(stage + 1, a);
                        }
                        break;
                    }
                case WorkStage.获取图像:
                    {
                        for (int a = step; a < curWorkStep + 1; a++)
                        {
                            ClearStep(stage + 1, a);

                        }
                        break;
                    }
                case WorkStage.参数配置:
                    {
                        for (int a = step; a < curWorkStep + 1; a++)
                        {
                            ClearStep(stage + 1, a);

                        }
                        break;
                    }
                case WorkStage.保存设置:
                    {
                        for (int a = step; a < curWorkStep + 1; a++)
                        {
                            ClearStep(stage + 1, a);
                        }
                        break;
                    }
                default:
                    break;
            }

            curWorkStage = stage + 1;
            curWorkStep = step;
        }

        public void ClearStep(WorkStage stage, int step)
        {
            switch (stage)
            {
                case WorkStage.配方设置:
                    {
                        switch ((配方设置)step)
                        {
                            case 配方设置.配方创建:
                                {
                                    curRecipeData = null;
                                    InspectPlat.DisposeData();
                                    InspectPlat = null;
                                    break;
                                }
                            case 配方设置.完成:
                                {
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                case WorkStage.获取图像:
                    {
                        switch ((获取图像)step)
                        {
                            case 获取图像.获取检测图:
                                {
                               
                                    foreach (var item in ImageInfos)
                                    {
                                        item.Image.Dispose();
                                    }
                                    ImageInfos.Clear();
                                    break;
                                }
                            case 获取图像.截取晶粒:
                                {
                                    foreach (var item in CryReducedImageInfos)
                                    {
                                        item.Image.Dispose();
                                    }
                                    CryReducedImageInfos.Clear();
                                    break;
                                }
                            case 获取图像.完成:
                                {
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                case WorkStage.参数配置:
                    {
                        switch ((参数配置)step)
                        {
                            case 参数配置.设定检测台:
                                {
                                    IsSavePlatConfigParam = false;
                                    break;
                                }
                            case 参数配置.制作定位模板:
                                {
                                    IsSaveMatchParam = false;
                                    break;
                                }
                            case 参数配置.绘制检测区域:
                                {
                                    foreach (var item in CartImage)
                                    {
                                        item.Image.Dispose();
                                    }
                                    CartImage.Clear();
                                    break;
                                }
                            case 参数配置.分配检测区域:
                                {
                                    IsCartImageSpilt = false;
                                    break;
                                }
                            case 参数配置.检测效果测试:
                                {
                                    IsInspectTesting = false;
                                    break;
                                }
                            case 参数配置.结果参数配置:
                                {
                                    IsSaveRecipeModelParam = false;
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                case WorkStage.保存设置:
                    {
                        switch ((保存设置)step)
                        {
                            case 保存设置.检测参数保存:
                                {
                                    IsSaveInspectParam = false;
                                }
                                break;
                            case 保存设置.配方参数保存:
                                {
                                  
                                    IsSaveRecipeParam = false;
                                }
                                break;
                            case 保存设置.完成:
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                default:
                    break;
            }
        }

        public bool JudgeStep(WorkStage stage, int step)
        {
            stage++;
            if (stage>curWorkStage)
            {
                return false;
            }
            else if(stage==curWorkStage)
            {
                switch (stage)
                {
                    case WorkStage.配方设置:
                        {
                            if (step > curWorkStep)
                            {
                                return false;
                            }
                            break;
                        }
                    case WorkStage.获取图像:
                        {
                            if (step > curWorkStep)
                            {
                                return false;
                            }
                            break;
                        }
                    case WorkStage.参数配置:
                        {
                            if (step > curWorkStep)
                            {
                                return false;
                            }
                            break;
                        }
                    case WorkStage.保存设置:
                        if (step > curWorkStep)
                        {
                            return false;
                        }
                        break;
                    default:
                        break;
                }
            }
         
            return true;
        }

        public void SetStep(int step)
        {
            curWorkStep = step;
        }
   

   

        /// <summary>
        /// 新配方名称
        /// </summary>
        public string NewRecipeName = "";
        /// <summary>
        /// 新建配方
        /// </summary>
        public RecipeData curRecipeData;
        /// <summary>
        /// 检测台对象
        /// </summary>
        public VisionInspectPlat InspectPlat;

        /// <summary>
        /// 图片
        /// </summary>
        public BindingList<ImageInfo> ImageInfos = new BindingList<ImageInfo>();
        /// <summary>
        /// 晶元抠取图
        /// </summary>
        public BindingList<ImageInfo> CryReducedImageInfos = new BindingList<ImageInfo>();
        /// <summary>
        /// 晶元检测位置
        /// </summary>
        public ViewWindow.ImageEditorTool ImgEditTool;
        /// <summary>
        /// 卡通图
        /// </summary>
        public BindingList<ImageInfo> CartImage = new BindingList<ImageInfo>();
        /// <summary>
        /// 是否保存了匹配参数
        /// </summary>
        public bool IsSaveMatchParam { get; set; } = false;
        /// <summary>
        /// 是否保存了检测台参数
        /// </summary>
        public bool IsSavePlatConfigParam { get; set; } = false;
        /// <summary>
        /// 是否进行卡通图分配
        /// </summary>
        public bool IsCartImageSpilt { get; set; } = false;
        /// <summary>
        /// 是否进行检测效果测试
        /// </summary>
        public bool IsInspectTesting { get; set; } = false;
        /// <summary>
        /// 是否进行检测效果测试
        /// </summary>
        public bool IsSaveRecipeModelParam { get; set; } = false;
        /// <summary>
        /// 是否进行检测效果测试
        /// </summary>
        public bool IsSaveInspectParam { get; set; } = false;
        /// <summary>
        /// 是否进行检测效果测试
        /// </summary>
        public bool IsSaveRecipeParam { get; set; } = false;

        public bool JudgeWorkStageFinish(WorkStage workStage,out string mes,ref int unFinishItemStep)
        {
            mes = "";
            if (workStage==0)
            {
                return true;
            }
            switch (workStage)
            {
                case WorkStage.配方设置:
                    {
                        for (int i = 0; i < (int)配方设置.完成+1; i++)
                        {
                            if (!JudgeWorkStepFinish(workStage, i, out mes))
                            {
                                unFinishItemStep = i;
                                return false;
                            } 
                        }
                        return true;
                    }
                case WorkStage.获取图像:
                    {
                        for (int i = 0; i < (int)获取图像.完成 + 1; i++)
                        {
                            if (!JudgeWorkStepFinish(workStage, i, out mes))
                            {
                                unFinishItemStep = i;
                                return false;
                            }
                        }
                        return true;
                    }
                case WorkStage.参数配置:
                    {
                        for (int i = 0; i < (int)参数配置.完成 + 1; i++)
                        {
                            if (!JudgeWorkStepFinish(workStage, i, out mes))
                            {
                                unFinishItemStep = i;
                                return false;
                            }
                        }
                        return true;
                    }
                case WorkStage.保存设置:
                    {
                        for (int i = 0; i < (int)保存设置.完成 + 1; i++)
                        {
                            if (!JudgeWorkStepFinish(workStage, i, out mes))
                            {
                                unFinishItemStep = i;
                                return false;
                            }
                        }
                        return true;
                    }
                    break;
                default:
                    break;
            }
            return false;
        }

        public bool JudgeWorkStepFinish(WorkStage workStep,int judgeWorkStep ,out string mes)
        {
            mes = "";
            switch (workStep)
            {
                case WorkStage.配方设置:
                    {
                        switch ((配方设置)judgeWorkStep)
                        {
                            case 配方设置.配方创建:
                                {
                                    if (curRecipeData == null)
                                    {
                                        mes += "新建配方对象为空,步骤未完成";
                                        return false;
                                    }
                                    if (InspectPlat == null)
                                    {
                                        mes += "新建检测对象为空,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 配方设置.完成:
                                {
                                    return true;
                                }
                            default:
                                break;
                        }
                    }
                    return false;
                case WorkStage.获取图像:
                    {
                        switch ((获取图像)judgeWorkStep)
                        {
                            case 获取图像.获取检测图:
                                {
                                    if (ImageInfos.Count == 0)
                                    {
                                        mes += "检测图片为空,步骤未完成";
                                        return false;
                                    }
                                    foreach (var item in ImageInfos)
                                    {
                                        if (!item.HaveSave)
                                        {
                                            mes += "检测图片未保存,步骤未完成";
                                            return false;
                                        }
                                    }
                                    return true;
                                }
                            case 获取图像.截取晶粒:
                                {
                                    if (CryReducedImageInfos.Count == 0)
                                    {
                                        mes += "未获取晶元截取,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 获取图像.完成:
                                {
                                    return true;
                                }
                            default:
                                break;
                        }
                    }
                    return false;
                case WorkStage.参数配置:
                    {
                        switch ((参数配置)judgeWorkStep)
                        {
                            case 参数配置.设定检测台:
                                {
                                    if (!IsSavePlatConfigParam)
                                    {
                                        mes += "检测台参数未保存,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 参数配置.制作定位模板:
                                {
                                    if (!IsSaveMatchParam)
                                    {
                                        mes += "定位模板参数未保存,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 参数配置.绘制检测区域:
                                {
                                    if (CartImage.Count==0)
                                    {
                                        mes += "未获取到绘制数据,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 参数配置.分配检测区域:
                                {
                                    if (!IsCartImageSpilt)
                                    {
                                        mes += "检测区域未分配,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 参数配置.检测效果测试:
                                {
                                    if (!IsInspectTesting)
                                    {
                                        mes += "检测区域未分配,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                case WorkStage.保存设置:
                    {
                        switch ((保存设置)judgeWorkStep)
                        {
                            case 保存设置.检测参数保存:
                                {
                                    if (!IsSaveInspectParam)
                                    {
                                        mes += "检测参数未保存,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 保存设置.配方参数保存:
                                {
                                    if (!IsSaveRecipeParam)
                                    {
                                        mes += "配方参数未保存,步骤未完成";
                                        return false;
                                    }
                                    return true;
                                }
                            case 保存设置.完成:
                                {
                                    return true;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                default:
                    break;
            }

            return true;
        }

        public bool IsFinishCreateWork()
        {
            int unFinishStep = -1;
            string mes = "";
            for (int i = 0; i < (int)WorkStage.保存设置; i++)
            {
                if (!JudgeWorkStageFinish((WorkStage)i, out mes, ref unFinishStep))
                {
                    string stepName = "";
                    switch ((WorkStage)i)
                    {
                        case WorkStage.配方设置:
                            stepName = ((配方设置)unFinishStep).ToString();
                            break;
                        case WorkStage.获取图像:
                            stepName = ((获取图像)unFinishStep).ToString();
                            break;
                        case WorkStage.参数配置:
                            stepName = ((参数配置)unFinishStep).ToString();
                            break;
                        case WorkStage.保存设置:
                            stepName = ((保存设置)unFinishStep).ToString();
                            break;
                        default:
                            break;
                    }
                    if (System.Windows.Forms.DialogResult.Yes == System.Windows.Forms.MessageBox.Show("阶段" + (WorkStage)i + "_步骤" + stepName + "未完成,是否跳过继续？？？", "提示", System.Windows.Forms.MessageBoxButtons.YesNo))
                    {
                        continue;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public bool SaveData()
        {
            string mes;
            if (!RecipeData.SaveItemRecipeData(curRecipeData, out mes))
            {
                System.Windows.Forms.MessageBox.Show("保存配方数据失败:" + mes);
            }
            if (!InspectPlat.SaveParam())
            {
                System.Windows.Forms.MessageBox.Show("保存检测失败");
            }  
            return true;
        }

        public InspectTypeData UpdateReportInspectMethType()
        {
            if (InspectPlat != null)
            {
                InspectTypeData inspectTypeData = new InspectTypeData();

                //用来统计检测算法的种类有多少
                inspectTypeData.BList_InspectMethTypes.AddRange(InspectPlat.GetInspectMethList());
                inspectTypeData.BList_InspectMethBin.AddRange(InspectPlat.GetInspectMethBinList());
                return inspectTypeData;

            }
            else
            {
                return null;
            }
        }
        public void DisposeData()
        {
            if (InspectPlat!=null)
            {
                InspectPlat.DisposeData();
            }
            foreach (var item in ImageInfos)
            {
                item.Image.Dispose();
            }
            ImageInfos.Clear();
            foreach (var item in CartImage)
            {
                item.Image.Dispose(); 
            }
            CartImage.Clear();
            foreach (var item in CryReducedImageInfos)
            {
                item.Image.Dispose();
            }
            CryReducedImageInfos.Clear();
        }
    }
}
