using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfRouterEnevt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            //空间自带的路由事件
            this.gridRoot.AddHandler(Button.ClickEvent, new RoutedEventHandler(ButtonClickHandler));

            this.gridA.AddHandler(Button.ClickEvent, new RoutedEventHandler(ButtonClickHandler));

            this.canvasB.AddHandler(TimeButton.MyEventEvent, new EventHandler<ReportTimeEventArgs>(MyEventHandler));
        }

        private void MyEventHandler(object? sender, ReportTimeEventArgs e)
        {
            var element = sender as FrameworkElement;
            if (element != null)
            {
                string timeStr = e.ClickTime.ToString();
                MessageBox.Show($"{element.Name} {timeStr}");
            }
        }

        private void ButtonClickHandler(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;

            var btnName = (e.OriginalSource as FrameworkElement).Name;
            MessageBox.Show(btnName);

            // 在 gridA 这一层把 Button.Click 标记为已处理，从而阻止它继续冒泡到外层的 gridRoot
            // 这里的 gridA 是 gridRoot 的子元素，所以 gridRoot 的 Button.Click 事件不会被触发
            if (element != null && element == this.gridA)
            {
                e.Handled = true;
                return;
            }

            
        }
    }
}