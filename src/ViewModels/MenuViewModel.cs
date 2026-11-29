using CafeNetManager.Models;
using CafeNetManager.Views;
using ClosedXML.Excel;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CafeNetManager.ViewModels
{
    public class MenuViewModel : ViewModelBase
    {
        public ObservableCollection<Drink> Drinks { get; set; }

        private Drink? _selectedDrink;
        public Drink? SelectedDrink
        {
            get => _selectedDrink;
            set => SetProperty(ref _selectedDrink, value);
        }

        private string _searchKeyword = string.Empty;
        public string SearchKeyword
        {
            get => _searchKeyword;
            set => SetProperty(ref _searchKeyword, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand AddCommand { get; } 
        public ICommand ImportCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SearchCommand { get; }

        public MenuViewModel()
        {
            // Khởi tạo dữ liệu mẫu ban đầu
            _allDrinks = new List<Drink>
            {
                new Drink { DrinkId = 1, Name = "Cafe đen nóng/đá", Price = 10000, Category = "Cà phê" },
                new Drink { DrinkId = 2, Name = "Cafe sữa nóng/đá", Price = 15000, Category = "Cà phê" },
                new Drink { DrinkId = 3, Name = "Cam vắt", Price = 30000, Category = "Nước ép" },
                new Drink { DrinkId = 4, Name = "Trà đào cam sả", Price = 25000, Category = "Trà" }
            };

            Drinks = new ObservableCollection<Drink>(_allDrinks);

            RefreshCommand = new RelayCommand(_ => RefreshData());

            AddCommand = new RelayCommand(_ => AddNewDrink());

            DeleteCommand = new RelayCommand(_ => DeleteSelectedDrink());

            ImportCommand = new RelayCommand(_ => ImportFromExcel());

            SearchCommand = new RelayCommand(_ => SearchDrinks());
        }

        private List<Drink> _allDrinks = new List<Drink>();
        private void RefreshData()
        {
            SearchKeyword = string.Empty; // Xóa trắng ô tìm kiếm
            Drinks.Clear();
            foreach (var item in _allDrinks)
            {
                Drinks.Add(item);
            }
            SelectedDrink = null;
        }

        private void AddNewDrink()
        {
            var dialog = new AddDrinkWindow();

            // ShowDialog() sẽ khóa màn hình chính lại cho đến khi người dùng nhập xong và đóng Dialog
            if (dialog.ShowDialog() == true && dialog.NewDrink != null)
            {
                // Tự động sinh DrinkId tiếp theo
                int nextId = _allDrinks.Any() ? _allDrinks.Max(d => d.DrinkId) + 1 : 1;
                dialog.NewDrink.DrinkId = nextId;

                // Thêm vào cả danh sách gốc và bảng hiển thị
                _allDrinks.Add(dialog.NewDrink);
                Drinks.Add(dialog.NewDrink);

                // Tự động bôi sáng chọn luôn món vừa thêm trên bảng
                SelectedDrink = dialog.NewDrink;
            }
        }
        private void DeleteSelectedDrink()
        {
            // 1. Kiểm tra xem người dùng đã click chọn dòng nào trên bảng chưa
            if (Drinks.Count == 0)
            {
                MessageBox.Show("Danh sách thực đơn hiện đang trống!", "Thông báo");
                return;
            }


            if (SelectedDrink != null)
            {
                var result = MessageBox.Show(
                    $"Xóa món '{SelectedDrink.Name}' ?",
                    "Xác nhận xóa món",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    Drinks.Remove(SelectedDrink);
                    SelectedDrink = null; // Bỏ chọn sau khi xóa
                }
            }

            else 
            {
                var result = MessageBox.Show(
                $"XÓA TOÀN BỘ {Drinks.Count} món trong danh sách ?",
                "Thông báo",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _allDrinks.Clear(); // Xóa sạch danh sách gốc
                    Drinks.Clear();     // Xóa sạch bảng hiển thị
                }
            }
        }

        private void ImportFromExcel()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls|All Files (*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true, // Tự động nhớ lại thư mục bạn vừa mở lần trước
                Title = "Chọn file Excel danh sách thực đơn"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Dùng FileStream với FileShare.ReadWrite để tránh 100% lỗi file đang mở ở nơi khác
                    using (var stream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rows = worksheet.RowsUsed().Skip(1);

                        int nextId = _allDrinks.Any() ? _allDrinks.Max(d => d.DrinkId) + 1 : 1;
                        int count = 0;

                        foreach (var row in rows)
                        {
                            string name = row.Cell(1).GetString().Trim();
                            string priceText = row.Cell(2).GetString().Trim();
                            string category = row.Cell(3).GetString().Trim();

                            if (!string.IsNullOrEmpty(name) && decimal.TryParse(priceText, out decimal price))
                            {
                                var newDrink = new Drink
                                {
                                    DrinkId = nextId++,
                                    Name = name,
                                    Price = price,
                                    Category = string.IsNullOrEmpty(category) ? "Khác" : category
                                };

                                _allDrinks.Add(newDrink); // Lưu vào danh sách gốc
                                Drinks.Add(newDrink);     // Hiển thị lên bảng DataGrid
                                count++;
                            }
                        }

                        MessageBox.Show($"Đã import thành công {count} món vào thực đơn!", "Thông báo");
                    }
                }
                catch (Exception ex)
                {
                    // Hiện chi tiết lỗi thực sự (ví dụ sai định dạng file .xlsx) nếu có
                    MessageBox.Show("Không thể đọc file Excel:\n" + ex.Message, "Lỗi Import");
                }
            }
        }

        private void SearchDrinks()
        {
            string keyword = SearchKeyword?.Trim().ToLower() ?? string.Empty;

            Drinks.Clear();
            var filtered = string.IsNullOrEmpty(keyword)
                ? _allDrinks
                : _allDrinks.Where(d => d.Name.ToLower().Contains(keyword) || d.Category.ToLower().Contains(keyword));

            foreach (var item in filtered)
            {
                Drinks.Add(item);
            }
        }

    }
}
