using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using QuanLiDienThoaiDD.Models;

namespace QuanLiDienThoaiDD.Services
{
    public class VoucherRecord
    {
        public string MaVoucher { get; set; }
        public string TenVoucher { get; set; }
        public string LoaiVoucher { get; set; }
        public string KieuGiam { get; set; }
        public decimal GiaTriGiam { get; set; }
        public decimal? GiamToiDa { get; set; }
        public decimal DonToiThieu { get; set; }
        public int? SoLuotToiDa { get; set; }
        public int SoLuotDaDung { get; set; }
        public bool MoiKhachMotLan { get; set; }
        public bool YeuCauHSSV { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public bool TrangThai { get; set; }
        public string GhiChu { get; set; }
    }

    public class VoucherApplyResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public decimal Discount { get; set; }
        public VoucherRecord Voucher { get; set; }
    }

    public static class VoucherService
    {
        private const string SelectColumns = @"
            SELECT MaVoucher, TenVoucher, LoaiVoucher, KieuGiam, GiaTriGiam,
                   GiamToiDa, DonToiThieu, SoLuotToiDa, SoLuotDaDung,
                   MoiKhachMotLan, YeuCauHSSV, TuNgay, DenNgay, TrangThai, GhiChu
            FROM dbo.VOUCHER";

        public static IList<VoucherRecord> GetAll(QLHANGHOA_PHUKIEN_WEBEntities db)
        {
            return db.Database.SqlQuery<VoucherRecord>(SelectColumns + " ORDER BY TuNgay DESC, MaVoucher").ToList();
        }

        public static VoucherRecord GetByCode(QLHANGHOA_PHUKIEN_WEBEntities db, string code)
        {
            code = NormalizeCode(code);
            if (string.IsNullOrWhiteSpace(code)) return null;

            return db.Database.SqlQuery<VoucherRecord>(
                SelectColumns + " WHERE MaVoucher = @code",
                new SqlParameter("@code", code)).FirstOrDefault();
        }

        public static bool Exists(QLHANGHOA_PHUKIEN_WEBEntities db, string code)
        {
            code = NormalizeCode(code);
            return !string.IsNullOrWhiteSpace(code) && db.Database.SqlQuery<int>(
                "SELECT COUNT(1) FROM dbo.VOUCHER WHERE MaVoucher = @code",
                new SqlParameter("@code", code)).Single() > 0;
        }

        public static VoucherApplyResult Validate(QLHANGHOA_PHUKIEN_WEBEntities db, string code, decimal subtotal, string username)
        {
            code = NormalizeCode(code);
            if (string.IsNullOrWhiteSpace(code))
                return Invalid("Vui lòng nhập mã voucher.");

            var voucher = GetByCode(db, code);
            if (voucher == null)
                return Invalid("Mã voucher không tồn tại.");
            if (!voucher.TrangThai)
                return Invalid("Voucher đang tạm ngưng.");

            var now = DateTime.Now;
            if (now < voucher.TuNgay || now > voucher.DenNgay)
                return Invalid("Voucher chưa bắt đầu hoặc đã hết hạn.");
            if (voucher.SoLuotToiDa.HasValue && voucher.SoLuotDaDung >= voucher.SoLuotToiDa.Value)
                return Invalid("Voucher đã hết lượt sử dụng.");
            if (subtotal < voucher.DonToiThieu)
                return Invalid(string.Format("Đơn hàng cần đạt tối thiểu {0:N0} đ.", voucher.DonToiThieu));
            if (voucher.YeuCauHSSV && !IsStudentEmail(db, username))
                return Invalid("Voucher HSSV chỉ áp dụng cho tài khoản có email sinh viên (.edu.vn/student/sv).");
            if (voucher.MoiKhachMotLan && HasUsedByCustomer(db, voucher.MaVoucher, username))
                return Invalid("Tài khoản này đã sử dụng voucher.");

            var discount = voucher.KieuGiam == "PERCENT"
                ? subtotal * voucher.GiaTriGiam / 100m
                : voucher.GiaTriGiam;
            if (voucher.GiamToiDa.HasValue)
                discount = Math.Min(discount, voucher.GiamToiDa.Value);
            discount = Math.Max(0m, Math.Min(subtotal, Math.Round(discount, 0)));

            return new VoucherApplyResult
            {
                IsValid = true,
                Message = string.Format("Đã áp dụng {0}. Bạn được giảm {1:N0} đ.", voucher.MaVoucher, discount),
                Discount = discount,
                Voucher = voucher
            };
        }

        public static bool TryConsume(QLHANGHOA_PHUKIEN_WEBEntities db, string code)
        {
            code = NormalizeCode(code);
            if (string.IsNullOrWhiteSpace(code)) return true;

            var affected = db.Database.ExecuteSqlCommand(@"
                UPDATE dbo.VOUCHER
                SET SoLuotDaDung = SoLuotDaDung + 1
                WHERE MaVoucher = @code
                  AND TrangThai = 1
                  AND TuNgay <= SYSDATETIME()
                  AND DenNgay >= SYSDATETIME()
                  AND (SoLuotToiDa IS NULL OR SoLuotDaDung < SoLuotToiDa)",
                new SqlParameter("@code", code));
            return affected == 1;
        }

