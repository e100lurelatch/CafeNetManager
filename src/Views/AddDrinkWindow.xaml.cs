using CafeNetManager.Models;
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

namespace CafeNetManager.Views
{
    public partial class AddDrinkWindow : Window
    {
        // Thuộc tính lưu món mới sau khi nhập xong để gửi về MenuViewModel
        public Drink? NewDrink { get; private set; }

        public AddDrinkWindow()
        {
            InitializeComponent();
            txtName.Focus(); // Tự động đặt con trỏ chuột vào ô Tên món
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra tên món không được để trống
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên món!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            // 2. Kiểm tra giá tiền phải là số hợp lệ và >= 0
            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("Giá bán phải là một số hợp lệ!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                return;
            }

            // 3. Đóng gói dữ liệu vào đối tượng Drink
            NewDrink = new Drink
            {
                Name = txtName.Text.Trim(),
                Price = price,
                Category = string.IsNullOrWhiteSpace(cbCategory.Text) ? "Khác" : cbCategory.Text.Trim()
            };

            // Báo hiệu đã bấm Lưu và tự động đóng Dialog
            this.DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private string _selectedImagePath = string.Empty;

        private void BtnChooseImage_Click(object sender, RoutedEventArgs e)
        {
            var openFile = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.webp",
                Title = "Chọn hình ảnh món ăn"
            };

            if (openFile.ShowDialog() == true)
            {
                _selectedImagePath = openFile.FileName;
                imgPreview.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(_selectedImagePath));
            }
        }

    }
}
