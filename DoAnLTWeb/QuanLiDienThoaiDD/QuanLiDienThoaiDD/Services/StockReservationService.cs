using System;
using System.Data;
using System.Data.Common;

namespace QuanLiDienThoaiDD.Services
{
    public static class StockReservationService
    {
        public static void Reserve(DbTransaction transaction, string orderId, string variantId, int quantity)
        {
            Validate(transaction, orderId, variantId, quantity);
            Execute(transaction, @"
SET XACT_ABORT ON;
SET NOCOUNT ON;
DECLARE @changed int;
UPDATE dbo.TONKHO WITH (UPDLOCK, HOLDLOCK)
SET SoLuongDangDat = SoLuongDangDat + @quantity,
    NgayCapNhat = SYSDATETIME()
WHERE MaBienSanPham = @variant
  AND CAST(SoLuongTon AS bigint) - SoLuongDangDat >= @quantity;
SET @changed = @@ROWCOUNT;
IF @changed <> 1 THROW 51001, 'Không đủ tồn khả dụng để giữ hàng.', 1;
INSERT dbo.DONHANG_GIU_TON(MaDonHang, MaBienSanPham, SoLuong)
VALUES (@order, @variant, @quantity);", orderId, variantId, quantity);
        }

        public static bool ConsumeReserved(DbTransaction transaction, string orderId, string variantId, int quantity)
        {
            Validate(transaction, orderId, variantId, quantity);
            var result = ExecuteScalar(transaction, @"
SET XACT_ABORT ON;
SET NOCOUNT ON;
DECLARE @held int;
SELECT @held = SoLuong FROM dbo.DONHANG_GIU_TON WITH (UPDLOCK, HOLDLOCK)
WHERE MaDonHang = @order AND MaBienSanPham = @variant;
IF @held IS NULL OR @held <> @quantity SELECT 0;
ELSE IF NOT EXISTS (
    SELECT 1 FROM dbo.TONKHO WITH (UPDLOCK, HOLDLOCK)
    WHERE MaBienSanPham = @variant AND SoLuongTon >= @quantity AND SoLuongDangDat >= @quantity)
    THROW 51002, 'Tồn kho không còn đủ cho phần hàng đã giữ.', 1;
ELSE
BEGIN
    UPDATE dbo.TONKHO SET SoLuongDangDat = SoLuongDangDat - @quantity, NgayCapNhat = SYSDATETIME()
    WHERE MaBienSanPham = @variant;
    DELETE dbo.DONHANG_GIU_TON WHERE MaDonHang = @order AND MaBienSanPham = @variant;
    SELECT 1;
END", orderId, variantId, quantity);
            return result == 1;
        }

        public static bool Release(DbTransaction transaction, string orderId, string variantId, int quantity)
        {
            Validate(transaction, orderId, variantId, quantity);
            var result = ExecuteScalar(transaction, @"
SET XACT_ABORT ON;
SET NOCOUNT ON;
DECLARE @held int;
SELECT @held = SoLuong FROM dbo.DONHANG_GIU_TON WITH (UPDLOCK, HOLDLOCK)
WHERE MaDonHang = @order AND MaBienSanPham = @variant;
IF @held IS NULL OR @held <> @quantity SELECT 0;
ELSE IF NOT EXISTS (
    SELECT 1 FROM dbo.TONKHO WITH (UPDLOCK, HOLDLOCK)
    WHERE MaBienSanPham = @variant AND SoLuongDangDat >= @quantity)
    THROW 51003, 'Không thể giải phóng phần hàng đã giữ.', 1;
ELSE
BEGIN
    UPDATE dbo.TONKHO SET SoLuongDangDat = SoLuongDangDat - @quantity, NgayCapNhat = SYSDATETIME()
    WHERE MaBienSanPham = @variant;
    DELETE dbo.DONHANG_GIU_TON WHERE MaDonHang = @order AND MaBienSanPham = @variant;
    SELECT 1;
END", orderId, variantId, quantity);
            return result == 1;
        }

        private static void Validate(DbTransaction transaction, string orderId, string variantId, int quantity)
        {
            if (transaction == null || transaction.Connection == null || transaction.Connection.State != ConnectionState.Open)
                throw new InvalidOperationException("Cần transaction đang hoạt động.");
            if (string.IsNullOrWhiteSpace(orderId) || orderId.Length > 20 || string.IsNullOrWhiteSpace(variantId) || variantId.Length > 30 || quantity <= 0)
                throw new ArgumentException("Thông tin giữ hàng không hợp lệ.");
        }

        private static void Execute(DbTransaction transaction, string sql, string orderId, string variantId, int quantity)
        {
            using (var command = transaction.Connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                Add(command, "@order", DbType.AnsiString, orderId, 20);
                Add(command, "@variant", DbType.AnsiString, variantId, 30);
                Add(command, "@quantity", DbType.Int32, quantity);
                command.ExecuteNonQuery();
            }
        }

        private static int ExecuteScalar(DbTransaction transaction, string sql, string orderId, string variantId, int quantity)
        {
            using (var command = transaction.Connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                Add(command, "@order", DbType.AnsiString, orderId, 20);
                Add(command, "@variant", DbType.AnsiString, variantId, 30);
                Add(command, "@quantity", DbType.Int32, quantity);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void Add(DbCommand command, string name, DbType type, object value, int size = 0)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.DbType = type;
            parameter.Value = value ?? DBNull.Value;
            if (size > 0) parameter.Size = size;
            command.Parameters.Add(parameter);
        }
    }
}
