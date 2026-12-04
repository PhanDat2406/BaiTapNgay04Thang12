-- ============================================================================
-- BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB)
-- CSDL: BilliardsDB
-- Sinh viên: Phan Công Thành Đạt - MSSV: 24810310223 - Lớp: D19CNPM3
-- ============================================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'BilliardsDB')
BEGIN
    ALTER DATABASE BilliardsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BilliardsDB;
END
GO

CREATE DATABASE BilliardsDB;
GO

USE BilliardsDB;
GO

-- ============================================================================
-- 1. TẠO CẤU TRÚC 4 BẢNG & RÀNG BUỘC
-- ============================================================================

-- 1.1. Bảng BanBida (Danh sách bàn chơi)
CREATE TABLE BanBida (
    MaBan       INT IDENTITY(1,1) PRIMARY KEY,
    TenBan      NVARCHAR(50) NOT NULL,
    LoaiBan     NVARCHAR(30) NOT NULL,
    GiaTheoGio  DECIMAL(18,2) NOT NULL CHECK (GiaTheoGio > 0),
    TrangThai   NVARCHAR(20) NOT NULL DEFAULT N'Trống'
                CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- 1.2. Bảng MenuDichVu (Đồ ăn, nước uống, phụ kiện)
CREATE TABLE MenuDichVu (
    MaDV        INT IDENTITY(1,1) PRIMARY KEY,
    TenDV       NVARCHAR(100) NOT NULL,
    LoaiDV      NVARCHAR(30) NOT NULL
                CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')),
    DonGia      DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    TonKho      INT NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
GO

-- 1.3. Bảng HoaDon (Hóa đơn tính tiền)
CREATE TABLE HoaDon (
    MaHD        INT IDENTITY(1,1) PRIMARY KEY,
    MaBan       INT NOT NULL FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau   DATETIME NOT NULL DEFAULT GETDATE(),
    GioKetThuc  DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NOT NULL DEFAULT 0,
    TienDichVu  DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiamGia     DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai   BIT NOT NULL DEFAULT 0 -- 0: Chưa thanh toán (Đang mở), 1: Đã thanh toán
);
GO

-- 1.4. Bảng ChiTietHoaDon (Chi tiết dịch vụ gọi thêm)
CREATE TABLE ChiTietHoaDon (
    MaHD        INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    MaDV        INT NOT NULL FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong     INT NOT NULL CHECK (SoLuong > 0),
    DonGia      DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    PRIMARY KEY (MaHD, MaDV)
);
GO

-- ============================================================================
-- 2. DỮ LIỆU MẪU (12 BÀN, 12 DỊCH VỤ, HÓA ĐƠN 7 NGÀY GẦN NHẤT + 3 BÀN ĐANG CHƠI)
-- ============================================================================

-- 2.1. Dữ liệu bảng BanBida (6 Pool, 4 Carom, 2 Snooker)
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',     60000,  N'Đang chơi'),
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 05',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 06',          N'Pool (Lỗ)',     60000,  N'Bảo trì'),
(N'Bàn Carom 01',       N'Carom (Phăng)', 80000,  N'Đang chơi'),
(N'Bàn Carom 02',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 03',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 04',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker',       120000, N'Đang chơi'),
(N'Bàn Snooker VIP 02', N'Snooker',       120000, N'Trống');
GO

-- 2.2. Dữ liệu bảng MenuDichVu
INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu',  N'Đồ uống',  15000, 4),   -- MaDV = 1 (Cảnh báo nguy hiểm <= 5)
(N'Bò húc (RedBull Thái)',    N'Đồ uống',  18000, 7),   -- MaDV = 2 (Sắp hết hàng <= 10)
(N'Trà đào cam sả',           N'Đồ uống',  25000, 35),  -- MaDV = 3
(N'Coca-Cola lon',            N'Đồ uống',  15000, 48),  -- MaDV = 4
(N'Cà phê sữa đá',            N'Đồ uống',  22000, 8),   -- MaDV = 5 (Sắp hết hàng <= 10)
(N'Nước suối Aquafina',       N'Đồ uống',  10000, 60),  -- MaDV = 6
(N'Mì xào bò trứng',          N'Đồ ăn',    35000, 5),   -- MaDV = 7 (Cảnh báo nguy hiểm <= 5)
(N'Khoai tây chiên bơ tỏi',   N'Đồ ăn',    30000, 9),   -- MaDV = 8 (Sắp hết hàng <= 10)
(N'Cơm chiên hải sản',        N'Đồ ăn',    45000, 22),  -- MaDV = 9
(N'Thuê gậy Carbon Pro',      N'Phụ kiện', 30000, 12),  -- MaDV = 10 (Không trừ kho)
(N'Thuê gậy phá (Break Cue)', N'Phụ kiện', 25000, 8),   -- MaDV = 11 (Không trừ kho)
(N'Găng tay & phấn bida VIP', N'Phụ kiện', 15000, 20);  -- MaDV = 12 (Không trừ kho)
GO

-- 2.3. Hóa đơn lịch sử (Đã thanh toán - trải đều 7 ngày gần nhất, đủ 3 khung giờ Sáng/Chiều/Tối)
DECLARE @Today DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);

-- Ngày -6
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(HOUR, 9,  DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 9,  DATEADD(DAY, -6, @Today))), 120000,  81000, 0,     1), -- HD 1
(7,  DATEADD(HOUR, 14, DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 14, DATEADD(DAY, -6, @Today))), 200000, 130000, 20000, 1), -- HD 2
(11, DATEADD(HOUR, 19, DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 19, DATEADD(DAY, -6, @Today))), 360000, 175000, 30000, 1), -- HD 3
(2,  DATEADD(HOUR, 20, DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 20, DATEADD(DAY, -6, @Today))), 120000,  96000, 0,     1); -- HD 4

