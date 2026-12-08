using QuanLiDienThoaiDD.Models;
using QuanLiDienThoaiDD.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using QuanLiDienThoaiDD.ViewModels;

namespace QuanLiDienThoaiDD.Controllers
{
    public class LichSuMuaHangController : Controller
    {
        QLHANGHOA_PHUKIEN_WEBEntities data = new QLHANGHOA_PHUKIEN_WEBEntities();

        [Authorize]
        public ActionResult LichSu()
        {
            string tenDangNhap = User.Identity.Name;
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || k.TAIKHOAN.Email == tenDangNhap);
            NHANVIEN nv = data.NHANVIENs.FirstOrDefault(n => n.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || n.TAIKHOAN.Email == tenDangNhap);
            if (kh == null && nv == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Chỉ đưa mã dạng primitive vào biểu thức LINQ để Entity Framework
            // có thể dịch truy vấn sang SQL, không đưa cả entity KHACHHANG/NHANVIEN vào.
            string maKh = kh == null ? null : kh.MaKH;
            string maNv = nv == null ? null : nv.MaNV;
            IQueryable<DONHANG> query = data.DONHANGs;
            query = kh != null
                ? query.Where(d => d.MaKH == maKh)
                : query.Where(d => d.MaNVXuLy == maNv);

            List<DONHANG> ds = query
                .OrderByDescending(d => d.NgayDat)
                .ToList();

            return View(ds);
        }

        [Authorize]
        public ActionResult ChiTiet(string ma)
        {
            string tenDangNhap = User.Identity.Name;
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || k.TAIKHOAN.Email == tenDangNhap);
            NHANVIEN nv = data.NHANVIENs.FirstOrDefault(n => n.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || n.TAIKHOAN.Email == tenDangNhap);
            if (kh == null && nv == null)
            {
                return RedirectToAction("Login", "Account");
            }

            string maKh = kh == null ? null : kh.MaKH;
            string maNv = nv == null ? null : nv.MaNV;
            IQueryable<DONHANG> query = data.DONHANGs
                .Include(d => d.CHITIETDONHANGs)
                .Where(d => d.MaDonHang == ma);
            query = kh != null
                ? query.Where(d => d.MaKH == maKh)
                : query.Where(d => d.MaNVXuLy == maNv);

            DONHANG dh = query.FirstOrDefault();
            if (dh == null)
            {
                return HttpNotFound();
            }

            ViewBag.ConHuy = dh.TrangThaiDonHang == "CHO_XAC_NHAN"
                             && (DateTime.Now - dh.NgayDat).TotalMinutes <= 30;
            ViewBag.DanhGiaTheoBienThe = kh == null
                ? new Dictionary<string, DANHGIA>()
                : data.DANHGIAs
                    .Where(x => x.MaDonHang == dh.MaDonHang && x.MaKH == kh.MaKH)
                    .ToDictionary(x => x.MaBienSanPham, x => x);
            ViewBag.CoTheDanhGia = kh != null;

            return View(dh);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult DanhGia(ReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Loi"] = "Vui lòng chọn số sao từ 1 đến 5 và kiểm tra nội dung đánh giá.";
                return RedirectToAction("ChiTiet", new { ma = model.MaDonHang });
            }

            string tenDangNhap = User.Identity.Name;
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || k.TAIKHOAN.Email == tenDangNhap);
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var order = data.DONHANGs
                .Include(d => d.CHITIETDONHANGs)
                .FirstOrDefault(d => d.MaDonHang == model.MaDonHang && d.MaKH == kh.MaKH);
            if (order == null || order.TrangThaiDonHang != "DA_GIAO")
            {
                TempData["Loi"] = "Chỉ có thể đánh giá sản phẩm trong đơn đã giao thành công.";
                return RedirectToAction("ChiTiet", new { ma = model.MaDonHang });
            }

            if (!order.CHITIETDONHANGs.Any(x => x.MaBienSanPham == model.MaBienSanPham))
            {
                TempData["Loi"] = "Sản phẩm không thuộc đơn hàng này.";
                return RedirectToAction("ChiTiet", new { ma = model.MaDonHang });
            }

            var review = data.DANHGIAs.FirstOrDefault(x => x.MaDonHang == order.MaDonHang
                && x.MaKH == kh.MaKH
                && x.MaBienSanPham == model.MaBienSanPham);
            if (review == null)
            {
                data.DANHGIAs.Add(new DANHGIA
                {
                    MaDonHang = order.MaDonHang,
                    MaKH = kh.MaKH,
                    MaBienSanPham = model.MaBienSanPham,
                    SoSao = (byte)model.SoSao,
                    NoiDung = string.IsNullOrWhiteSpace(model.NoiDung) ? null : model.NoiDung.Trim(),
                    NgayDanhGia = DateTime.Now,
                    TrangThai = true
                });
            }
            else
            {
                review.SoSao = (byte)model.SoSao;
                review.NoiDung = string.IsNullOrWhiteSpace(model.NoiDung) ? null : model.NoiDung.Trim();
                review.NgayDanhGia = DateTime.Now;
                review.TrangThai = true;
            }

            data.SaveChanges();
            TempData["ThongBao"] = "Đã lưu đánh giá sản phẩm.";
            return RedirectToAction("ChiTiet", new { ma = model.MaDonHang });
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Huy(string ma, string lyDo)
        {
            string tenDangNhap = User.Identity.Name;
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.TAIKHOAN.TenDangNhap == tenDangNhap
                                                            || k.TAIKHOAN.Email == tenDangNhap);
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            DONHANG dh = data.DONHANGs
                .Include(d => d.CHITIETDONHANGs)
                .FirstOrDefault(d => d.MaDonHang == ma && d.MaKH == kh.MaKH);
            if (dh == null)
            {
                return HttpNotFound();
            }

            if (dh.TrangThaiDonHang != "CHO_XAC_NHAN")
            {
                TempData["Loi"] = "Đơn hàng đã được xử lý, không thể hủy.";
                return RedirectToAction("ChiTiet", new { ma = ma });
            }

            if ((DateTime.Now - dh.NgayDat).TotalMinutes > 30)
            {
                TempData["Loi"] = "Đã quá 30 phút kể từ khi đặt hàng, không thể hủy.";
                return RedirectToAction("ChiTiet", new { ma = ma });
            }

            try
            {
                using (var tx = data.Database.BeginTransaction())
                {
                    dh.TrangThaiDonHang = "DA_HUY";
                    dh.LyDoHuy = string.IsNullOrWhiteSpace(lyDo) ? "Khách hàng hủy đơn" : lyDo.Trim();
                    dh.NgayCapNhat = DateTime.Now;
                    data.SaveChanges();

                    foreach (var item in dh.CHITIETDONHANGs)
                    {
                        StockReservationService.Release(
                            tx.UnderlyingTransaction,
                            dh.MaDonHang,
                            item.MaBienSanPham,
                            item.SoLuong);
                    }

                    tx.Commit();
                }
            }
            catch (Exception)
            {
                TempData["Loi"] = "Không thể hủy đơn lúc này. Vui lòng thử lại hoặc liên hệ cửa hàng.";
                return RedirectToAction("ChiTiet", new { ma = ma });
            }

            TempData["ThongBao"] = "Đã hủy đơn hàng " + ma + ".";
            return RedirectToAction("ChiTiet", new { ma = ma });
        }
    }
}
