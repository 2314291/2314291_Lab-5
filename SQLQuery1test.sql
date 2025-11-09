USE master;
GO

-- 1. DỌN DẸP & TẠO LẠI DATABASE (Khắc phục lỗi Msg 2714)
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'Restauranmanagement')
BEGIN
    ALTER DATABASE Restauranmanagement SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Restauranmanagement;
END
GO
CREATE DATABASE Restauranmanagement;
GO
USE Restauranmanagement;
GO

-------------------------------------------------------------------------
-- 2. TẠO BẢNG (DDL)
-------------------------------------------------------------------------
-- (Phần CREATE TABLE không thay đổi)
CREATE TABLE [dbo].[Ban](
	[MaBan] [int] IDENTITY(1,1) NOT NULL, [TenBan] [nchar](50) NULL, [TrangThai] [nchar](50) NULL, [GhiChu] [nchar](100) NULL,
 CONSTRAINT [PK_Ban] PRIMARY KEY CLUSTERED ([MaBan] ASC)
);
-- ... (Các lệnh CREATE TABLE khác) ...
CREATE TABLE [dbo].[Category](
	[ID] [int] IDENTITY(1,1) NOT NULL, [Name] [nvarchar](20) NOT NULL, [Type] [nvarchar](20) NOT NULL,
 CONSTRAINT [PK_Category] PRIMARY KEY CLUSTERED ([ID] ASC)
);
CREATE TABLE [dbo].[Food](
	[MaMon] [int] IDENTITY(1,1) NOT NULL, [Ten] [nchar](50) NULL, [DVT] [nvarchar](max) NULL, [ID] [int] NOT NULL, [DonGia] [float] NULL, [GhiChu] [nvarchar](max) NULL,
 CONSTRAINT [PK_Food] PRIMARY KEY CLUSTERED ([MaMon] ASC)
) TEXTIMAGE_ON [PRIMARY];
CREATE TABLE [dbo].[HoaDon](
	[MaHD] [int] IDENTITY(1,1) NOT NULL, [NgayLapHD] [date] NULL, [MaBan] [int] NOT NULL, [TrangThai] [nchar](20) NULL, [GiamGia] [float] NULL DEFAULT 0, [TongTien] [float] NULL,
 CONSTRAINT [PK_HoaDon] PRIMARY KEY CLUSTERED ([MaHD] ASC)
);
CREATE TABLE [dbo].[CT_HoaDon](
	[MaHD] [int] NOT NULL, [MaMon] [int] NOT NULL, [SoLuong] [int] NULL, [DonGia] [float] NULL,
 CONSTRAINT [PK_CT_HoaDon] PRIMARY KEY CLUSTERED ([MaHD] ASC, [MaMon] ASC)
);
CREATE TABLE [dbo].[VaiTro](
	[MaVaiTro] [int] IDENTITY(1,1) NOT NULL, [TenVaiTro] [nchar](100) NOT NULL,
 CONSTRAINT [PK_VaiTro] PRIMARY KEY CLUSTERED ([MaVaiTro] ASC)
);
CREATE TABLE [dbo].[NhomTK](
	[NhomTk] [int] NOT NULL, [TenNhom] [nchar](100) NOT NULL,
 CONSTRAINT [PK_NhomTK] PRIMARY KEY CLUSTERED ([NhomTk] ASC)
);
CREATE TABLE [dbo].[TaiKhoan](
	[MaTK] [int] IDENTITY(1,1) NOT NULL, [TenTK] [nchar](100) NOT NULL, [MatKhau] [nchar](100) NOT NULL, [Email] [nchar](100) NOT NULL, [NhomTK] [int] NULL, [NgayTaoTK] [date] NOT NULL, [TrangThai] [int] NULL, [MaVaiTro] [int] NOT NULL,
 CONSTRAINT [PK_TaiKhoan] PRIMARY KEY CLUSTERED ([MaTK] ASC)
);

