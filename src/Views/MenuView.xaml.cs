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
    public partial class MenuView : UserControl
    {
        public MenuView()
        {
            InitializeComponent();
        }

        private void DrinksDataGrid_LoadingRow(object sender, System.Windows.Controls.DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }

        private void DrinksDataGrid_UnloadingRow(object sender, System.Windows.Controls.DataGridRowEventArgs e)
        {
            // Tự động cập nhật lại STT cho các dòng còn lại ngay khi xóa 1 dòng
            Dispatcher.BeginInvoke(new Action(() =>
            {
                for (int i = 0; i < DrinksDataGrid.Items.Count; i++)
                {
                    if (DrinksDataGrid.ItemContainerGenerator.ContainerFromIndex(i) is System.Windows.Controls.DataGridRow row)
                    {
                        row.Header = (i + 1).ToString();
                    }
                }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

    }
}
