/*
   Migration: vouchers and order voucher snapshots
   Run this script once against QLHANGHOA_PHUKIEN_WEB before using the voucher UI.
*/
USE [QLHANGHOA_PHUKIEN_WEB];
GO

IF OBJECT_ID('dbo.VOUCHER', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VOUCHER
    (
        MaVoucher       varchar(40)      NOT NULL,
        TenVoucher      nvarchar(120)    NOT NULL,
        LoaiVoucher     varchar(20)      NOT NULL CONSTRAINT DF_VOUCHER_Loai DEFAULT ('LE_TET'),
        KieuGiam        varchar(10)      NOT NULL CONSTRAINT DF_VOUCHER_KieuGiam DEFAULT ('PERCENT'),
        GiaTriGiam      decimal(18,2)    NOT NULL,
        GiamToiDa       decimal(18,2)    NULL,
        DonToiThieu     decimal(18,2)    NOT NULL CONSTRAINT DF_VOUCHER_DonToiThieu DEFAULT (0),
        SoLuotToiDa     int              NULL,
        SoLuotDaDung    int              NOT NULL CONSTRAINT DF_VOUCHER_SoLuotDaDung DEFAULT (0),
        MoiKhachMotLan bit              NOT NULL CONSTRAINT DF_VOUCHER_MoiKhach DEFAULT (1),
        YeuCauHSSV      bit              NOT NULL CONSTRAINT DF_VOUCHER_YeuCauHSSV DEFAULT (0),
        TuNgay         datetime2(0)      NOT NULL,
        DenNgay        datetime2(0)      NOT NULL,
        TrangThai      bit              NOT NULL CONSTRAINT DF_VOUCHER_TrangThai DEFAULT (1),
        GhiChu         nvarchar(500)     NULL,
        CONSTRAINT PK_VOUCHER PRIMARY KEY (MaVoucher),
        CONSTRAINT CK_VOUCHER_Loai CHECK (LoaiVoucher IN ('HSSV', 'LE_TET', 'THUONG')),
        CONSTRAINT CK_VOUCHER_KieuGiam CHECK (KieuGiam IN ('PERCENT', 'FIXED')),
        CONSTRAINT CK_VOUCHER_GiaTri CHECK (GiaTriGiam > 0),
        CONSTRAINT CK_VOUCHER_GiamToiDa CHECK (GiamToiDa IS NULL OR GiamToiDa > 0),
        CONSTRAINT CK_VOUCHER_DonToiThieu CHECK (DonToiThieu >= 0),
        CONSTRAINT CK_VOUCHER_SoLuot CHECK (SoLuotToiDa IS NULL OR SoLuotToiDa > 0),
        CONSTRAINT CK_VOUCHER_DaDung CHECK (SoLuotDaDung >= 0),
        CONSTRAINT CK_VOUCHER_Ngay CHECK (DenNgay > TuNgay)
    );
END;
GO

IF COL_LENGTH('dbo.DONHANG', 'MaVoucher') IS NULL
BEGIN
    ALTER TABLE dbo.DONHANG ADD MaVoucher varchar(40) NULL;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_DONHANG_VOUCHER')
BEGIN
    ALTER TABLE dbo.DONHANG
        ADD CONSTRAINT FK_DONHANG_VOUCHER FOREIGN KEY (MaVoucher)
        REFERENCES dbo.VOUCHER(MaVoucher);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.VOUCHER WHERE MaVoucher = 'HSSV2026')
BEGIN
    INSERT dbo.VOUCHER
        (MaVoucher, TenVoucher, LoaiVoucher, KieuGiam, GiaTriGiam, GiamToiDa,
         DonToiThieu, SoLuotToiDa, MoiKhachMotLan, YeuCauHSSV, TuNgay, DenNgay, GhiChu)
    VALUES
        ('HSSV2026', N'Ưu đãi sinh viên 2026', 'HSSV', 'PERCENT', 5, 300000,
         500000, NULL, 1, 1, '2026-01-01', '2026-12-31 23:59:59', N'Xác minh qua email sinh viên .edu.vn hoặc tài khoản có nhãn student/sv.');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.VOUCHER WHERE MaVoucher = 'TET2027')
BEGIN
    INSERT dbo.VOUCHER
        (MaVoucher, TenVoucher, LoaiVoucher, KieuGiam, GiaTriGiam, GiamToiDa,
         DonToiThieu, SoLuotToiDa, MoiKhachMotLan, YeuCauHSSV, TuNgay, DenNgay, GhiChu)
    VALUES
        ('TET2027', N'Khuyến mãi Tết 2027', 'LE_TET', 'PERCENT', 10, 500000,
         3000000, 1000, 1, 0, '2026-12-01', '2027-02-28 23:59:59', N'Áp dụng cho các đơn hàng hợp lệ trong chương trình Tết.');
END;
GO