-------------------------------------------------------------------------
-- 3. THIẾT LẬP RÀNG BUỘC (FOREIGN KEY)
-------------------------------------------------------------------------
ALTER TABLE [dbo].[Food] WITH CHECK ADD CONSTRAINT [FK_Food_Category] FOREIGN KEY([ID]) REFERENCES [dbo].[Category] ([ID]);
ALTER TABLE [dbo].[HoaDon] WITH CHECK ADD CONSTRAINT [FK_HoaDon_Ban] FOREIGN KEY([MaBan]) REFERENCES [dbo].[Ban] ([MaBan]);
ALTER TABLE [dbo].[CT_HoaDon] WITH CHECK ADD CONSTRAINT [FK_CT_HoaDon_HoaDon] FOREIGN KEY([MaHD]) REFERENCES [dbo].[HoaDon] ([MaHD]);
ALTER TABLE [dbo].[CT_HoaDon] WITH CHECK ADD CONSTRAINT [FK_CT_HoaDon_Food] FOREIGN KEY([MaMon]) REFERENCES [dbo].[Food] ([MaMon]);
ALTER TABLE [dbo].[TaiKhoan] WITH CHECK ADD CONSTRAINT [FK_TaiKhoan_VaiTro] FOREIGN KEY([MaVaiTro]) REFERENCES [dbo].[VaiTro] ([MaVaiTro]);
ALTER TABLE [dbo].[TaiKhoan] WITH CHECK ADD CONSTRAINT [FK_TaiKhoan_NhomTK] FOREIGN KEY([NhomTK]) REFERENCES [dbo].[NhomTK] ([NhomTk]);
GO -- Kết thúc batch tạo bảng và ràng buộc

-------------------------------------------------------------------------
-- 4. CHÈN DỮ LIỆU MẪU (DML)
-------------------------------------------------------------------------
-- (Phần INSERT dữ liệu không thay đổi)
SET IDENTITY_INSERT [dbo].[VaiTro] ON;
INSERT INTO [dbo].[VaiTro] ([MaVaiTro], [TenVaiTro]) VALUES (1, N'Quản trị viên');
INSERT INTO [dbo].[VaiTro] ([MaVaiTro], [TenVaiTro]) VALUES (2, N'Thu ngân');
SET IDENTITY_INSERT [dbo].[VaiTro] OFF;

INSERT INTO [dbo].[NhomTK] ([NhomTk], [TenNhom]) VALUES (1, N'Admin');
INSERT INTO [dbo].[NhomTK] ([NhomTk], [TenNhom]) VALUES (2, N'Nhân viên');

SET IDENTITY_INSERT [dbo].[TaiKhoan] ON;
INSERT INTO [dbo].[TaiKhoan] ([MaTK], [TenTK], [MatKhau], [Email], [NhomTK], [NgayTaoTK], [TrangThai], [MaVaiTro]) VALUES (1, N'admin', N'123456', N'admin@rest.vn', 1, '2025-10-01', 1, 1);
INSERT INTO [dbo].[TaiKhoan] ([MaTK], [TenTK], [MatKhau], [Email], [NhomTK], [NgayTaoTK], [TrangThai], [MaVaiTro]) VALUES (2, N'nhanvien', N'123456', N'nv@rest.vn', 2, '2025-10-15', 1, 2);
SET IDENTITY_INSERT [dbo].[TaiKhoan] OFF;

SET IDENTITY_INSERT [dbo].[Ban] ON;
INSERT INTO [dbo].[Ban] ([MaBan], [TenBan], [TrangThai], [GhiChu]) VALUES (1, N'Bàn 01', N'Trống', NULL);
INSERT INTO [dbo].[Ban] ([MaBan], [TenBan], [TrangThai], [GhiChu]) VALUES (2, N'Bàn 02', N'Có khách', NULL);
INSERT INTO [dbo].[Ban] ([MaBan], [TenBan], [TrangThai], [GhiChu]) VALUES (3, N'VIP A', N'Trống', N'Khu vực máy lạnh');
SET IDENTITY_INSERT [dbo].[Ban] OFF;