-- Ngày -5
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(3,  DATEADD(HOUR, 10, DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 90,  DATEADD(HOUR, 10, DATEADD(DAY, -5, @Today))),  90000,  65000, 0,     1), -- HD 5
(8,  DATEADD(HOUR, 15, DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 15, DATEADD(DAY, -5, @Today))), 160000, 114000, 0,     1), -- HD 6
(12, DATEADD(HOUR, 19, DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 19, DATEADD(DAY, -5, @Today))), 300000, 195000, 25000, 1), -- HD 7
(4,  DATEADD(HOUR, 21, DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 21, DATEADD(DAY, -5, @Today))), 150000, 115000, 0,     1); -- HD 8

-- Ngày -4
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(2,  DATEADD(HOUR, 9,  DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 9,  DATEADD(DAY, -4, @Today))), 120000,  89000, 0,     1), -- HD 9
(9,  DATEADD(HOUR, 13, DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 13, DATEADD(DAY, -4, @Today))), 240000, 145000, 15000, 1), -- HD 10
(1,  DATEADD(HOUR, 19, DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 19, DATEADD(DAY, -4, @Today))), 180000, 150000, 0,     1), -- HD 11
(11, DATEADD(HOUR, 20, DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 20, DATEADD(DAY, -4, @Today))), 240000, 160000, 20000, 1); -- HD 12

-- Ngày -3
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(5,  DATEADD(HOUR, 10, DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 10, DATEADD(DAY, -3, @Today))), 120000,  90000, 0,     1), -- HD 13
(7,  DATEADD(HOUR, 14, DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 14, DATEADD(DAY, -3, @Today))), 200000, 142000, 0,     1), -- HD 14
(10, DATEADD(HOUR, 18, DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 18, DATEADD(DAY, -3, @Today))), 240000, 170000, 20000, 1), -- HD 15
(3,  DATEADD(HOUR, 20, DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 20, DATEADD(DAY, -3, @Today))), 150000, 125000, 0,     1), -- HD 16
(12, DATEADD(HOUR, 21, DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 21, DATEADD(DAY, -3, @Today))), 240000, 145000, 0,     1); -- HD 17

