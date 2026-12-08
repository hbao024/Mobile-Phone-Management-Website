/* Chạy trên database hiện có để bật chức năng lưu thông tin liên hệ. */
IF OBJECT_ID(N'dbo.LIENHE', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LIENHE
    (
        MaLienHe      bigint IDENTITY(1,1) NOT NULL,
        HoTen         nvarchar(100) NOT NULL,
        Email         varchar(254) NOT NULL,
        SoDienThoai   varchar(20) NULL,
        NoiDung       nvarchar(1000) NOT NULL,
        NgayGui       datetime2(0) NOT NULL CONSTRAINT DF_LIENHE_NgayGui DEFAULT (SYSDATETIME()),
        TrangThai     varchar(20) NOT NULL CONSTRAINT DF_LIENHE_TrangThai DEFAULT ('CHUA_XU_LY'),
        GhiChu        nvarchar(500) NULL,
        CONSTRAINT PK_LIENHE PRIMARY KEY (MaLienHe),
        CONSTRAINT CK_LIENHE_TrangThai CHECK (TrangThai IN ('CHUA_XU_LY', 'DANG_XU_LY', 'DA_XU_LY'))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LIENHE_TrangThaiNgayGui' AND object_id = OBJECT_ID(N'dbo.LIENHE'))
BEGIN
    CREATE INDEX IX_LIENHE_TrangThaiNgayGui ON dbo.LIENHE(TrangThai, NgayGui);
END;
GO
