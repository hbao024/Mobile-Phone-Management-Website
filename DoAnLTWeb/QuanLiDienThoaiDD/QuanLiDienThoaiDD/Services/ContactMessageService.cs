using System;
using System.Data.SqlClient;
using QuanLiDienThoaiDD.Models;

namespace QuanLiDienThoaiDD.Services
{
    public static class ContactMessageService
    {
        public static void Create(
            QLHANGHOA_PHUKIEN_WEBEntities db,
            string hoTen,
            string email,
            string soDienThoai,
            string noiDung)
        {
            db.Database.ExecuteSqlCommand(@"
                INSERT dbo.LIENHE (HoTen, Email, SoDienThoai, NoiDung)
                VALUES (@hoTen, @email, @phone, @content)",
                new SqlParameter("@hoTen", hoTen),
                new SqlParameter("@email", email),
                new SqlParameter("@phone", (object)soDienThoai ?? DBNull.Value),
                new SqlParameter("@content", noiDung));
        }
    }
}
