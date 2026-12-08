using System;
using System.Linq;
using QuanLiDienThoaiDD.Models;

namespace QuanLiDienThoaiDD.Services
{
    public static class DocumentNumberService
    {
        public static string NextOrderId(QLHANGHOA_PHUKIEN_WEBEntities db)
        {
            return Next(db.DONHANGs.Select(x => x.MaDonHang), "DH", 12);
        }

        public static string NextCustomerId(QLHANGHOA_PHUKIEN_WEBEntities db)
        {
            return Next(db.KHACHHANGs.Select(x => x.MaKH), "KH", 8);
        }

        private static string Next(IQueryable<string> existingIds, string prefix, int randomLength)
        {
            for (var attempt = 0; attempt < 5; attempt++)
            {
                var suffix = Guid.NewGuid().ToString("N").Substring(0, randomLength).ToUpperInvariant();
                var candidate = prefix + suffix;
                if (!existingIds.Contains(candidate)) return candidate;
            }

            throw new InvalidOperationException("Không thể tạo mã chứng từ duy nhất.");
        }
    }
}
