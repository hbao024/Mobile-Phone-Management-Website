using System;

namespace QuanLiDienThoaiDD.Helpers
{
    public static class ProductBadgeHelper
    {
        // Các mã sản phẩm đang được chọn để hiển thị nhãn bán chạy.
        // Có thể thay đổi danh sách này khi muốn cập nhật chiến dịch bán hàng.
        public static bool IsBestSeller(string productId)
        {
            return string.Equals(productId, "SP001", StringComparison.OrdinalIgnoreCase)
                || string.Equals(productId, "SP002", StringComparison.OrdinalIgnoreCase)
                || string.Equals(productId, "SP004", StringComparison.OrdinalIgnoreCase)
                || string.Equals(productId, "SP005", StringComparison.OrdinalIgnoreCase)
                || string.Equals(productId, "SP016", StringComparison.OrdinalIgnoreCase);
        }
    }
}
