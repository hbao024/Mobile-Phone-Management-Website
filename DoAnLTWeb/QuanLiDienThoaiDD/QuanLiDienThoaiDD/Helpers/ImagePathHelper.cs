using System;
using System.Collections.Generic;

namespace QuanLiDienThoaiDD.Helpers
{
    public static class ImagePathHelper
    {
        private const string LegacyRoot = "/images/";
        private const string ContentRoot = "/Content/images/";

        // Giữ tương thích với các bản ghi cũ trong cơ sở dữ liệu khi ảnh được
        // phân loại vào thư mục Thietbi.
        private static readonly IDictionary<string, string> LegacyProductPaths =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ContentRoot + "iphone15-black.jpg", ContentRoot + "Thietbi/iphone15-black.jpg" },
                { ContentRoot + "iphone15-blue.jpg", ContentRoot + "Thietbi/iphone15-blue.jpg" },
                { ContentRoot + "galaxy-s24-black.jpg", ContentRoot + "Thietbi/galaxy-s24-black.jpg" },
                { ContentRoot + "redmi-note13-blue.jpg", ContentRoot + "Thietbi/redmi-note13-blue.jpg" },
                { ContentRoot + "oppo-reno11-green.jpg", ContentRoot + "Thietbi/oppo-reno11-green.jpg" },
                { ContentRoot + "anker-cable.jpg", ContentRoot + "Thietbi/anker-cable.jpg" }
            };

        public static string ToPublicUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;

            var path = value.Trim();
            if (path.StartsWith("~/", StringComparison.Ordinal)) path = path.Substring(1);
            if (path.StartsWith(LegacyRoot, StringComparison.OrdinalIgnoreCase))
                path = ContentRoot + path.Substring(LegacyRoot.Length);
            if (path.StartsWith(ContentRoot, StringComparison.OrdinalIgnoreCase)
                && path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                path = path.Substring(0, path.Length - ".png".Length) + ".jpg";

            string categorizedPath;
            if (LegacyProductPaths.TryGetValue(path, out categorizedPath))
                path = categorizedPath;

            return path;
        }
    }
}