SET IDENTITY_INSERT [dbo].[Category] ON;
INSERT INTO [dbo].[Category] ([ID], [Name], [Type]) VALUES (1, N'Món ăn', N'Food');
INSERT INTO [dbo].[Category] ([ID], [Name], [Type]) VALUES (2, N'Đồ uống', N'Drink');
SET IDENTITY_INSERT [dbo].[Category] OFF;

SET IDENTITY_INSERT [dbo].[Food] ON;
INSERT INTO [dbo].[Food] ([MaMon], [Ten], [DVT], [ID], [DonGia], [GhiChu]) VALUES (1, N'Phở Bò ', N'Tô', 1, 50000.0, NULL);
INSERT INTO [dbo].[Food] ([MaMon], [Ten], [DVT], [ID], [DonGia], [GhiChu]) VALUES (2, N'Cơm Gà ', N'Đĩa', 1, 65000.0, NULL);
INSERT INTO [dbo].[Food] ([MaMon], [Ten], [DVT], [ID], [DonGia], [GhiChu]) VALUES (3, N'Coca Cola ', N'Chai', 2, 15000.0, NULL);
SET IDENTITY_INSERT [dbo].[Food] OFF;

DECLARE @HD1 INT, @HD2 INT;
INSERT INTO [dbo].[HoaDon] ([NgayLapHD], [MaBan], [TrangThai], [GiamGia], [TongTien]) VALUES (CAST(GETDATE() AS DATE), 2, N'Đã thanh toán', 10000.0, 115000.0);
SET @HD1 = SCOPE_IDENTITY();
INSERT INTO [dbo].[CT_HoaDon] ([MaHD], [MaMon], [SoLuong], [DonGia]) VALUES (@HD1, 1, 1, 50000.0);
INSERT INTO [dbo].[CT_HoaDon] ([MaHD], [MaMon], [SoLuong], [DonGia]) VALUES (@HD1, 2, 1, 65000.0);
INSERT INTO [dbo].[HoaDon] ([NgayLapHD], [MaBan], [TrangThai], [GiamGia], [TongTien]) VALUES (DATEADD(day, -1, CAST(GETDATE() AS DATE)), 1, N'Đã thanh toán', 0.0, 30000.0);
SET @HD2 = SCOPE_IDENTITY();
INSERT INTO [dbo].[CT_HoaDon] ([MaHD], [MaMon], [SoLuong], [DonGia]) VALUES (@HD2, 3, 2, 15000.0);
GO -- Kết thúc batch INSERT

-------------------------------------------------------------------------
-- 5. TẠO/SỬA THỦ TỤC LƯU TRỮ (Tách ra từng batch với GO)
-------------------------------------------------------------------------

CREATE PROCEDURE [dbo].[InsertCategory]
    @MaNhom int OUTPUT, @TenNhom nvarchar(20), @Loai nvarchar(20)
AS
BEGIN
    INSERT INTO [Category]([Name], [Type]) VALUES (@TenNhom, @Loai)
    SET @MaNhom = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE [dbo].[InsertFood]
    @ID int OUTPUT, @Name nvarchar(50), @Unit nvarchar(Max), @FoodCategoryID int, @Price float, @Notes nvarchar(Max)
AS
INSERT INTO [Food] ([Ten], [DVT], [ID], [DonGia], [GhiChu])
VALUES (@Name, @Unit, @FoodCategoryID, @Price, @Notes)
SELECT @ID = SCOPE_IDENTITY();
GO

CREATE PROCEDURE [dbo].[InsertTaiKhoan]
    @maTK INT OUTPUT, @tenTK NVARCHAR(100), @matKhau NVARCHAR(100), @email NVARCHAR(100), @nhomTK INT, @ngayTaoTK DATE, @trangThai INT, @maVaiTro INT
AS
BEGIN
    INSERT INTO TaiKhoan (TenTK, MatKhau, Email, NhomTK, NgayTaoTK, TrangThai, MaVaiTro)
    VALUES (@tenTK, @matKhau, @email, @nhomTK, @ngayTaoTK, @trangThai, @maVaiTro)
    SET @maTK = SCOPE_IDENTITY()
