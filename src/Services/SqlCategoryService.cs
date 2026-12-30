using System;
using System.Collections.Generic;
using System.Data;
using CafeNetManager.DAL;
using CafeNetManager.Models;

namespace CafeNetManager.Services
{
    public class SqlCategoryService
    {
        public List<Category> GetAllCategories()
        {
            var list = new List<Category>();
            string sql = "SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryId ASC";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);

            int stt = 1;
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Category
                {
                    STT = stt++,
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryName = row["CategoryName"]?.ToString() ?? string.Empty
                });
            }
            return list;
        }

        public int AddCategory(string categoryName)
        {
            string sql = "INSERT INTO Categories (CategoryName) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            var parameters = new Dictionary<string, object?>
            {
                { "@Name", categoryName }
            };

            object? result = DataProvider.Instance.ExecuteScalar(sql, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public void UpdateCategory(int categoryId, string oldName, string newName)
        {
            // Dùng Transaction có sẵn trong DataProvider để cập nhật đồng bộ cả 2 bảng
            DataProvider.Instance.ExecuteInTransaction((conn, tran) =>
            {
                string sqlUpdateCat = "UPDATE Categories SET CategoryName = @NewName WHERE CategoryId = @Id";
                var paramCat = new Dictionary<string, object?>
                {
                    { "@NewName", newName },
                    { "@Id", categoryId }
                };
                using (var cmd1 = DataProvider.Command(conn, tran, sqlUpdateCat, paramCat))
                {
                    cmd1.ExecuteNonQuery();
                }

                // Cập nhật luôn tên loại bên bảng Drinks của nhóm để không bị lệch dữ liệu
                string sqlUpdateDrinks = "UPDATE Drinks SET Category = @NewName WHERE Category = @OldName";
                var paramDrinks = new Dictionary<string, object?>
                {
                    { "@NewName", newName },
                    { "@OldName", oldName }
                };
                using (var cmd2 = DataProvider.Command(conn, tran, sqlUpdateDrinks, paramDrinks))
                {
                    cmd2.ExecuteNonQuery();
                }
            });
        }

        public bool DeleteCategory(int categoryId)
        {
            string sql = "DELETE FROM Categories WHERE CategoryId = @Id";
            var parameters = new Dictionary<string, object?>
            {
                { "@Id", categoryId }
            };

            return DataProvider.Instance.ExecuteNonQuery(sql, parameters) > 0;
        }
    }
}
