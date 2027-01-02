using CafeNetManager.DAL;
using CafeNetManager.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace CafeNetManager.Services
{
    public class SqlDrinkService
    {
        // Lấy toàn bộ danh sách món từ SQL Server
        public List<Drink> GetAllDrinks()
        {
            var list = new List<Drink>();
            string sql = "SELECT DrinkId, Name, Category, Price, IsAvailable, Description, ImagePath FROM Drinks ORDER BY DrinkId ASC";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Drink
                {
                    DrinkId = Convert.ToInt32(row["DrinkId"]),
                    Name = row["Name"].ToString() ?? string.Empty,
                    Category = row["Category"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(row["Price"]),
                    IsAvailable = row["IsAvailable"] != DBNull.Value && Convert.ToBoolean(row["IsAvailable"]),
                    Description = row["Description"] == DBNull.Value ? null : row["Description"].ToString(),
                    ImagePath = row["ImagePath"] == DBNull.Value ? null : row["ImagePath"].ToString()
                });
            }
            return list;
        }

        // Thêm món mới vào SQL Server và trả về ID vừa tạo
        public int AddDrink(Drink drink)
        {
            string sql = @"INSERT INTO Drinks (Name, Category, Price, IsAvailable, Description, ImagePath)
                           OUTPUT INSERTED.DrinkId
                           VALUES (@Name, @Category, @Price, 1, @Description, @ImagePath)";

            var parameters = new Dictionary<string, object?>
            {
                { "@Name", drink.Name },
                { "@Category", drink.Category },
                { "@Price", drink.Price },
                { "@Description", drink.Description },
                { "@ImagePath", drink.ImagePath }
            };

            object? result = DataProvider.Instance.ExecuteScalar(sql, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public void UpdateDrink(Drink drink)
        {
            string sql = @"UPDATE Drinks 
                           SET Name = @Name, 
                               Category = @Category, 
                               Price = @Price, 
                               Description = @Description, 
                               ImagePath = @ImagePath 
                           WHERE DrinkId = @DrinkId";

            var parameters = new Dictionary<string, object?>
            {
                { "@DrinkId", drink.DrinkId },
                { "@Name", drink.Name },
                { "@Category", drink.Category },
                { "@Price", drink.Price },
                { "@Description", drink.Description },
                { "@ImagePath", drink.ImagePath }
            };

            DataProvider.Instance.ExecuteNonQuery(sql, parameters);
        }
        public void DeleteDrink(int drinkId)
        {
            string sql = "DELETE FROM Drinks WHERE DrinkId = @DrinkId";
            DataProvider.Instance.ExecuteNonQuery(sql, new Dictionary<string, object?> { { "@DrinkId", drinkId } });
        }
        public void DeleteAllDrinks()
        {
            string sql = "DELETE FROM Drinks";
            DataProvider.Instance.ExecuteNonQuery(sql);
        }
    }
}
