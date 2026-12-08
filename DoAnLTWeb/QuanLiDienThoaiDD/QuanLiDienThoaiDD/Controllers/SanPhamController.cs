using QuanLiDienThoaiDD.Models;
using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLiDienThoaiDD.Controllers
{
    public class SanPhamController : Controller
    {
        QLHANGHOA_PHUKIEN_WEBEntities data = new QLHANGHOA_PHUKIEN_WEBEntities();
        public ActionResult Index()
        {
            List<SANPHAM> ds = data.SANPHAMs
                .Where(s => s.TrangThai && s.BIENSANPHAMs.Any(b => b.TrangThai))
                .OrderBy(s => s.TenSanPham)
                .ToList();

            return View(ds);
        }

        public ActionResult XemChiTiet(string id)
        {
            SANPHAM sp = data.SANPHAMs.FirstOrDefault(s => s.MaSanPham == id
                && s.TrangThai && s.BIENSANPHAMs.Any(b => b.TrangThai));

            if (sp == null)
            {
                return HttpNotFound();
            }

            ViewBag.CungLoai = data.SANPHAMs
                .Where(s => s.MaLoai == sp.MaLoai && s.MaSanPham != sp.MaSanPham
                    && s.TrangThai && s.BIENSANPHAMs.Any(b => b.TrangThai))
                .ToList();

            var variantIds = sp.BIENSANPHAMs
                .Where(b => b.TrangThai)
                .Select(b => b.MaBienSanPham)
                .ToList();
            var reviews = data.DANHGIAs
                .Include(x => x.KHACHHANG)
                .Where(x => variantIds.Contains(x.MaBienSanPham) && x.TrangThai)
                .OrderByDescending(x => x.NgayDanhGia)
                .ToList();
            ViewBag.DanhGia = reviews;
            ViewBag.DiemDanhGia = reviews.Count == 0 ? 0m : reviews.Average(x => (decimal)x.SoSao);

            return View(sp);
        }

        public ActionResult TimKiem(string keyword)
        {
            if (keyword == null)
            {
                keyword = "";
            }

            List<SANPHAM> ds = data.SANPHAMs
                .Where(s => s.TenSanPham.Contains(keyword) && s.TrangThai
                    && s.BIENSANPHAMs.Any(b => b.TrangThai))
                .OrderBy(s => s.TenSanPham)
                .ToList();

            ViewBag.Keyword = keyword;
            return View(ds);
        }

        public ActionResult LocSanPham(string maLoai, decimal? giaTu, decimal? giaDen)
        {
            var ds = data.SANPHAMs.Where(s => s.TrangThai && s.BIENSANPHAMs.Any(b => b.TrangThai));

            if (!string.IsNullOrEmpty(maLoai))
            {
                ds = ds.Where(s => s.MaLoai == maLoai);
            }

            if (giaTu != null)
            {
                ds = ds.Where(s => s.BIENSANPHAMs.Where(b => b.TrangThai).Min(b => b.GiaBan) >= giaTu);
            }

            if (giaDen != null)
            {
                ds = ds.Where(s => s.BIENSANPHAMs.Where(b => b.TrangThai).Min(b => b.GiaBan) <= giaDen);
            }

            ViewBag.LoaiSanPham = data.LOAISANPHAMs.ToList();
            ViewBag.MaLoai = maLoai;
            ViewBag.GiaTu = giaTu;
            ViewBag.GiaDen = giaDen;

            return View(ds.OrderBy(s => s.TenSanPham).ToList());
        }
    }
}