-- Ngày -2
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(HOUR, 11, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 11, DATEADD(DAY, -2, @Today))), 120000, 105000, 0,     1), -- HD 18
(4,  DATEADD(HOUR, 15, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 15, DATEADD(DAY, -2, @Today))), 180000, 136000, 10000, 1), -- HD 19
(8,  DATEADD(HOUR, 19, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 19, DATEADD(DAY, -2, @Today))), 240000, 185000, 0,     1), -- HD 20
(11, DATEADD(HOUR, 20, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 20, DATEADD(DAY, -2, @Today))), 360000, 220000, 40000, 1), -- HD 21
(2,  DATEADD(HOUR, 21, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 21, DATEADD(DAY, -2, @Today))), 120000,  90000, 0,     1); -- HD 22

-- Ngày -1 (Hôm qua)
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(3,  DATEADD(HOUR, 9,  DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 9,  DATEADD(DAY, -1, @Today))), 150000, 110000, 0,     1), -- HD 23
(9,  DATEADD(HOUR, 14, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 14, DATEADD(DAY, -1, @Today))), 240000, 165000, 15000, 1), -- HD 24
(12, DATEADD(HOUR, 16, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 16, DATEADD(DAY, -1, @Today))), 300000, 190000, 30000, 1), -- HD 25
(1,  DATEADD(HOUR, 19, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 180, DATEADD(HOUR, 19, DATEADD(DAY, -1, @Today))), 180000, 156000, 0,     1), -- HD 26
(7,  DATEADD(HOUR, 20, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 150, DATEADD(HOUR, 20, DATEADD(DAY, -1, @Today))), 200000, 145000, 0,     1), -- HD 27
(5,  DATEADD(HOUR, 21, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 120, DATEADD(HOUR, 21, DATEADD(DAY, -1, @Today))), 120000,  86000, 0,     1); -- HD 28

-- Hôm nay (2 hóa đơn đã thanh toán buổi sáng/trưa)
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(2,  DATEADD(HOUR, 9,  @Today), DATEADD(MINUTE, 120, DATEADD(HOUR, 9,  @Today)), 120000,  95000, 0, 1), -- HD 29
(8,  DATEADD(HOUR, 10, @Today), DATEADD(MINUTE, 135, DATEADD(HOUR, 10, @Today)), 180000, 128000, 0, 1); -- HD 30

-- 2.4. 3 Hóa đơn ĐANG MỞ (TrangThai = 0) tương ứng 3 bàn đang chơi: Bàn 1, Bàn 7, Bàn 11
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(MINUTE, -75,  GETDATE()), NULL, 0, 0, 0, 0), -- HD 31: Bàn Lỗ 01 (đang chơi 1h15p)
(7,  DATEADD(MINUTE, -48,  GETDATE()), NULL, 0, 0, 0, 0), -- HD 32: Bàn Carom 01 (đang chơi 48p)
(11, DATEADD(MINUTE, -110, GETDATE()), NULL, 0, 0, 0, 0); -- HD 33: Bàn Snooker VIP 01 (đang chơi 1h50p)
GO

