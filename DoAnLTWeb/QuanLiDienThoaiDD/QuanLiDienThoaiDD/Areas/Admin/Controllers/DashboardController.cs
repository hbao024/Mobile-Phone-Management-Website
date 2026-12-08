using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using QuanLiDienThoaiDD.Areas.Admin.ViewModels;
using QuanLiDienThoaiDD.Models;

namespace QuanLiDienThoaiDD.Areas.Admin.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class DashboardController : Controller
    {
        public ActionResult Index(int days = 7)
        {
            days = days == 30 || days == 90 ? days : 7;

            using (var db = new QLHANGHOA_PHUKIEN_WEBEntities())
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);
                var chartStart = today.AddDays(-(days - 1));

                var chartOrders = db.DONHANGs
                    .Where(x => x.NgayDat >= chartStart
                        && x.NgayDat < tomorrow
                        && x.TrangThaiDonHang != "DA_HUY")
                    .Select(x => new
                    {
                        x.NgayDat,
                        x.TongTien
                    })
                    .ToList();

                var revenueChart = Enumerable.Range(0, days)
                    .Select(offset => chartStart.AddDays(offset))
                    .Select(date => new RevenueChartPointViewModel
                    {
                        Date = date,
                        Label = date.ToString("dd/MM"),
                        Revenue = chartOrders
                            .Where(x => x.NgayDat.Date == date)
                            .Sum(x => x.TongTien),
                        Orders = chartOrders.Count(x => x.NgayDat.Date == date)
                    })
                    .ToList();

                var chartMaxRevenue = revenueChart.Any() ? revenueChart.Max(x => x.Revenue) : 0m;
                foreach (var point in revenueChart)
                {
                    point.BarHeightPercent = chartMaxRevenue > 0m
                        ? Math.Max(6, (int)Math.Round(point.Revenue * 100m / chartMaxRevenue))
                        : 0;
                }

                var topSellingProducts = db.CHITIETDONHANGs
                    .Where(x => x.DONHANG.NgayDat >= chartStart
                        && x.DONHANG.NgayDat < tomorrow
                        && x.DONHANG.TrangThaiDonHang != "DA_HUY")
                    .Select(x => new
                    {
                        x.TenSanPham,
                        x.MaBienSanPham,
                        x.SoLuong,
                        x.DonGia,
                        x.GiamGia,
                        x.ThanhTien
                    })
                    .ToList()
                    .GroupBy(x => new { x.TenSanPham, x.MaBienSanPham })
                    .Select(group => new TopSellingProductViewModel
                    {
                        ProductName = group.Key.TenSanPham,
                        VariantCode = group.Key.MaBienSanPham,
                        QuantitySold = group.Sum(x => x.SoLuong),
                        Revenue = group.Sum(x => x.ThanhTien ?? (x.DonGia * x.SoLuong - x.GiamGia))
                    })
                    .OrderByDescending(x => x.QuantitySold)
                    .ThenByDescending(x => x.Revenue)
                    .Take(5)
                    .ToList();

                var model = new DashboardViewModel
                {
                    TotalProducts = db.SANPHAMs.Count(x => x.TrangThai),
                    TotalCustomers = db.KHACHHANGs.Count(x => x.TrangThai),
                    PendingOrders = db.DONHANGs.Count(x => x.TrangThaiDonHang == "CHO_XAC_NHAN"),
                    TodayOrders = db.DONHANGs.Count(x => x.NgayDat >= today && x.NgayDat < tomorrow),
                    TodayRevenue = db.DONHANGs
                        .Where(x => x.NgayDat >= today && x.NgayDat < tomorrow
                            && x.TrangThaiDonHang != "DA_HUY")
                        .Select(x => (decimal?)x.TongTien)
                        .Sum() ?? 0m,
                    RevenueDays = days,
                    ChartMaxRevenue = chartMaxRevenue,
                    ChartTotalRevenue = revenueChart.Sum(x => x.Revenue),
                    RevenueChart = revenueChart,
                    TopSellingProducts = topSellingProducts,
                    LowStockItems = db.TONKHOes
                        .Where(x => x.SoLuongTon <= 5 && x.BIENSANPHAM.TrangThai && x.BIENSANPHAM.SANPHAM.TrangThai)
                        .OrderBy(x => x.SoLuongTon)
                        .ThenBy(x => x.BIENSANPHAM.SANPHAM.TenSanPham)
                        .Take(8)
                        .Select(x => new LowStockItemViewModel
                        {
                            VariantId = x.MaBienSanPham,
                            ProductName = x.BIENSANPHAM.SANPHAM.TenSanPham,
                            Sku = x.BIENSANPHAM.SKU,
                            Stock = x.SoLuongTon,
                            ImageUrl = x.BIENSANPHAM.HinhAnhUrl
                        })
                        .ToList(),
                    RecentOrders = db.DONHANGs
                        .Include(x => x.KHACHHANG)
                        .OrderByDescending(x => x.NgayDat)
                        .Take(8)
                        .Select(x => new RecentOrderViewModel
                        {
                            OrderId = x.MaDonHang,
                            CustomerName = x.KHACHHANG == null ? x.TenNguoiNhan : x.KHACHHANG.TenKH,
                            Status = x.TrangThaiDonHang,
                            Total = x.TongTien,
                            CreatedAt = x.NgayDat
                        })
                        .ToList()
                };

                return View(model);
            }
        }
    }
}
