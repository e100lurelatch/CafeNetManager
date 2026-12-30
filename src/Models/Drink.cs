using System;
using System.IO;

namespace CafeNetManager.Models
{
    // Món trong menu. Quân (Module 01) quản lý CRUD menu,
    // Bảo chỉ đọc danh sách này để gọi món. Nếu Quân đặt tên khác (VD: DoUong) thì thống nhất lại.
    public class Drink
    {
        public int DrinkId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? Description { get; set; }     
        public string? ImagePath { get; set; }
        public string FullImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(ImagePath))
                    return "/Images/logo.jpg"; 

                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImagePath);
                return File.Exists(fullPath) ? fullPath : "/Images/logo.jpg";
            }
        }
    }
}
