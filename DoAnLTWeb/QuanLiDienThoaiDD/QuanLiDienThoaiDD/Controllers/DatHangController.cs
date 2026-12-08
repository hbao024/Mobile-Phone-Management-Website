using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using QuanLiDienThoaiDD.Models;
using QuanLiDienThoaiDD.Services;
using System.Data.SqlClient;

namespace QuanLiDienThoaiDD.Controllers
{
    public class DatHangController : Controller
    {
        QLHANGHOA_PHUKIEN_WEBEntities data = new QLHANGHOA_PHUKIEN_WEBEntities();

        [Authorize]
        public ActionResult ThanhToan()
        {
            GioHangTam gh = (GioHangTam)Session["gh"];
            if (gh == null || gh.SoMatHang() == 0)
            {
                return RedirectToAction("XemGioHang", "GioHang");
            }
            SetupVoucherPreview(gh);
            return View(gh);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult ApDungVoucher(string maVoucher)
        {
            var gh = (GioHangTam)Session["gh"];
            if (gh == null || gh.SoMatHang() == 0)
                return RedirectToAction("XemGioHang", "GioHang");

            var result = VoucherService.Validate(data, maVoucher, GetCurrentSubtotal(gh), User.Identity.Name);
            if (!result.IsValid)
            {
                Session.Remove("VoucherCode");
                TempData["VoucherError"] = result.Message;
            }
            else
            {
                Session["VoucherCode"] = result.Voucher.MaVoucher;
                TempData["VoucherSuccess"] = result.Message;
            }
            return RedirectToAction("ThanhToan");
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult BoVoucher()
        {
            Session.Remove("VoucherCode");
            return RedirectToAction("ThanhToan");
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult DatHang(FormCollection f)
        {
            GioHangTam gh = (GioHangTam)Session["gh"];
            if (gh == null || gh.SoMatHang() == 0)
            {
                return RedirectToAction("XemGioHang", "GioHang");
            }

            string ten = (f["txtTen"] ?? string.Empty).Trim();
            string sdt = (f["txtSDT"] ?? string.Empty).Trim();
            string diaChi = (f["txtDiaChi"] ?? string.Empty).Trim();

            if (ten == "" || sdt == "" || diaChi == "")
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ thông tin.";
                SetupVoucherPreview(gh);
                return View("ThanhToan", gh);
            }
            if (sdt.Length != 10 || sdt[0] != '0' || !sdt.All(char.IsDigit))
            {
                ViewBag.Loi = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.";
                SetupVoucherPreview(gh);
                return View("ThanhToan", gh);
            }

            string tenDangNhap = User.Identity.Name;
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || k.TAIKHOAN.Email == tenDangNhap);
            NHANVIEN nv = data.NHANVIENs.FirstOrDefault(n => n.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || n.TAIKHOAN.Email == tenDangNhap);
            if (kh == null && nv == null)
            {
                return RedirectToAction("Login", "Account");
            }

            DONHANG dh;
            try
            {
                using (var transaction = data.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var freshLines = LoadFreshCartLines(gh);
                    if (freshLines == null || freshLines.Count == 0)
                    {
                        transaction.Rollback();
                        ViewBag.Loi = "Một sản phẩm trong giỏ không còn kinh doanh. Vui lòng kiểm tra lại giỏ hàng.";
                        SetupVoucherPreview(gh);
                        return View("ThanhToan", gh);
                    }

                    var subtotal = freshLines.Sum(x => x.UnitPrice * x.Quantity);
                    var voucherCode = VoucherService.NormalizeCode(Session["VoucherCode"] as string);
                    var voucherResult = string.IsNullOrWhiteSpace(voucherCode)
                        ? new VoucherApplyResult { IsValid = true, Discount = 0m }
                        : VoucherService.Validate(data, voucherCode, subtotal, User.Identity.Name);
                    if (!voucherResult.IsValid)
                    {
                        transaction.Rollback();
                        Session.Remove("VoucherCode");
                        ViewBag.Loi = voucherResult.Message;
                        SetupVoucherPreview(gh);
                        return View("ThanhToan", gh);
                    }

                    if (voucherResult.Voucher != null && !VoucherService.TryConsume(data, voucherResult.Voucher.MaVoucher))
                    {
                        transaction.Rollback();
                        Session.Remove("VoucherCode");
                        ViewBag.Loi = "Voucher vừa hết lượt sử dụng. Vui lòng chọn mã khác.";
                        SetupVoucherPreview(gh);
                        return View("ThanhToan", gh);
                    }

                    dh = new DONHANG();
                    dh.MaDonHang = DocumentNumberService.NextOrderId(data);
                    dh.MaKH = kh == null ? null : kh.MaKH;
                    dh.MaNVXuLy = nv == null ? null : nv.MaNV;
                    dh.NgayDat = DateTime.Now;
                    dh.NgayCapNhat = DateTime.Now;
                    dh.TrangThaiDonHang = "CHO_XAC_NHAN";
                    dh.PhuongThucThanhToan = "COD";
                    dh.TrangThaiThanhToan = "CHUA_THANH_TOAN";
                    dh.TenNguoiNhan = ten;
                    dh.SoDienThoaiNhan = sdt;
                    dh.DiaChiGiaoHang = diaChi;
                    dh.GhiChu = (f["txtGhiChu"] ?? string.Empty).Trim();
                    dh.TamTinh = subtotal;
                    dh.PhiVanChuyen = 0;
                    dh.GiamGia = voucherResult.Discount;
                    dh.TongTien = Math.Max(0m, dh.TamTinh + dh.PhiVanChuyen - dh.GiamGia);
                    data.DONHANGs.Add(dh);

                    foreach (var line in freshLines)
                    {
                        CHITIETDONHANG ct = new CHITIETDONHANG();
                        ct.MaDonHang = dh.MaDonHang;
                        ct.MaBienSanPham = line.VariantId;
                        ct.TenSanPham = line.ProductName;
                        ct.DonGia = line.UnitPrice;
                        ct.SoLuong = line.Quantity;
                        ct.GiamGia = 0;
                        data.CHITIETDONHANGs.Add(ct);
                    }

                    data.SaveChanges();
                    foreach (var line in freshLines)
                    {
                        StockReservationService.Reserve(
                            transaction.UnderlyingTransaction,
                            dh.MaDonHang,
                            line.VariantId,
                            line.Quantity);
                    }
                    if (voucherResult.Voucher != null)
                    {
                        data.Database.ExecuteSqlCommand(
                            "UPDATE dbo.DONHANG SET MaVoucher = @code WHERE MaDonHang = @orderCode",
                            new SqlParameter("@code", voucherResult.Voucher.MaVoucher),
                            new SqlParameter("@orderCode", dh.MaDonHang));
                    }
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Loi = ex.Message.IndexOf("giữ hàng", StringComparison.OrdinalIgnoreCase) >= 0
                    ? "Sản phẩm vừa hết tồn khả dụng. Vui lòng cập nhật lại giỏ hàng."
                    : "Không thể tạo đơn hàng lúc này. Vui lòng thử lại sau.";
                SetupVoucherPreview(gh);
                return View("ThanhToan", gh);
            }

            gh.XoaTatCa();
            Session["gh"] = gh;
            Session.Remove("VoucherCode");
            return RedirectToAction("ThanhCong", new { ma = dh.MaDonHang });
        }

        private void SetupVoucherPreview(GioHangTam gh)
        {
            var code = VoucherService.NormalizeCode(Session["VoucherCode"] as string);
            ViewBag.VoucherCode = code;
            ViewBag.VoucherDiscount = 0m;
            ViewBag.VoucherMessage = null;
            ViewBag.VoucherValid = false;
            if (string.IsNullOrWhiteSpace(code)) return;

            var result = VoucherService.Validate(data, code, GetCurrentSubtotal(gh), User.Identity.Name);
            ViewBag.VoucherDiscount = result.IsValid ? result.Discount : 0m;
            ViewBag.VoucherMessage = result.Message;
            ViewBag.VoucherValid = result.IsValid;
        }

        private decimal GetCurrentSubtotal(GioHangTam gh)
        {
            var lines = LoadFreshCartLines(gh);
            return lines == null ? 0m : lines.Sum(x => x.UnitPrice * x.Quantity);
        }

        private List<FreshCartLine> LoadFreshCartLines(GioHangTam gh)
        {
            var result = new List<FreshCartLine>();
            if (gh == null || gh.lst == null) return result;

            foreach (var group in gh.lst
                .Where(x => x != null)
                .GroupBy(x => x.MaBienSanPham, StringComparer.OrdinalIgnoreCase))
            {
                var quantity = group.Sum(x => x.SoLuong);
                var variant = data.BIENSANPHAMs
                    .Include(x => x.SANPHAM)
                    .FirstOrDefault(x => x.MaBienSanPham == group.Key);

                if (variant == null || !variant.TrangThai || variant.SANPHAM == null || !variant.SANPHAM.TrangThai || quantity <= 0)
                    return null;

                result.Add(new FreshCartLine
                {
                    VariantId = variant.MaBienSanPham,
                    ProductName = variant.SANPHAM.TenSanPham,
                    UnitPrice = variant.GiaBan,
                    Quantity = quantity
                });
            }

            return result;
        }

        private sealed class FreshCartLine
        {
            public string VariantId { get; set; }
            public string ProductName { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
        }

        [Authorize]
        public ActionResult ThanhCong(string ma)
        {
            DONHANG dh = FindOrderForCurrentUser(ma);
            if (dh == null) return HttpNotFound();

            ViewBag.MaDonHang = dh.MaDonHang;
            return View(dh);
        }

        [Authorize]
        public ActionResult HoaDon(string ma)
        {
            DONHANG dh = FindOrderForCurrentUser(ma);
            if (dh == null) return HttpNotFound();
            return View(dh);
        }

        private DONHANG FindOrderForCurrentUser(string ma)
        {
            if (string.IsNullOrWhiteSpace(ma)) return null;

            if (User.IsInRole("ADMIN"))
                return data.DONHANGs.FirstOrDefault(d => d.MaDonHang == ma);

            string tenDangNhap = User.Identity.Name;
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || k.TAIKHOAN.Email == tenDangNhap);
            if (kh != null)
                return data.DONHANGs.FirstOrDefault(d => d.MaDonHang == ma && d.MaKH == kh.MaKH);

            NHANVIEN nv = data.NHANVIENs.FirstOrDefault(n => n.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || n.TAIKHOAN.Email == tenDangNhap);
            return nv == null ? null : data.DONHANGs.FirstOrDefault(d => d.MaDonHang == ma && d.MaNVXuLy == nv.MaNV);
        }
    }
}
