/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：552fe57f-43bf-449a-8507-6637b6af05c7
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/5/10 9:31:29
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
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace RecipeManager
{
    /// <summary>
    /// 配方增删修改类,倾向于操作类
    /// </summary>
    public class RecipeM
    {

        /// <summary>
        /// 检测参数工作空间路径
        /// </summary>
        public string RecipeParamPath = "E:\\RecipeParam\\";

        /// <summary>
        /// 配方列表
        /// </summary>
        public BindingList<string> RecipeList 
        { set; get; } = new BindingList<string>();//方案文件名列表


        /// <summary>
        /// 配方列表
        /// </summary>
        public BindingList<string> TestRecipeList
        { set; get; } = new BindingList<string>();//方案文件名列表

        /// <summary>
        /// 当前配方
        /// </summary>
        public string CurrentProject { set; get; }


        /// <summary>
        /// 通知要进行切换配方的操作
        /// </summary>
        [XmlIgnore]
        public Func<string,string,bool,bool> EChangeRecipeAction;


        /// <summary>
        /// 通知要增加配方时的操作
        /// </summary>
        [XmlIgnore]
        public Action<string> EAddRecipeAction;

        /// <summary>
        /// 通知要删除配方时的操作
        /// </summary>
        [XmlIgnore]
        public Action<bool,string> EDeleteRecipeAction;

        /// <summary>
        /// 更新UI界面上配方列表
        /// </summary>
        [XmlIgnore]
        public Action<bool,string> EUIRecipeListUpdate;

        /// <summary>
        /// 添加配方
        /// </summary>
        /// <returns></returns>
        public void NewRecipe(string recipeName)
        {
            if (!TestRecipeList.Contains(recipeName))
            {
                string dirPath = RecipeParamPath + "\\" + recipeName;
                if (EUIRecipeListUpdate != null)
                {
                    EUIRecipeListUpdate(true, recipeName);
                }
                //RecipeList.Add(recipeName);
                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                if (EAddRecipeAction != null)
                {
                    EAddRecipeAction(recipeName);
                }
            }
        }
        /// <summary>
        /// 获取配方路径
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        //public string GetRecipePath(string recipeName)
        //{
        //    return RecipeParamPath +"\\"+ recipeName;
        //}
        public BindingList<string> UpdateRecipe()
        {
            BindingList<string> recipes = new BindingList<string>();
            if (!Directory.Exists(RecipeParamPath))//若文件夹不存在则新建文件夹   
            {
                Directory.CreateDirectory(RecipeParamPath); //新建文件夹   
            }
            List<string> picPathList = new List<string>();
            //RecipeList.Clear();
            //获取指定文件夹的所有文件  
            string[] paths = Directory.GetDirectories(RecipeParamPath);
            foreach (var item in paths)
            {
                string dirName = item.Substring(item.LastIndexOf('\\') + 1);

                recipes.Add(dirName);
            }
            return recipes;
        }
        public void DelRecipe(TreeNode node)
        {
            FileOperate.DeleteFolder(RecipeParamPath + "\\" + node.Text + "\\");
            if (node.Parent.Index==0)
            {

                if (EDeleteRecipeAction != null)
                {
                    EDeleteRecipeAction(false, node.Text);
                }
                if (EUIRecipeListUpdate != null)
                {
                    EUIRecipeListUpdate(false, node.Text);
                }
            }
            else
            {
                if (EDeleteRecipeAction != null)
                {
                    EDeleteRecipeAction(true, node.Text);
                }
                if (EUIRecipeListUpdate != null)
                {
                    EUIRecipeListUpdate(false, node.Text);
                }
            }
       
           
        }
        public void DelRecipe(string recipeName)
        {
            if (RecipeList.Contains(recipeName))
            {
                FileOperate.DeleteFolder(RecipeParamPath + "\\" + recipeName + "\\");
                if (EUIRecipeListUpdate != null)
                {
                    EUIRecipeListUpdate(false, recipeName);
                }
                if (EDeleteRecipeAction != null)
                {
                    EDeleteRecipeAction(false,recipeName);
                }
            }
            else if (TestRecipeList.Contains(recipeName))
            {
                FileOperate.DeleteFolder(RecipeParamPath + "\\" + recipeName + "\\");
                if (EUIRecipeListUpdate != null)
                {
                    EUIRecipeListUpdate(false, recipeName);
                }
                if (EDeleteRecipeAction != null)
                {
                    EDeleteRecipeAction(true, recipeName);
                }
            }
          

        }

        /// <summary>
        /// 传入配方名称
        /// </summary>
        /// <param name="recipeName"></param>
        public bool LoadRecipe(string recipeName, bool isMaster = true)
        {
            if (isMaster)
            {
                if (RecipeList.Contains(recipeName))
                {
                    if (EChangeRecipeAction != null)
                    {

                        if (EChangeRecipeAction(RecipeParamPath, recipeName, true))
                        {
                            CurrentProject = recipeName;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }

                }
                else if (TestRecipeList.Contains(recipeName))
                {
                    if (EChangeRecipeAction != null)
                    {

                        if (EChangeRecipeAction(RecipeParamPath, recipeName, true))
                        {
                            CurrentProject = recipeName;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }

                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (EChangeRecipeAction != null)
                {
                    if (EChangeRecipeAction(RecipeParamPath, recipeName, true))
                    {
                        CurrentProject = recipeName;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
          
        }

        public void CopyRecipe(string copyRecipeName, string aimRecipeName)
        {
            FileOperate.CopyDir(RecipeParamPath + "\\" + copyRecipeName, RecipeParamPath + "\\" + aimRecipeName);//整体拷贝
        }
    }
}
