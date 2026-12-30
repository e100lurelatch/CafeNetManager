using CafeNetManager.Models;
using CafeNetManager.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace CafeNetManager.ViewModels
{
    public class CategoryViewModel : ViewModelBase
    {
        private readonly SqlCategoryService _service = null!;
        public ObservableCollection<Category> Categories { get; set; } = new();

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    // Khi bấm chọn 1 dòng bên trái -> tự đổ tên vào ô Cập nhật bên phải
                    EditCategoryName = value?.CategoryName ?? string.Empty;
                }
            }
        }

        private string _newCategoryName = string.Empty;
        public string NewCategoryName
        {
            get => _newCategoryName;
            set => SetProperty(ref _newCategoryName, value);
        }

        private string _editCategoryName = string.Empty;
        public string EditCategoryName
        {
            get => _editCategoryName;
            set => SetProperty(ref _editCategoryName, value);
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        public CategoryViewModel()
        {
            AddCommand = new RelayCommand(_ => AddCategory());
            UpdateCommand = new RelayCommand(_ => UpdateCategory());
            DeleteCommand = new RelayCommand(_ => DeleteCategory());

            if (DesignerProperties.GetIsInDesignMode(new DependencyObject())) return;

            try
            {
                _service = new SqlCategoryService();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu Loại món ăn:\n{ex.Message}\n\nChi tiết: {ex.InnerException?.Message}",
                                "Lỗi khởi tạo CategoryView", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            Categories.Clear();
            foreach (var item in _service.GetAllCategories())
                Categories.Add(item);
        }

        private void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName))
            {
                MessageBox.Show("Vui lòng nhập tên loại món mới!", "Thông báo");
                return;
            }
            _service.AddCategory(NewCategoryName.Trim());
            NewCategoryName = string.Empty;
            LoadData();
        }

        private void UpdateCategory()
        {
            if (SelectedCategory == null)
            {
                MessageBox.Show("Vui lòng chọn loại món cần sửa ở bảng bên trái!", "Thông báo");
                return;
            }
            if (string.IsNullOrWhiteSpace(EditCategoryName)) return;

            _service.UpdateCategory(SelectedCategory.CategoryId, SelectedCategory.CategoryName, EditCategoryName.Trim());
            LoadData();
        }

        private void DeleteCategory()
        {
            if (SelectedCategory == null)
            {
                MessageBox.Show("Vui lòng chọn loại món cần xóa!", "Thông báo");
                return;
            }
            if (MessageBox.Show($"Xóa loại '{SelectedCategory.CategoryName}'?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _service.DeleteCategory(SelectedCategory.CategoryId);
                EditCategoryName = string.Empty;
                LoadData();
            }
        }
    }
}
