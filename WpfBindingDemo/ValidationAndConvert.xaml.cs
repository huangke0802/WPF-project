using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfBindingDemo
{
    /// <summary>
    /// ValidationAndConvert.xaml 的交互逻辑
    /// </summary>
    public partial class ValidationAndConvert : Window
    {
        public ValidationAndConvert()
        {
            InitializeComponent();
            InitBinding();
        }

        private void InitBinding()
        {
            var binding = new Binding();

            binding.Source = this.sliderOne;
            binding.Path = new PropertyPath("Value");

            // 添加校验
            binding.ValidationRules.Add(new TulingValidtion() { ValidatesOnTargetUpdated = true });
            


            // 开通绑定的通知
            binding.NotifyOnValidationError = true;

            this.textBoxOne.SetBinding(TextBox.TextProperty, binding);
            this.textBoxOne.AddHandler(Validation.ErrorEvent, new RoutedEventHandler(ValidationErrorMethod));
        }

        private void ValidationErrorMethod(object sender, RoutedEventArgs e)
        {
            var testErrors = Validation.GetErrors(this.textBoxOne);
            if (testErrors.Count > 0)
            {
                this.textBoxOne.ToolTip = testErrors[0].ErrorContent.ToString();
            }
        }
    }
}
