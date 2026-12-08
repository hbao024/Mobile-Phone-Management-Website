using System.ComponentModel.DataAnnotations;

namespace QuanLiDienThoaiDD.ViewModels
{
    public class ReviewViewModel
    {
        [Required]
        public string MaDonHang { get; set; }

        [Required]
        public string MaBienSanPham { get; set; }

        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5.")]
        public int SoSao { get; set; }

        [StringLength(1000, ErrorMessage = "Nội dung đánh giá tối đa 1000 ký tự.")]
        public string NoiDung { get; set; }
    }
}