        public static void Create(QLHANGHOA_PHUKIEN_WEBEntities db, VoucherRecord voucher)
        {
            db.Database.ExecuteSqlCommand(@"
                INSERT dbo.VOUCHER
                    (MaVoucher, TenVoucher, LoaiVoucher, KieuGiam, GiaTriGiam, GiamToiDa,
                     DonToiThieu, SoLuotToiDa, SoLuotDaDung, MoiKhachMotLan, YeuCauHSSV,
                     TuNgay, DenNgay, TrangThai, GhiChu)
                VALUES
                    (@code, @name, @type, @kind, @value, @maxDiscount,
                     @minimum, @maxUses, 0, @onePerCustomer, @studentOnly,
                     @fromDate, @toDate, @active, @note)",
                Parameters(voucher, includeCode: true));
        }

        public static void Update(QLHANGHOA_PHUKIEN_WEBEntities db, string originalCode, VoucherRecord voucher)
        {
            db.Database.ExecuteSqlCommand(@"
                UPDATE dbo.VOUCHER
                SET TenVoucher = @name,
                    LoaiVoucher = @type,
                    KieuGiam = @kind,
                    GiaTriGiam = @value,
                    GiamToiDa = @maxDiscount,
                    DonToiThieu = @minimum,
                    SoLuotToiDa = @maxUses,
                    MoiKhachMotLan = @onePerCustomer,
                    YeuCauHSSV = @studentOnly,
                    TuNgay = @fromDate,
                    DenNgay = @toDate,
                    TrangThai = @active,
                    GhiChu = @note
                WHERE MaVoucher = @originalCode",
                Parameters(voucher, includeCode: false).Concat(new[] { new SqlParameter("@originalCode", NormalizeCode(originalCode)) }).ToArray());
        }

        public static void SetStatus(QLHANGHOA_PHUKIEN_WEBEntities db, string code, bool active)
        {
            db.Database.ExecuteSqlCommand(
                "UPDATE dbo.VOUCHER SET TrangThai = @active WHERE MaVoucher = @code",
                new SqlParameter("@active", active), new SqlParameter("@code", NormalizeCode(code)));
        }

        public static string NormalizeCode(string code)
        {
            return string.IsNullOrWhiteSpace(code) ? null : code.Trim().ToUpperInvariant();
        }

        private static VoucherApplyResult Invalid(string message)
        {
            return new VoucherApplyResult { IsValid = false, Message = message, Discount = 0m };
        }

        private static bool HasUsedByCustomer(QLHANGHOA_PHUKIEN_WEBEntities db, string code, string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            return db.Database.SqlQuery<int>(@"
                SELECT COUNT(1)
                FROM dbo.DONHANG d
                INNER JOIN dbo.KHACHHANG k ON k.MaKH = d.MaKH
                INNER JOIN dbo.TAIKHOAN t ON t.MaTaiKhoan = k.MaTaiKhoan
                WHERE d.MaVoucher = @code
                  AND (t.TenDangNhap = @username OR t.Email = @username)",
                new SqlParameter("@code", code), new SqlParameter("@username", username)).Single() > 0;
        }

        private static bool IsStudentEmail(QLHANGHOA_PHUKIEN_WEBEntities db, string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            var email = db.Database.SqlQuery<string>(@"
                SELECT TOP 1 Email FROM dbo.TAIKHOAN
                WHERE TenDangNhap = @username OR Email = @username",
                new SqlParameter("@username", username)).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(email)) return false;

            var normalized = email.Trim().ToLowerInvariant();
            return normalized.EndsWith(".edu.vn")
                || normalized.Contains("student")
                || normalized.Contains("sinhvien")
                || normalized.Contains("@sv.");
        }

        private static SqlParameter[] Parameters(VoucherRecord voucher, bool includeCode)
        {
            var parameters = new List<SqlParameter>();
            if (includeCode)
                parameters.Add(new SqlParameter("@code", NormalizeCode(voucher.MaVoucher)));
            parameters.Add(new SqlParameter("@name", voucher.TenVoucher ?? string.Empty));
            parameters.Add(new SqlParameter("@type", voucher.LoaiVoucher));
            parameters.Add(new SqlParameter("@kind", voucher.KieuGiam));
            parameters.Add(new SqlParameter("@value", voucher.GiaTriGiam));
            parameters.Add(new SqlParameter("@maxDiscount", (object)voucher.GiamToiDa ?? DBNull.Value));
            parameters.Add(new SqlParameter("@minimum", voucher.DonToiThieu));
            parameters.Add(new SqlParameter("@maxUses", (object)voucher.SoLuotToiDa ?? DBNull.Value));
            parameters.Add(new SqlParameter("@onePerCustomer", voucher.MoiKhachMotLan));
            parameters.Add(new SqlParameter("@studentOnly", voucher.YeuCauHSSV));
            parameters.Add(new SqlParameter("@fromDate", voucher.TuNgay));
            parameters.Add(new SqlParameter("@toDate", voucher.DenNgay));
            parameters.Add(new SqlParameter("@active", voucher.TrangThai));
            parameters.Add(new SqlParameter("@note", (object)voucher.GhiChu ?? DBNull.Value));
            return parameters.ToArray();
        }
    }
}
