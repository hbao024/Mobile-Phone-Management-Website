using System;
using System.Linq;
using System.Web.Mvc;
using QuanLiDienThoaiDD.Areas.Admin.ViewModels;
using QuanLiDienThoaiDD.Models;
using QuanLiDienThoaiDD.Services;

namespace QuanLiDienThoaiDD.Areas.Admin.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class VouchersController : Controller
    {
        private readonly QLHANGHOA_PHUKIEN_WEBEntities db = new QLHANGHOA_PHUKIEN_WEBEntities();

        public ActionResult Index()
        {
            return View(VoucherService.GetAll(db));
        }

        public ActionResult Create()
        {
            return View("Edit", new VoucherViewModel
            {
                LoaiVoucher = "LE_TET",
                KieuGiam = "PERCENT",
                GiaTriGiam = 10,
                DonToiThieu = 0,
                MoiKhachMotLan = true,
                TuNgay = DateTime.Today,
                DenNgay = DateTime.Today.AddDays(30),
                TrangThai = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VoucherViewModel model)
        {
            Normalize(model);
            ValidateModel(model, isCreate: true);
            if (ModelState.IsValid)
            {
                try
                {
                    VoucherService.Create(db, ToRecord(model));
                    TempData["SuccessMessage"] = "Đã tạo voucher.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", GetSaveError(ex));
                }
            }
            return View("Edit", model);
        }

        public ActionResult Edit(string id)
        {
            var voucher = VoucherService.GetByCode(db, id);
            if (voucher == null) return HttpNotFound("Không tìm thấy voucher.");
            ViewBag.OriginalCode = voucher.MaVoucher;
            return View(ToViewModel(voucher));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string id, VoucherViewModel model)
        {
            Normalize(model);
            ValidateModel(model, isCreate: false);
            ViewBag.OriginalCode = VoucherService.NormalizeCode(id);
            if (ModelState.IsValid)
            {
                try
                {
                    VoucherService.Update(db, id, ToRecord(model));
                    TempData["SuccessMessage"] = "Đã cập nhật voucher.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", GetSaveError(ex));
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Toggle(string id)
        {
            var voucher = VoucherService.GetByCode(db, id);
            if (voucher == null) return HttpNotFound();
            VoucherService.SetStatus(db, voucher.MaVoucher, !voucher.TrangThai);
            TempData["SuccessMessage"] = voucher.TrangThai ? "Đã tạm ngưng voucher." : "Đã kích hoạt voucher.";
            return RedirectToAction("Index");
        }

        private void ValidateModel(VoucherViewModel model, bool isCreate)
        {
            if (string.IsNullOrWhiteSpace(model.MaVoucher)) return;
            if (isCreate && VoucherService.Exists(db, model.MaVoucher))
                ModelState.AddModelError("MaVoucher", "Mã voucher đã tồn tại.");
            if (!new[] { "HSSV", "LE_TET", "THUONG" }.Contains(model.LoaiVoucher))
                ModelState.AddModelError("LoaiVoucher", "Loại voucher không hợp lệ.");
            if (!new[] { "PERCENT", "FIXED" }.Contains(model.KieuGiam))
                ModelState.AddModelError("KieuGiam", "Kiểu giảm không hợp lệ.");
            if (model.KieuGiam == "PERCENT" && model.GiaTriGiam > 100)
                ModelState.AddModelError("GiaTriGiam", "Giảm theo phần trăm không được vượt quá 100%.");
            if (model.DenNgay <= model.TuNgay)
                ModelState.AddModelError("DenNgay", "Đến ngày phải sau từ ngày.");
            if (model.LoaiVoucher == "HSSV") model.YeuCauHSSV = true;
        }

        private static void Normalize(VoucherViewModel model)
        {
            model.MaVoucher = VoucherService.NormalizeCode(model.MaVoucher);
            model.TenVoucher = string.IsNullOrWhiteSpace(model.TenVoucher) ? null : model.TenVoucher.Trim();
            model.LoaiVoucher = string.IsNullOrWhiteSpace(model.LoaiVoucher) ? null : model.LoaiVoucher.Trim().ToUpperInvariant();
            model.KieuGiam = string.IsNullOrWhiteSpace(model.KieuGiam) ? null : model.KieuGiam.Trim().ToUpperInvariant();
            model.GhiChu = string.IsNullOrWhiteSpace(model.GhiChu) ? null : model.GhiChu.Trim();
        }

        private static VoucherRecord ToRecord(VoucherViewModel model)
        {
            return new VoucherRecord
            {
                MaVoucher = model.MaVoucher,
                TenVoucher = model.TenVoucher,
                LoaiVoucher = model.LoaiVoucher,
                KieuGiam = model.KieuGiam,
                GiaTriGiam = model.GiaTriGiam,
                GiamToiDa = model.GiamToiDa,
                DonToiThieu = model.DonToiThieu,
                SoLuotToiDa = model.SoLuotToiDa,
                MoiKhachMotLan = model.MoiKhachMotLan,
                YeuCauHSSV = model.YeuCauHSSV,
                TuNgay = model.TuNgay,
                DenNgay = model.DenNgay,
                TrangThai = model.TrangThai,
                GhiChu = model.GhiChu
            };
        }

        private static VoucherViewModel ToViewModel(VoucherRecord voucher)
        {
            return new VoucherViewModel
            {
                MaVoucher = voucher.MaVoucher,
                TenVoucher = voucher.TenVoucher,
                LoaiVoucher = voucher.LoaiVoucher,
                KieuGiam = voucher.KieuGiam,
                GiaTriGiam = voucher.GiaTriGiam,
                GiamToiDa = voucher.GiamToiDa,
                DonToiThieu = voucher.DonToiThieu,
                SoLuotToiDa = voucher.SoLuotToiDa,
                MoiKhachMotLan = voucher.MoiKhachMotLan,
                YeuCauHSSV = voucher.YeuCauHSSV,
                TuNgay = voucher.TuNgay,
                DenNgay = voucher.DenNgay,
                TrangThai = voucher.TrangThai,
                GhiChu = voucher.GhiChu
            };
        }

        private static string GetSaveError(Exception ex)
        {
            var message = ex.GetBaseException().Message;
            return message.IndexOf("VOUCHER", StringComparison.OrdinalIgnoreCase) >= 0
                ? "Chưa có bảng voucher trong cơ sở dữ liệu. Hãy chạy file QL_HANGHOA_PHUKIEN_WEB_UPDATE_VOUCHERS.sql trước."
                : "Không thể lưu voucher. Vui lòng kiểm tra dữ liệu và thử lại.";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
