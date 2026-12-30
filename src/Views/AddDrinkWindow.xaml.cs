using CafeNetManager.Models;
using CafeNetManager.Services;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace CafeNetManager.Views
{
    public partial class AddDrinkWindow : Window
    {
        // Thuộc tính lưu món mới sau khi nhập xong để gửi về MenuViewModel
        public Drink? NewDrink { get; private set; }

        // Lưu đường dẫn tương đối sau khi copy ảnh vào thư mục dự án (VD: Images\Drinks\abc.jpg)
        private string? _savedRelativeImagePath = null;

        public AddDrinkWindow()
        {
            InitializeComponent();
            var categoryService = new SqlCategoryService();
            var categoryNames = categoryService.GetAllCategories()
                                               .Select(c => c.CategoryName)
                                               .ToList();

            cbCategory.ItemsSource = categoryNames;
            if (categoryNames.Count > 0)
            {
                cbCategory.SelectedIndex = 0;
            }

            txtName.Focus();
        }

        public AddDrinkWindow(Drink drinkToEdit) : this()
        {
            Title = "Cập nhật thông tin món";

            // 1. Đổ dữ liệu văn bản cũ lên các ô nhập
            txtName.Text = drinkToEdit.Name;
            txtPrice.Text = drinkToEdit.Price.ToString("0");
            cbCategory.Text = drinkToEdit.Category;
            txtDescription.Text = drinkToEdit.Description;

            // 2. Giữ lại đường dẫn ảnh cũ để không bị mất nếu người dùng không đổi ảnh
            _savedRelativeImagePath = drinkToEdit.ImagePath;

            // 3. Hiển thị ảnh cũ lên khung xem trước imgPreview (nếu món đó có ảnh)
            if (!string.IsNullOrWhiteSpace(drinkToEdit.ImagePath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, drinkToEdit.ImagePath);
                if (File.Exists(fullPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bitmap.EndInit();

                    imgPreview.Source = bitmap;
                }
            }
        }

        private void BtnChooseImage_Click(object sender, RoutedEventArgs e)
        {
            var openFile = new OpenFileDialog
            {
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp",
                Title = "Chọn hình ảnh món ăn"
            };

            if (openFile.ShowDialog() == true)
            {
                try
                {
                    string sourceFilePath = openFile.FileName;

                    // 1. Tạo thư mục Images\Drinks ngay trong thư mục chạy của app
                    string appFolder = AppDomain.CurrentDomain.BaseDirectory;
                    string targetFolder = Path.Combine(appFolder, "Images", "Drinks");
                    if (!Directory.Exists(targetFolder))
                    {
                        Directory.CreateDirectory(targetFolder);
                    }

                    // 2. Tạo tên file duy nhất (Guid) để không bị ghi đè khi chọn trùng tên
                    string extension = Path.GetExtension(sourceFilePath);
                    string newFileName = $"{Guid.NewGuid()}{extension}";
                    string destFilePath = Path.Combine(targetFolder, newFileName);

                    // 3. Copy ảnh vào thư mục cục bộ của app
                    File.Copy(sourceFilePath, destFilePath, true);

                    // 4. Lưu lại đường dẫn tương đối để chuẩn bị lưu vào SQL Server
                    _savedRelativeImagePath = Path.Combine("Images", "Drinks", newFileName);

                    // 5. Hiển thị ảnh lên khung xem trước (Dùng CacheOption.OnLoad để không khóa file)
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(destFilePath, UriKind.Absolute);
                    bitmap.EndInit();

                    imgPreview.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tải ảnh: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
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

            // 3. Đóng gói đầy đủ dữ liệu (kèm Mô tả và Đường dẫn ảnh) vào đối tượng Drink
            NewDrink = new Drink
            {
                Name = txtName.Text.Trim(),
                Price = price,
                Category = string.IsNullOrWhiteSpace(cbCategory.Text) ? "Khác" : cbCategory.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                ImagePath = _savedRelativeImagePath
            };

            // Báo hiệu đã bấm Lưu và tự động đóng Dialog
            this.DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
