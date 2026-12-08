/* Cập nhật sản phẩm và phụ kiện mới cho database đang có dữ liệu.
   Script an toàn: không xóa database, không xóa sản phẩm cũ và có thể chạy lại. */
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRAN;

    IF NOT EXISTS (SELECT 1 FROM dbo.THUONGHIEU WHERE MaThuongHieu = 'TH06')
        INSERT dbo.THUONGHIEU (MaThuongHieu, TenThuongHieu, MoTa)
        VALUES ('TH06', N'MobileHub', N'Phụ kiện phổ thông MobileHub');

    IF NOT EXISTS (SELECT 1 FROM dbo.NHACUNGCAP WHERE MaNCC = 'NCC06')
        INSERT dbo.NHACUNGCAP (MaNCC, TenNCC, DiaChi, DienThoai, Email)
        VALUES ('NCC06', N'Kho phụ kiện MobileHub', N'TP. Hồ Chí Minh', '0911223355', 'phukien@mobilehub.local');

    INSERT dbo.SANPHAM (MaSanPham, TenSanPham, MaLoai, MaThuongHieu, MaNCCMacDinh, MoTa, BaoHanhThang)
    SELECT s.MaSanPham, s.TenSanPham, s.MaLoai, s.MaThuongHieu, s.MaNCCMacDinh, s.MoTa, s.BaoHanhThang
    FROM (VALUES
        ('SP006', N'iPhone 15 Pro', 'DT01', 'TH01', 'NCC01', N'iPhone 15 Pro cao cấp.', 12),
        ('SP007', N'iPhone 16', 'DT01', 'TH01', 'NCC01', N'iPhone 16 chính hãng.', 12),
        ('SP008', N'OPPO Find X9', 'DT01', 'TH04', 'NCC04', N'Smartphone OPPO Find X9.', 12),
        ('SP009', N'OPPO Reno 12', 'DT01', 'TH04', 'NCC04', N'Smartphone OPPO Reno 12.', 12),
        ('SP010', N'Xiaomi Redmi Note 13 Pro', 'DT01', 'TH03', 'NCC03', N'Điện thoại Xiaomi Redmi Note 13 Pro.', 12),
        ('SP011', N'Samsung Galaxy A55', 'DT01', 'TH02', 'NCC02', N'Smartphone Samsung Galaxy A55.', 12),
        ('SP012', N'Samsung Galaxy Z Flip', 'DT01', 'TH02', 'NCC02', N'Điện thoại gập Samsung Galaxy Z Flip.', 12),
        ('SP013', N'Xiaomi 14', 'DT01', 'TH03', 'NCC03', N'Flagship Xiaomi 14.', 12),
        ('SP014', N'Cáp USB Anker', 'PK01', 'TH05', 'NCC05', N'Cáp USB Anker.', 6),
        ('SP015', N'Kính cường lực', 'PK01', 'TH06', 'NCC06', N'Kính cường lực bảo vệ màn hình.', 3),
        ('SP016', N'Củ sạc nhanh Anker 20W', 'PK01', 'TH05', 'NCC05', N'Củ sạc nhanh Anker 20W.', 6),
        ('SP017', N'Giá đỡ điện thoại', 'PK01', 'TH06', 'NCC06', N'Giá đỡ điện thoại để bàn.', 3),
        ('SP018', N'Ốp lưng điện thoại', 'PK01', 'TH06', 'NCC06', N'Ốp lưng điện thoại.', 3),
        ('SP019', N'Pin dự phòng Anker', 'PK01', 'TH05', 'NCC05', N'Pin dự phòng Anker.', 6),
        ('SP020', N'Sạc không dây', 'PK01', 'TH06', 'NCC06', N'Đế sạc không dây.', 6),
        ('SP021', N'Tai nghe Bluetooth', 'PK01', 'TH06', 'NCC06', N'Tai nghe Bluetooth không dây.', 6)
    ) s(MaSanPham, TenSanPham, MaLoai, MaThuongHieu, MaNCCMacDinh, MoTa, BaoHanhThang)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SANPHAM p WHERE p.MaSanPham = s.MaSanPham);

    INSERT dbo.BIENSANPHAM
        (MaBienSanPham, MaSanPham, SKU, MauSac, RAMGB, BoNhoGB, GiaNhap, GiaBan, HinhAnhUrl)
    SELECT v.MaBienSanPham, v.MaSanPham, v.SKU, v.MauSac, v.RAMGB, v.BoNhoGB,
           v.GiaNhap, v.GiaBan, v.HinhAnhUrl
    FROM (VALUES
        ('SP001-128-GRY', 'SP001', 'IPH15-128-GRY', N'Titan', 6, 128, 18500000, 21490000, N'/Content/images/Thietbi/iphone15.jpg'),
        ('SP002-256-GRY', 'SP002', 'SGS24-256-GRY', N'Xám', 8, 256, 15500000, 17990000, N'/Content/images/Thietbi/samsungs24.jpg'),
        ('SP006-256-BLK', 'SP006', 'IPH15P-256-BLK', N'Đen', 8, 256, 25000000, 29990000, N'/Content/images/Thietbi/iphone15-pro.jpg'),
        ('SP007-128-BLK', 'SP007', 'IPH16-128-BLK', N'Đen', 8, 128, 20000000, 23990000, N'/Content/images/Thietbi/iphone16.jpg'),
        ('SP008-256-BLK', 'SP008', 'OPFINDX9-256-BLK', N'Đen', 12, 256, 17000000, 19990000, N'/Content/images/Thietbi/oppofindx9.jpg'),
        ('SP009-256-GRN', 'SP009', 'OPRENO12-256-GRN', N'Xanh', 12, 256, 9000000, 11990000, N'/Content/images/Thietbi/opporeno12.jpg'),
        ('SP010-256-BLU', 'SP010', 'RN13P-256-BLU', N'Xanh', 8, 256, 7500000, 8990000, N'/Content/images/Thietbi/redminite13-pro.jpg'),
        ('SP011-256-BLK', 'SP011', 'SGA55-256-BLK', N'Đen', 8, 256, 8000000, 9490000, N'/Content/images/Thietbi/samsunga55.jpg'),
        ('SP012-256-BLK', 'SP012', 'SGZFLIP-256-BLK', N'Đen', 12, 256, 18000000, 21990000, N'/Content/images/Thietbi/samsungzflit.jpg'),
        ('SP013-256-BLU', 'SP013', 'XM14-256-BLU', N'Xanh', 12, 256, 16000000, 18990000, N'/Content/images/Thietbi/xiaomi14.jpg'),
        ('SP014-100-BLK', 'SP014', 'CABLE-ANK-USB', N'Đen', NULL, NULL, 100000, 199000, N'/Content/images/Phukien/capusbanker.jpg'),
        ('SP015-GLASS', 'SP015', 'GLASS-PHONE', N'Trong suốt', NULL, NULL, 20000, 99000, N'/Content/images/Phukien/cuongluc.jpg'),
        ('SP016-20W-WHT', 'SP016', 'CHARGER-ANK-20W', N'Trắng', NULL, NULL, 250000, 390000, N'/Content/images/Phukien/cusacnhanhanker20w.jpg'),
        ('SP017-STAND', 'SP017', 'STAND-PHONE', N'Đen', NULL, NULL, 100000, 199000, N'/Content/images/Phukien/giadodienthoai.jpg'),
        ('SP018-CASE', 'SP018', 'CASE-PHONE', N'Đen', NULL, NULL, 50000, 149000, N'/Content/images/Phukien/oplung.jpg'),
        ('SP019-10K-BLK', 'SP019', 'POWER-ANK-10K', N'Đen', NULL, NULL, 500000, 799000, N'/Content/images/Phukien/pinduphonganker.jpg'),
        ('SP020-15W-WHT', 'SP020', 'WIRELESS-15W', N'Trắng', NULL, NULL, 400000, 699000, N'/Content/images/Phukien/sackhongday.jpg'),
        ('SP021-BT-BLK', 'SP021', 'EARPHONE-BT', N'Đen', NULL, NULL, 350000, 599000, N'/Content/images/Phukien/tainghe.jpg')
    ) v(MaBienSanPham, MaSanPham, SKU, MauSac, RAMGB, BoNhoGB, GiaNhap, GiaBan, HinhAnhUrl)
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.BIENSANPHAM x
        WHERE x.MaBienSanPham = v.MaBienSanPham OR x.SKU = v.SKU
    );

    INSERT dbo.TONKHO (MaBienSanPham, SoLuongTon)
    SELECT t.MaBienSanPham, t.SoLuongTon
    FROM (VALUES
        ('SP001-128-GRY', 4), ('SP002-256-GRY', 5), ('SP006-256-BLK', 3),
        ('SP007-128-BLK', 4), ('SP008-256-BLK', 3), ('SP009-256-GRN', 5),
        ('SP010-256-BLU', 6), ('SP011-256-BLK', 5), ('SP012-256-BLK', 2),
        ('SP013-256-BLU', 4), ('SP014-100-BLK', 30), ('SP015-GLASS', 50),
        ('SP016-20W-WHT', 20), ('SP017-STAND', 15), ('SP018-CASE', 20),
        ('SP019-10K-BLK', 10), ('SP020-15W-WHT', 10), ('SP021-BT-BLK', 15)
    ) t(MaBienSanPham, SoLuongTon)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.TONKHO k WHERE k.MaBienSanPham = t.MaBienSanPham);

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;

SELECT p.MaSanPham, p.TenSanPham, l.TenLoai, v.HinhAnhUrl, k.SoLuongTon
FROM dbo.SANPHAM p
JOIN dbo.LOAISANPHAM l ON l.MaLoai = p.MaLoai
JOIN dbo.BIENSANPHAM v ON v.MaSanPham = p.MaSanPham
LEFT JOIN dbo.TONKHO k ON k.MaBienSanPham = v.MaBienSanPham
WHERE p.MaSanPham BETWEEN 'SP006' AND 'SP021'
ORDER BY p.MaSanPham;
