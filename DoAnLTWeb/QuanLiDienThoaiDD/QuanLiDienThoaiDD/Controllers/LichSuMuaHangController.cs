using QuanLiDienThoaiDD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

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
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<DONHANG> ds = data.DONHANGs
                .Where(d => d.MaKH == kh.MaKH)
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
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            DONHANG dh = data.DONHANGs.FirstOrDefault(d => d.MaDonHang == ma && d.MaKH == kh.MaKH);
            if (dh == null)
            {
                return HttpNotFound();
            }

            ViewBag.ConHuy = dh.TrangThaiDonHang == "CHO_XAC_NHAN"
                             && (DateTime.Now - dh.NgayDat).TotalMinutes <= 30;

            return View(dh);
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

            DONHANG dh = data.DONHANGs.FirstOrDefault(d => d.MaDonHang == ma && d.MaKH == kh.MaKH);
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

            dh.TrangThaiDonHang = "DA_HUY";
            dh.LyDoHuy = string.IsNullOrWhiteSpace(lyDo) ? "Khách hàng hủy đơn" : lyDo.Trim();
            dh.NgayCapNhat = DateTime.Now;
            data.SaveChanges();

            TempData["ThongBao"] = "Đã hủy đơn hàng " + ma + ".";
            return RedirectToAction("ChiTiet", new { ma = ma });
        }
    }
}