-- 2.5. Chi tiết hóa đơn (đồng bộ TienDichVu với HoaDon)
INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
-- HD 1 (81,000)
(1, 1, 2, 15000), (1, 2, 2, 18000), (1, 12, 1, 15000),
-- HD 2 (130,000)
(2, 1, 2, 15000), (2, 7, 2, 35000), (2, 10, 1, 30000),
-- HD 3 (175,000)
(3, 3, 2, 25000), (3, 7, 2, 35000), (3, 10, 1, 30000), (3, 11, 1, 25000),
-- HD 4 (96,000)
(4, 2, 2, 18000), (4, 8, 2, 30000),
-- HD 5 (65,000)
(5, 1, 2, 15000), (5, 7, 1, 35000),
-- HD 6 (114,000)
(6, 2, 3, 18000), (6, 8, 2, 30000),
-- HD 7 (195,000)
(7, 1, 4, 15000), (7, 9, 2, 45000), (7, 10, 1, 30000), (7, 12, 1, 15000),
-- HD 8 (115,000)
(8, 1, 3, 15000), (8, 7, 2, 35000),
-- HD 9 (89,000)
(9, 5, 2, 22000), (9, 9, 1, 45000),
-- HD 10 (145,000)
(10, 3, 3, 25000), (10, 7, 2, 35000),
-- HD 11 (150,000)
(11, 1, 4, 15000), (11, 8, 2, 30000), (11, 10, 1, 30000),
-- HD 12 (160,000)
(12, 4, 4, 15000), (12, 7, 2, 35000), (12, 10, 1, 30000),
-- HD 13 (90,000)
(13, 1, 2, 15000), (13, 8, 2, 30000),
-- HD 14 (142,000)
(14, 2, 4, 18000), (14, 7, 2, 35000),
-- HD 15 (170,000)
(15, 3, 2, 25000), (15, 9, 2, 45000), (15, 10, 1, 30000),
-- HD 16 (125,000)
(16, 1, 3, 15000), (16, 3, 2, 25000), (16, 8, 1, 30000),
-- HD 17 (145,000)
(17, 1, 3, 15000), (17, 7, 2, 35000), (17, 10, 1, 30000),
-- HD 18 (105,000)
(18, 4, 3, 15000), (18, 8, 2, 30000),
-- HD 19 (136,000)
(19, 2, 2, 18000), (19, 7, 2, 35000), (19, 10, 1, 30000),
-- HD 20 (185,000)
(20, 1, 4, 15000), (20, 3, 2, 25000), (20, 7, 1, 35000), (20, 6, 4, 10000),
-- HD 21 (220,000)
(21, 3, 4, 25000), (21, 9, 2, 45000), (21, 10, 1, 30000),
-- HD 22 (90,000)
(22, 1, 4, 15000), (22, 8, 1, 30000),
-- HD 23 (110,000)
(23, 5, 2, 22000), (23, 2, 2, 18000), (23, 8, 1, 30000),
-- HD 24 (165,000)
(24, 1, 3, 15000), (24, 9, 2, 45000), (24, 10, 1, 30000),
-- HD 25 (190,000)
(25, 3, 2, 25000), (25, 7, 2, 35000), (25, 8, 1, 30000), (25, 10, 1, 30000), (25, 6, 1, 10000),
-- HD 26 (156,000)
(26, 2, 2, 18000), (26, 1, 4, 15000), (26, 8, 2, 30000),
-- HD 27 (145,000)
(27, 1, 3, 15000), (27, 7, 2, 35000), (27, 10, 1, 30000),
-- HD 28 (86,000)
(28, 2, 2, 18000), (28, 3, 2, 25000),
-- HD 29 (95,000)
(29, 1, 2, 15000), (29, 7, 1, 35000), (29, 8, 1, 30000),
-- HD 30 (128,000)
(30, 5, 2, 22000), (30, 2, 3, 18000), (30, 10, 1, 30000),

-- Chi tiết cho 3 hóa đơn ĐANG MỞ (HD 31, 32, 33)
-- HD 31: Bàn Lỗ 01
(31, 1, 2, 15000), (31, 7, 1, 35000), (31, 10, 1, 30000),
-- HD 32: Bàn Carom 01
(32, 2, 2, 18000), (32, 8, 1, 30000),
-- HD 33: Bàn Snooker VIP 01
(33, 3, 2, 25000), (33, 9, 1, 45000), (33, 10, 1, 30000), (33, 12, 1, 15000);
GO

PRINT N'Khởi tạo CSDL BilliardsDB và dữ liệu mẫu thành công!';
GO
