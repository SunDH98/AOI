using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace PublicFuctionMeth.Converter
{
    public class ButtonConverter : TypeConverter
    {
        public override bool GetPropertiesSupported(ITypeDescriptorContext context)
        {
            // 返回true，表示此属性会展开并显示其子属性。
            // 但我们实际是要用一个"子属性"来模拟按钮。
            return true;
        }

        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            // 返回一个唯一的属性描述符，其名称就是按钮上显示的文字。
            string buttonText = value as string;
            return new PropertyDescriptorCollection(new PropertyDescriptor[] {
            new ButtonPropertyDescriptor(buttonText ?? "Button")
        });
        }
    }

    // 自定义属性描述符，用于描述那个“按钮”
    public class ButtonPropertyDescriptor : PropertyDescriptor
    {
        public ButtonPropertyDescriptor(string text) : base(text, null) { }

        public override Type ComponentType => typeof(string);
        public override bool IsReadOnly => true;
        public override Type PropertyType => typeof(string);

        public override bool CanResetValue(object component) => false;
        public override object GetValue(object component) => "点击执行"; // 这里可以控制按钮旁边显示的文字
        public override void ResetValue(object component) { }
        public override void SetValue(object component, object value) { }
        public override bool ShouldSerializeValue(object component) => false;
    }

    public class ButtonEditor : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            // 设置为Modal，表示点击后会打开一个对话框。
            // 或者设置为DropDown，表示在下拉区域编辑。
            return UITypeEditorEditStyle.Modal;
        }

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            // 当属性被点击时，此方法被调用
            if (provider != null)
            {
                IWindowsFormsEditorService editorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));

                if (editorService != null)
                {
                    // 在这里执行按钮点击后你要做的事情！
                  
                    // 你可以在这里打开一个对话框、执行一段业务逻辑等。
                    // 例如：YourCustomForm form = new YourCustomForm(); editorService.ShowDialog(form);

                    // 如果需要，可以返回一个新的值来更新属性。
                    // return "新的按钮文本";
                }
            }
            return value; // 返回原始值或修改后的值
        }
    }
}