END
GO

CREATE PROCEDURE [dbo].[UpdateFood]
    @ID int, @Name nvarchar(1000), @Unit nvarchar(100), @FoodCategoryID int, @Price float, @Notes nvarchar(3000)
AS
UPDATE [Food]
SET [Ten] = @Name, [DVT] = @Unit, [ID] = @FoodCategoryID, [DonGia] = @Price, [GhiChu] = @Notes
WHERE MaMon = @ID
IF @@ERROR <> 0 RETURN 0 ELSE RETURN 1
GO

CREATE PROCEDURE [dbo].[sp_GetOrdersByDateRange]
    @TuNgay DATE, @DenNgay DATE
AS
BEGIN
    SELECT MaHD, NgayLapHD, MaBan, TongTien, ISNULL(GiamGia, 0) AS GiamGia, TrangThai
    FROM HoaDon
    WHERE NgayLapHD >= @TuNgay AND NgayLapHD <= @DenNgay
    ORDER BY NgayLapHD DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_GetOrdersSummary]
    @TuNgay DATE, @DenNgay DATE, @TongTienChuaGiam FLOAT OUTPUT, @TongTienDaGiam FLOAT OUTPUT, @ThucThu FLOAT OUTPUT
AS
BEGIN
    SELECT @TongTienChuaGiam = ISNULL(SUM(TongTien), 0) FROM HoaDon WHERE NgayLapHD >= @TuNgay AND NgayLapHD <= @DenNgay;
    SELECT @TongTienDaGiam = ISNULL(SUM(ISNULL(GiamGia, 0)), 0) FROM HoaDon WHERE NgayLapHD >= @TuNgay AND NgayLapHD <= @DenNgay;
    SET @ThucThu = @TongTienChuaGiam - @TongTienDaGiam;
END
GO

CREATE PROCEDURE [dbo].[UpdateTaiKhoan]
    @MaTK INT, @TenTK NVARCHAR(100), @MatKhau NVARCHAR(100), @Email NVARCHAR(100), @MaVaiTro INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE TaiKhoan SET TenTK = @TenTK, MatKhau = @MatKhau, Email = @Email, MaVaiTro = @MaVaiTro
    WHERE MaTK = @MaTK;
END
GO

CREATE PROC [dbo].[USP_GetTableList]
as select * from dbo.Ban
GO

-------------------------------------------------------------------------
-- 6. KIỂM TRA THỦ TỤC LƯU TRỮ (Sửa lỗi cú pháp GETDATE)
-------------------------------------------------------------------------

-- 1. Kiểm tra USP_GetTableList
EXEC [dbo].[USP_GetTableList];
GO

-- 2. Kiểm tra Thống kê doanh thu hôm nay
DECLARE @TodayDate DATE = CAST(GETDATE() AS DATE);
DECLARE @TongChuaGiam FLOAT, @TongDaGiam FLOAT, @ThucThu FLOAT;

EXEC [dbo].[sp_GetOrdersSummary] 
    @TuNgay = @TodayDate, 
    @DenNgay = @TodayDate, 
    @TongTienChuaGiam = @TongChuaGiam OUTPUT, 
    @TongTienDaGiam = @TongDaGiam OUTPUT, 
    @ThucThu = @ThucThu OUTPUT;


SELECT N'Hôm nay' AS [Thời gian], @TodayDate AS [Ngày], @TongChuaGiam AS [Tổng tiền], @TongDaGiam AS [Giảm giá], @ThucThu AS [Thực thu];
GO


DECLARE @EndDateForRange DATE = CAST(GETDATE() AS DATE);
DECLARE @StartDateForRange DATE = '2025-10-01'; 

EXEC [dbo].[sp_GetOrdersByDateRange]
    @TuNgay = @StartDateForRange,
    @DenNgay = @EndDateForRange;
GO