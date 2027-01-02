using System;
using System.Collections.Generic;
using System.Text;

namespace CafeNetManager.Models
{
    public class DashboardSummary
    {
        public int ActiveTables { get; set; }      // Số bàn đang phục vụ
        public int TotalTables { get; set; }       // Tổng số bàn
        public decimal TodayRevenue { get; set; }  // Doanh thu hôm nay
        public int TodayInvoices { get; set; }     // Số hóa đơn trong ngày
        public int ActivePromotions { get; set; }  // Ưu đãi đang chạy
    }

    // 2. Dữ liệu cho biểu đồ doanh thu theo ngày/tháng
    public class RevenueStat
    {
        public string Label { get; set; } = string.Empty; // Ví dụ: "01/01", "Tháng 1"
        public decimal TotalAmount { get; set; }          // Tổng tiền
    }

    // 3. Dữ liệu cho biểu đồ tròn tỷ lệ loại món
    public class CategoryStat
    {
        public string CategoryName { get; set; } = string.Empty; // Tên loại món
        public int DrinkCount { get; set; }                      // Số lượng món
    }
}
