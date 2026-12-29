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
    /// Binding03.xaml 的交互逻辑
    /// </summary>
    public partial class Binding03 : Window
    {
        public Binding03()
        {
            InitializeComponent();
            InitBinding();
        }

        private void InitBinding()
        {
            var employeeList = new List<Employee>();
            employeeList.Add(new Employee() { Id = 1, Name = "张三", Score = "90" });
            employeeList.Add(new Employee() { Id = 2, Name = "李四", Score = "67" });
            employeeList.Add(new Employee() { Id = 3, Name = "王五", Score = "999" });
            employeeList.Add(new Employee() { Id = 4, Name = "Lucy", Score = "56" });
            employeeList.Add(new Employee() { Id = 5, Name = "Kevin", Score = "59" });

            // 指定集合类型的源和目标
            this.ListBoxEmployee.ItemsSource = employeeList; ;

            //this.ListBoxEmployee.DisplayMemberPath = "Name";
        }
    }
}
