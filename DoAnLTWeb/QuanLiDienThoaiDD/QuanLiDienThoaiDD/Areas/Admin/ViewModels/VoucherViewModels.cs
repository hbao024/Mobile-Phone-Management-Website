using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLiDienThoaiDD.Areas.Admin.ViewModels
{
    public class VoucherViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mã voucher.")]
        [StringLength(40, ErrorMessage = "Mã voucher tối đa 40 ký tự.")]
        [Display(Name = "Mã voucher")]
        public string MaVoucher { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên voucher.")]
        [StringLength(120)]
        [Display(Name = "Tên chương trình")]
        public string TenVoucher { get; set; }

        [Required]
        [Display(Name = "Loại voucher")]
        public string LoaiVoucher { get; set; }

        [Required]
        [Display(Name = "Kiểu giảm")]
        public string KieuGiam { get; set; }

        [Range(0.01, 1000000000000, ErrorMessage = "Giá trị giảm phải lớn hơn 0.")]
        [Display(Name = "Giá trị giảm")]
        public decimal GiaTriGiam { get; set; }

        [Range(0, 1000000000000, ErrorMessage = "Giảm tối đa không hợp lệ.")]
        [Display(Name = "Giảm tối đa")]
        public decimal? GiamToiDa { get; set; }

        [Range(0, 1000000000000, ErrorMessage = "Đơn tối thiểu không hợp lệ.")]
        [Display(Name = "Đơn tối thiểu")]
        public decimal DonToiThieu { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượt phải lớn hơn 0.")]
        [Display(Name = "Số lượt tối đa")]
        public int? SoLuotToiDa { get; set; }

        [Display(Name = "Mỗi khách một lần")]
        public bool MoiKhachMotLan { get; set; }

        [Display(Name = "Yêu cầu HSSV")]
        public bool YeuCauHSSV { get; set; }

        [Required]
        [Display(Name = "Từ ngày")]
        [DataType(DataType.DateTime)]
        public DateTime TuNgay { get; set; }

        [Required]
        [Display(Name = "Đến ngày")]
        [DataType(DataType.DateTime)]
        public DateTime DenNgay { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool TrangThai { get; set; }

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }
    }
}
