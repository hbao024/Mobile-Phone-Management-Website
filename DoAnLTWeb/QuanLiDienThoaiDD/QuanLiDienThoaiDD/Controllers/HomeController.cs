using QuanLiDienThoaiDD.Models;
using QuanLiDienThoaiDD.ViewModels;
using QuanLiDienThoaiDD.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLiDienThoaiDD.Controllers
{
    public class HomeController : Controller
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

        public ActionResult About()
        {
            ViewBag.Message = "Giới thiệu";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Liên hệ";
            return View(new ContactViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Contact(ContactViewModel model)
        {
            ViewBag.Message = "Liên hệ";
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                ContactMessageService.Create(
                    data,
                    model.HoTen.Trim(),
                    model.Email.Trim().ToLowerInvariant(),
                    string.IsNullOrWhiteSpace(model.SoDienThoai) ? null : model.SoDienThoai.Trim(),
                    model.NoiDung.Trim());

                TempData["ContactSuccess"] = "Đã gửi thông tin liên hệ thành công. MobileHub sẽ phản hồi trong thời gian sớm nhất.";
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Chưa thể lưu thông tin liên hệ. Vui lòng thử lại sau.");
                return View(model);
            }

            return RedirectToAction("Contact");
        }
    }
}
