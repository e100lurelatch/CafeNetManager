using CafeNetManager.DAL;
using CafeNetManager.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CafeNetManager.Services
{
    public class SqlDashboardService
    {
        public DashboardSummary GetSummary()
        {
            var summary = new DashboardSummary();

            // Đếm tổng số bàn và số bàn đang có khách (giả sử Status = 'Occupied' hoặc khác 'Empty')
            string sqlTables = @"
                SELECT 
                    COUNT(*) AS TotalTables,
                    COUNT(CASE WHEN CAST(Status AS NVARCHAR(50)) NOT IN (N'Trống', N'Empty', N'0') THEN 1 END) AS ActiveTables
                FROM CafeTables";
            DataTable dtTable = DataProvider.Instance.ExecuteQuery(sqlTables);
            if (dtTable.Rows.Count > 0)
            {
                summary.TotalTables = dtTable.Rows[0]["TotalTables"] != DBNull.Value ? Convert.ToInt32(dtTable.Rows[0]["TotalTables"]) : 0;
                summary.ActiveTables = dtTable.Rows[0]["ActiveTables"] != DBNull.Value ? Convert.ToInt32(dtTable.Rows[0]["ActiveTables"]) : 0;
            }

            // Tính tổng doanh thu và số hóa đơn trong ngày hôm nay (bảng Invoices)
            string sqlInvoice = @"
                SELECT 
                    COUNT(*) AS TodayInvoices,
                    ISNULL(SUM(Total), 0) AS TodayRevenue
                FROM Invoices
                WHERE CAST(PaidAt AS DATE) = CAST(GETDATE() AS DATE)";
            DataTable dtInv = DataProvider.Instance.ExecuteQuery(sqlInvoice);
            if (dtInv.Rows.Count > 0)
            {
                summary.TodayInvoices = Convert.ToInt32(dtInv.Rows[0]["TodayInvoices"]);
                summary.TodayRevenue = Convert.ToDecimal(dtInv.Rows[0]["TodayRevenue"]);
            }

            // Đếm số ưu đãi đang chạy
            string sqlPromo = "SELECT COUNT(*) FROM Promotions WHERE IsActive = 1";
            object? promoCount = DataProvider.Instance.ExecuteScalar(sqlPromo);
            summary.ActivePromotions = promoCount != null ? Convert.ToInt32(promoCount) : 0;

            return summary;
        }

        // 2. Lấy tỷ lệ số lượng món theo từng danh mục (cho Biểu đồ tròn)
        public List<CategoryStat> GetCategoryStats()
        {
            var list = new List<CategoryStat>();
            string sql = @"
                SELECT Category, COUNT(*) AS DrinkCount
                FROM Drinks
                GROUP BY Category";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CategoryStat
                {
                    CategoryName = row["Category"]?.ToString() ?? "Khác",
                    DrinkCount = Convert.ToInt32(row["DrinkCount"])
                });
            }
            return list;
        }

        // 3. Lấy doanh thu 7 ngày gần nhất (cho Biểu đồ đường/cột)
        public List<RevenueStat> GetRecentRevenueStats()
        {
            var list = new List<RevenueStat>();
            string sql = @"
                SELECT TOP 7
                    FORMAT(CAST(PaidAt AS DATE), 'dd/MM') AS Ngay,
                    SUM(Total) AS DoanhThu
                FROM Invoices
                GROUP BY CAST(PaidAt AS DATE)
                ORDER BY CAST(PaidAt AS DATE) ASC";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new RevenueStat
                {
                    Label = row["Ngay"]?.ToString() ?? "",
                    TotalAmount = Convert.ToDecimal(row["DoanhThu"])
                });
            }
            return list;
        }
    }
}
