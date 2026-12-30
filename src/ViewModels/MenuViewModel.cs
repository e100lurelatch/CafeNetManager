using CafeNetManager.DAL;
using CafeNetManager.Models;
using CafeNetManager.Services;
using CafeNetManager.Views;
using ClosedXML.Excel;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.ComponentModel;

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
        public ICommand EditCommand { get; }
        public ICommand ImportCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SearchCommand { get; }
        private readonly SqlDrinkService _drinkService = null!;

        public MenuViewModel()
        {
            RefreshCommand = new RelayCommand(_ => RefreshData());
            AddCommand = new RelayCommand(_ => AddNewDrink());
            EditCommand = new RelayCommand(_ => EditSelectedDrink());
            DeleteCommand = new RelayCommand(_ => DeleteSelectedDrink());
            ImportCommand = new RelayCommand(_ => ImportFromExcel());
            SearchCommand = new RelayCommand(_ => SearchDrinks());

            // 1. Kiểm tra nếu đang ở XAML Designer thì dừng lại ngay
            if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
            {
                Drinks = new ObservableCollection<Drink>();
                return;
            }


            _drinkService = new SqlDrinkService();
            _allDrinks = _drinkService.GetAllDrinks();
            Drinks = new ObservableCollection<Drink>(_allDrinks);
        }

        private List<Drink> _allDrinks = new List<Drink>();
        private void RefreshData()
        {
            SearchKeyword = string.Empty;

            _allDrinks = _drinkService.GetAllDrinks();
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

            if (dialog.ShowDialog() == true && dialog.NewDrink != null)
            {
                try
                {
                    // 1. Lưu xuống SQL Server và lấy DrinkId tự tăng từ Database
                    int createdId = _drinkService.AddDrink(dialog.NewDrink);
                    dialog.NewDrink.DrinkId = createdId;

                    // 2. Thêm vào danh sách hiển thị trên UI
                    _allDrinks.Add(dialog.NewDrink);
                    Drinks.Add(dialog.NewDrink);

                    // 3. Tự động chọn món vừa thêm
                    SelectedDrink = dialog.NewDrink;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu món vào Database:\n{ex.Message}", "Lỗi SQL", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditSelectedDrink()
        {
            if (SelectedDrink == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong danh sách để sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Truyền món đang chọn sang cửa sổ AddDrinkWindow (hoặc DrinkDialogWindow)
            var dialog = new AddDrinkWindow(SelectedDrink);

            if (dialog.ShowDialog() == true && dialog.NewDrink != null)
            {
                try
                {

                    dialog.NewDrink.DrinkId = SelectedDrink.DrinkId;

                    _drinkService.UpdateDrink(dialog.NewDrink);

                    int indexAll = _allDrinks.FindIndex(d => d.DrinkId == SelectedDrink.DrinkId);
                    if (indexAll != -1) _allDrinks[indexAll] = dialog.NewDrink;

                    int indexUi = Drinks.IndexOf(SelectedDrink);
                    if (indexUi != -1) Drinks[indexUi] = dialog.NewDrink;

                    SelectedDrink = dialog.NewDrink;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi cập nhật món:\n{ex.Message}", "Lỗi SQL", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void DeleteSelectedDrink()
        {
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
                    _drinkService.DeleteDrink(SelectedDrink.DrinkId); // Xóa dưới SQL
                    _allDrinks.Remove(SelectedDrink);
                    Drinks.Remove(SelectedDrink);
                    SelectedDrink = null;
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
                    _drinkService.DeleteAllDrinks(); // Xóa toàn bộ dưới SQL
                    _allDrinks.Clear();
                    Drinks.Clear();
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
