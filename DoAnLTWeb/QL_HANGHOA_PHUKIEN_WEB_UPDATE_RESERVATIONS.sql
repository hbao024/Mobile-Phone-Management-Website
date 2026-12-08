/* Chạy một lần trên database QLHANGHOA_PHUKIEN_WEB sau script chính. */
IF OBJECT_ID(N'dbo.DONHANG_GIU_TON', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DONHANG_GIU_TON
    (
        MaDonHang      varchar(20) NOT NULL,
        MaBienSanPham  varchar(30) NOT NULL,
        SoLuong        int NOT NULL,
        NgayTao        datetime2(0) NOT NULL CONSTRAINT DF_DHGT_NgayTao DEFAULT (SYSDATETIME()),
        CONSTRAINT PK_DONHANG_GIU_TON PRIMARY KEY (MaDonHang, MaBienSanPham),
        CONSTRAINT FK_DHGT_DONHANG FOREIGN KEY (MaDonHang) REFERENCES dbo.DONHANG(MaDonHang),
        CONSTRAINT FK_DHGT_BIENSANPHAM FOREIGN KEY (MaBienSanPham) REFERENCES dbo.BIENSANPHAM(MaBienSanPham),
        CONSTRAINT CK_DHGT_SoLuong CHECK (SoLuong > 0)
    );
END;
GO
