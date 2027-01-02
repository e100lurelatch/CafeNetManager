using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using CafeNetManager.Models;
using CafeNetManager.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CafeNetManager.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly SqlDashboardService _dashboardService = null!;

        public string UserName { get; }
        public string CurrentDateText => DateTime.Now.ToString("dd/MM/yyyy");

        private string _tablesStatText = "0 / 0";
        public string TablesStatText
        {
            get => _tablesStatText;
            set => SetProperty(ref _tablesStatText, value);
        }

        private string _todayRevenueText = "0 đ";
        public string TodayRevenueText
        {
            get => _todayRevenueText;
            set => SetProperty(ref _todayRevenueText, value);
        }

        private string _todayInvoicesText = "0";
        public string TodayInvoicesText
        {
            get => _todayInvoicesText;
            set => SetProperty(ref _todayInvoicesText, value);
        }

        private string _activePromotionsText = "0";
        public string ActivePromotionsText
        {
            get => _activePromotionsText;
            set => SetProperty(ref _activePromotionsText, value);
        }

        // Mốc tối đa để thanh biểu đồ tự chia tỷ lệ %
        private double _maxRevenue = 100;
        public double MaxRevenue
        {
            get => _maxRevenue;
            set => SetProperty(ref _maxRevenue, value);
        }

        private double _maxCategoryCount = 10;
        public double MaxCategoryCount
        {
            get => _maxCategoryCount;
            set => SetProperty(ref _maxCategoryCount, value);
        }

        public ObservableCollection<CategoryStat> CategoryStats { get; set; } = new();
        public ObservableCollection<RevenueStat> RevenueStats { get; set; } = new();
        public ICommand RefreshCommand { get; }
        public SolidColorPaint DarkTooltipBackground { get; } = new(SKColor.Parse("#252525"));
        public SolidColorPaint LightTextPaint { get; } = new(SKColor.Parse("#E4E4E7"));
        public DashboardViewModel()
        {
            var user = UserSession.CurrentUser;
            UserName = !string.IsNullOrWhiteSpace(user?.FullName) ? user.FullName : "Admin";

            RefreshCommand = new RelayCommand(_ => LoadDashboardData());

            if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                return;

            _dashboardService = new SqlDashboardService();
            LoadDashboardData();
        }
        private ISeries[] _revenueSeries = Array.Empty<ISeries>();
        public ISeries[] RevenueSeries
        {
            get => _revenueSeries;
            set => SetProperty(ref _revenueSeries, value);
        }

        private Axis[] _revenueXAxes = Array.Empty<Axis>();
        public Axis[] RevenueXAxes
        {
            get => _revenueXAxes;
            set => SetProperty(ref _revenueXAxes, value);
        }
        private Axis[] _revenueYAxes = Array.Empty<Axis>();
        public Axis[] RevenueYAxes
        {
            get => _revenueYAxes;
            set => SetProperty(ref _revenueYAxes, value);
        }

        private ISeries[] _categorySeries = Array.Empty<ISeries>();
        public ISeries[] CategorySeries
        {
            get => _categorySeries;
            set => SetProperty(ref _categorySeries, value);
        }
        public void LoadDashboardData()
        {
            try
            {
                DashboardSummary summary = _dashboardService.GetSummary();
                TablesStatText = $"{summary.ActiveTables} / {summary.TotalTables}";
                TodayRevenueText = $"{summary.TodayRevenue:N0} đ";
                TodayInvoicesText = summary.TodayInvoices.ToString();
                ActivePromotionsText = summary.ActivePromotions.ToString();

                // Nạp biểu đồ phân bố loại món
                CategoryStats.Clear();
                var catList = _dashboardService.GetCategoryStats();
                MaxCategoryCount = catList.Any() ? Math.Max(1, catList.Max(x => x.DrinkCount)) : 1;
                foreach (var item in catList)
                {
                    CategoryStats.Add(item);
                }

                // Nạp biểu đồ doanh thu 7 ngày
                RevenueStats.Clear();
                var revList = _dashboardService.GetRecentRevenueStats();
                MaxRevenue = revList.Any() ? Math.Max(1, (double)revList.Max(x => x.TotalAmount)) : 1;
                foreach (var item in revList)
                {
                    RevenueStats.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải dữ liệu Tổng quan:\n{ex.Message}", "Lỗi SQL", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            RevenueSeries = new ISeries[]
            {
                new LineSeries<decimal>
                {
                    Name = "Doanh thu",
                    Values = RevenueStats.Select(r => r.TotalAmount).ToArray(),
                    Stroke = new SolidColorPaint(SKColor.Parse("#F3C46B")) { StrokeThickness = 3 },
                    Fill = new SolidColorPaint(SKColor.Parse("#F3C46B").WithAlpha(45)),
                    GeometrySize = 10,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#F3C46B")) { StrokeThickness = 3 },
                    GeometryFill = new SolidColorPaint(SKColor.Parse("#1E1E1E"))
                }
            };

            RevenueXAxes = new Axis[]
            {
                new Axis
                {
                    Labels = RevenueStats.Select(r => r.Label).ToArray(),
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#A8A8A8"))
                }
            };

            RevenueYAxes = new Axis[]
            {
                new Axis
                {
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#A8A8A8")),
                    Labeler = value => $"{value:N0} đ",
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#2C2C2C")) { StrokeThickness = 1 }
                }
            };

            CategorySeries = CategoryStats.Select(c => (ISeries)new PieSeries<int>
            {
                Name = c.CategoryName,
                Values = new[] { c.DrinkCount },
                InnerRadius = 55
            }).ToArray();
        }
    }
}
