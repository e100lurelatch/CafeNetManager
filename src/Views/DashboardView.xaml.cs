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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CafeNetManager.Views
{
    /// <summary>
    /// Interaction logic for DashboardView.xaml
    /// </summary>
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
        }
        private void CategoryChart_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                var parentWindow = System.Windows.Window.GetWindow(this);
                if (parentWindow?.DataContext is CafeNetManager.ViewModels.MainViewModel mainVm)
                {
                    mainVm.NavigateCommand.Execute("MenuManagement");
                    e.Handled = true;
                }
            }
        }
    }
}
