using System;
using System.Windows.Input;
using CafeNetManager.Services;
using CafeNetManager.Views;

namespace CafeNetManager.ViewModels
{
    /// <summary>
    /// Dữ liệu hiển thị cho trang mặc định "Tổng quan" (render qua DataTemplate trong MainWindow.xaml).
    /// </summary>
    public sealed class DashboardHomeContent
    {
        public string UserName { get; }
        public string CurrentDateText { get; }

        public DashboardHomeContent(string userName, string currentDateText)
        {
            UserName = string.IsNullOrWhiteSpace(userName) ? "Admin" : userName;
            CurrentDateText = currentDateText;
        }
    }

    /// <summary>
    /// ViewModel điều hướng chính cho MainWindow của ÊM COFFEE - CafeNetManager.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private object? _currentView;
        private string _currentTitle = string.Empty;
        private string _currentSubtitle = string.Empty;
        private string _currentUserName;
        private string _currentUserRole;

        public object? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string CurrentTitle
        {
            get => _currentTitle;
            set => SetProperty(ref _currentTitle, value);
        }

        public string CurrentSubtitle
        {
            get => _currentSubtitle;
            set => SetProperty(ref _currentSubtitle, value);
        }

        public string CurrentUserName
        {
            get => _currentUserName;
            set
            {
                if (SetProperty(ref _currentUserName, value))
                {
                    OnPropertyChanged(nameof(CurrentUserInitial));
                }
            }
        }

        public string CurrentUserRole
        {
            get => _currentUserRole;
            set => SetProperty(ref _currentUserRole, value);
        }

        public string CurrentUserInitial =>
            string.IsNullOrWhiteSpace(CurrentUserName)
                ? "A"
                : CurrentUserName.Trim()[0].ToString().ToUpperInvariant();

        public string CurrentDateText => DateTime.Now.ToString("dd/MM/yyyy");

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        public event Action? LogoutRequested;

        public MainViewModel()
        {
            var currentUser = UserSession.CurrentUser;
            if (currentUser != null && !string.IsNullOrWhiteSpace(currentUser.FullName))
            {
                _currentUserName = currentUser.FullName;
            }
            else if (currentUser != null && !string.IsNullOrWhiteSpace(currentUser.Username))
            {
                _currentUserName = currentUser.Username;
            }
            else
            {
                _currentUserName = "Admin";
            }

            _currentUserRole = currentUser != null && !string.IsNullOrWhiteSpace(currentUser.Role)
                ? currentUser.Role
                : "Quản trị viên";

            NavigateCommand = new RelayCommand(param => Navigate(param?.ToString() ?? "Dashboard"));
            LogoutCommand = new RelayCommand(_ =>
            {
                UserSession.CurrentUser = null;
                LogoutRequested?.Invoke();
            });

            // Mặc định mở mục "Tổng quan" khi khởi tạo MainWindow
            Navigate("Dashboard");
        }

        private void Navigate(string menuKey)
        {
            switch (menuKey)
            {
                case "Dashboard":
                    CurrentTitle = "Tổng quan";
                    CurrentSubtitle = "Chào mừng quay trở lại hệ thống quản lý ÊM COFFEE";
                    //CurrentView = new DashboardHomeContent(CurrentUserName, CurrentDateText);
                    CurrentView = new DashboardView();
                    break;

                case "Table":
                    CurrentTitle = "Sơ đồ bàn & Gọi món";
                    CurrentSubtitle = "Theo dõi trạng thái bàn, tạo đơn gọi món và thanh toán";
                    // TODO: Thay Placeholder bằng View thật: CurrentView = new TableView();
                    CurrentView = new DashboardPlaceholderView(
                        "Sơ đồ bàn & Gọi món",
                        "\uE80A",
                        "Quản lý sơ đồ bàn, thêm đồ uống vào hóa đơn và xử lý thanh toán.");
                    break;

                case "TableManager":
                    CurrentTitle = "Quản lý bàn";
                    CurrentSubtitle = "Thêm, sửa, xóa và cấu hình danh sách bàn trong quán";
                    // TODO: Thay Placeholder bằng View thật: CurrentView = new TableManagerView();
                    CurrentView = new DashboardPlaceholderView(
                        "Quản lý bàn",
                        "\uE713",
                        "Cấu hình khu vực, số lượng và trạng thái bàn của quán.");
                    break;
                    // Thêm tính năng QLTD
                case "MenuManagement":
                    CurrentTitle = "Quản lý thực đơn";
                    CurrentSubtitle = "Thêm, sửa, xóa và quản lý danh sách đồ uống, món ăn";
                    // TODO: Thay Placeholder bằng View thật: CurrentView = new MenuView(); -
                    CurrentView = new MenuView();
                    break;

                // THÊM NHÁNH NÀY CHO NÚT "LOẠI MÓN ĂN":
                case "CategoryManagement":
                    CurrentTitle = "Quản lý loại món ăn";
                    CurrentSubtitle = "Thêm, sửa, xóa các nhóm danh mục đồ uống và thức ăn";
                    // TODO: Sau khi tạo xong CategoryView, đổi dòng dưới thành: CurrentView = new CategoryView();
                    CurrentView = new CategoryView();
                    break;

                case "Promotion":
                    CurrentTitle = "Ưu đãi";
                    CurrentSubtitle = "Quản lý mã giảm giá và chương trình khuyến mãi";
                    // TODO: Thay Placeholder bằng View thật: CurrentView = new PromotionView();
                    CurrentView = new DashboardPlaceholderView(
                        "Ưu đãi",
                        "\uE8EC",
                        "Thiết lập chương trình ưu đãi, voucher và mức giảm giá áp dụng.");
                    break;

                case "InvoiceHistory":
                    CurrentTitle = "Lịch sử hóa đơn";
                    CurrentSubtitle = "Tra cứu, lọc và in lại các hóa đơn đã thanh toán";
                    // TODO: Thay Placeholder bằng View thật: CurrentView = new InvoiceHistoryView();
                    CurrentView = new DashboardPlaceholderView(
                        "Lịch sử hóa đơn",
                        "\uE81C",
                        "Xem danh sách hóa đơn đã xuất, chi tiết món và tổng doanh thu.");
                    break;

                case "Account":
                    CurrentTitle = "Thông tin tài khoản";
                    CurrentSubtitle = "Quản lý hồ sơ người dùng và bảo mật tài khoản";
                    CurrentView = new AccountView();
                    break;

                default:
                    CurrentTitle = "Tổng quan";
                    CurrentSubtitle = "Chào mừng quay trở lại hệ thống quản lý ÊM COFFEE";
                    CurrentView = new DashboardHomeContent(CurrentUserName, CurrentDateText);
                    break;
            }
        }
    }
}
