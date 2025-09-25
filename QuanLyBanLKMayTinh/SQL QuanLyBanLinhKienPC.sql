	Create DATABASE QuanLyBanLKPC
	use QuanLyBanLKPC
	-- Tạo các bảng để nhập thông tin:
		-- Tạo bảng Mã Chức Vụ
		CREATE TABLE MACV (
			MA_CV NVARCHAR(5) NOT NULL PRIMARY KEY,  -- Mã Chức Vụ
			Chuc_Vu NVARCHAR(20) NOT NULL UNIQUE,  -- Tên Chức Vụ
			Luong INT NOT NULL,  -- Mức Lương cơ bản
			Tro_Cap INT NOT NULL  -- Trợ cấp
		);

		-- Bảng Nhân Sự
		CREATE TABLE NHANSU (
			MA_NS NVARCHAR(5) NOT NULL PRIMARY KEY,  -- Mã Nhân Sự
			Ho_Va_Ten NVARCHAR(100) NOT NULL,  -- Họ và Tên
			Gioi_Tinh NVARCHAR(3),  -- Giới Tính
			Ngay_Sinh DATE NOT NULL,  -- Ngày Sinh
			Ngay_Vao_Lam DATE NOT NULL,  -- Ngày Vào Làm
			Chuc_Vu NVARCHAR(5) , -- Tên Chức Vụ
			Doanh_Thu INT,  -- Doanh Thu
			Luong INT,  -- Lương
			CONSTRAINT fk_NHANSU_MACV FOREIGN KEY (Chuc_Vu) REFERENCES MACV(MA_CV)  -- Liên kết với MACV
		);


		-- Bảng Khách Hàng
		CREATE TABLE KHACHHANG (
			MA_KH NVARCHAR(5) NOT NULL PRIMARY KEY,  -- Mã Khách Hàng
			Ho_Va_Ten_KH NVARCHAR(100) NOT NULL,  -- Họ và Tên Khách Hàng
			Gioi_Tinh NVARCHAR(3),  -- Giới Tính
			Ngay_Sinh DATE NOT NULL,  -- Ngày Sinh
			Dia_Chi NVARCHAR(200) NOT NULL,  -- Địa Chỉ
			SDT NVARCHAR(15) NOT NULL,  -- Số Điện Thoại
			So_Tien_Chi_Tieu INT,  -- Số Tiền Chi Tiêu
			MA_CT NVARCHAR(3)  -- Xếp Loại Khách Hàng
		);


		-- Bảng Xếp Hạng Chi Tiêu
		CREATE TABLE XHCT (
			MA_CT NVARCHAR(3) NOT NULL PRIMARY KEY,  -- Mã Xếp Hạng Chi Tiêu
			Hang_XL NVARCHAR(100) NOT NULL,  -- Hạng Xếp Loại
			Uu_Dai NVARCHAR(500) NOT NULL  -- Ưu Đãi
		);

		-- Bảng Linh Kiện
		CREATE TABLE LINHKIEN (
			MA_LK NVARCHAR(5) NOT NULL PRIMARY KEY,  -- Mã Linh Kiện
			Ten_LK NVARCHAR(300) NOT NULL,  -- Tên Linh Kiện
			Loai NVARCHAR(50) NOT NULL,  -- Loại Linh Kiện
			Hang_SX NVARCHAR(50) NOT NULL,  -- Hãng Sản Xuất
			Gia_LK INT NOT NULL  -- Giá Linh Kiện
		);

		-- Bảng Hoá Đơn
		CREATE TABLE HOADON (
			MA_HD NVARCHAR(5) NOT NULL PRIMARY KEY,  -- Mã Hoá Đơn
			MA_NV NVARCHAR(5) NOT NULL,  -- Mã Nhân Viên
			MA_KH NVARCHAR(5) NOT NULL,  -- Mã Khách Hàng
			Ngay_Xuat_HD DATE ,  -- Ngày Xuất Hoá Đơn
			Dia_Chi NVARCHAR(200) ,  -- Địa Chỉ
			SDT NVARCHAR(15) ,  -- Số Điện Thoại
			Don_gia INT,  -- Đơn Giá
			CONSTRAINT fk_HOADON_NV FOREIGN KEY (MA_NV) REFERENCES NHANSU(MA_NS),  -- Liên kết với Nhân Sự
			CONSTRAINT fk_HOADON_KH FOREIGN KEY (MA_KH) REFERENCES KHACHHANG(MA_KH)  -- Liên kết với Khách Hàng
		);

		-- Bảng Chi Tiết Hoá Đơn
		CREATE TABLE CTHD (
		MA_HD NVARCHAR(5) NOT NULL,           -- Mã Hoá Đơn
		MA_LK NVARCHAR(5) NOT NULL,           -- Mã Linh Kiện
		MA_KH NVARCHAR(5) NOT NULL,           -- Mã Khách Hàng
		MA_NV NVARCHAR(5) NOT NULL,           -- Mã Nhân Viên
		Ho_Va_Ten_KH NVARCHAR(100),           -- Họ và Tên Khách Hàng
		Ten_LK NVARCHAR(300),                 -- Tên Linh Kiện
		Hang_SX NVARCHAR(50),                 -- Hãng Sản Xuất
		Ngay_Xuat_HD DATE,                    -- Ngày Xuất Hoá Đơn
		So_Luong INT NOT NULL,                -- Số Lượng
		Gia_LK INT,                           -- Giá linh kiện
		Don_gia INT,                          -- Đơn Giá
		Uu_Dai NVARCHAR(10),                  -- Ưu Đãi
		Tong INT,                             -- Tổng Tiền
		PRIMARY KEY (MA_HD, MA_LK),           -- Khóa chính là kết hợp giữa MA_HD và MA_LK

		-- Ràng buộc khóa ngoại
		CONSTRAINT fk_CTHD_LK FOREIGN KEY (MA_LK) REFERENCES LINHKIEN(MA_LK),
		CONSTRAINT fk_CTHD_KH FOREIGN KEY (MA_KH) REFERENCES KHACHHANG(MA_KH),
		CONSTRAINT fk_CTHD_NV FOREIGN KEY (MA_NV) REFERENCES NHANSU(MA_NS)
		);
		--Tách batch
		GO
	--Tạo các Trigger cho các bảng

		-- Nhân sự
			-- Cập nhật Chuc_Vu và Luong cho các dòng mới dựa trên 2 ký tự đầu MA_NS
		
			CREATE TRIGGER TR_NHANSU_AutoUpdate
			ON NHANSU
			AFTER INSERT
			AS
			BEGIN
				SET NOCOUNT ON;
			UPDATE NS
			SET 
				NS.Chuc_Vu = LEFT(I.MA_NS, 2),  -- Lấy 2 ký tự đầu làm mã chức vụ
				NS.Luong = M.Luong + M.Tro_Cap
			FROM NHANSU NS
			INNER JOIN inserted I ON NS.MA_NS = I.MA_NS
			INNER JOIN MACV M ON LEFT(I.MA_NS, 2) = M.MA_CV;
			END;

	
		--KHACHHANG

			-- Xếp hạng chi tiêu
			GO
			CREATE TRIGGER trg_XepHangChiTieu
			ON KHACHHANG
			AFTER UPDATE
			AS
			BEGIN
				SET NOCOUNT ON;

				-- Cập nhật xếp hạng chi tiêu của khách hàng
				UPDATE K
				SET K.MA_CT = 
					CASE 
						WHEN K.So_Tien_Chi_Tieu >= 80000000 THEN 'ELI'  -- Chi tiêu trên 80 triệu xếp hạng "ELI"
						WHEN K.So_Tien_Chi_Tieu >= 25000000 THEN 'PRE'  -- Chi tiêu từ 25 triệu đến dưới 80 triệu xếp hạng "PRE"
						WHEN K.So_Tien_Chi_Tieu >= 10000000 THEN 'MEM'  -- Chi tiêu từ 10 triệu đến dưới 25 triệu xếp hạng "MEM"
						WHEN K.So_Tien_Chi_Tieu >= 2000000 THEN 'POT'  -- Chi tiêu từ 2 triệu đến dưới 10 triệu xếp hạng "POT"
						ELSE 'NEW'  -- Chi tiêu dưới 2 triệu xếp hạng "NEW"
					END
				FROM KHACHHANG K
				JOIN inserted I ON K.MA_KH = I.MA_KH
				WHERE I.So_Tien_Chi_Tieu IS NOT NULL;
			END;


		--CTHD
			--Trigger: Tự động cập nhật thông tin chi tiết sau khi thêm bản ghi vào CTHD
			GO
			CREATE TRIGGER trg_AutoFill_CTHD_Details
			ON CTHD
			AFTER INSERT
			AS
			BEGIN
				SET NOCOUNT ON;

				UPDATE C
				SET 
					C.Ho_Va_Ten_KH = K.Ho_Va_Ten_KH,
					C.Ten_LK = L.Ten_LK,
					C.Hang_SX = L.Hang_SX,
					C.Gia_LK = L.Gia_LK,
					C.Uu_Dai = X.Uu_Dai
				FROM CTHD C
				JOIN inserted I ON C.MA_HD = I.MA_HD AND C.MA_LK = I.MA_LK AND C.MA_KH = I.MA_KH
				JOIN KHACHHANG K ON I.MA_KH = K.MA_KH
				JOIN LINHKIEN L ON I.MA_LK = L.MA_LK
				LEFT JOIN XHCT X ON K.MA_CT = X.MA_CT
				WHERE C.MA_NV = I.MA_NV;
			END;
			--Tự tính đơn giá và tổng
			GO
			CREATE TRIGGER trg_Calculate_Tong
			ON CTHD
			AFTER INSERT, UPDATE
			AS
			BEGIN
				SET NOCOUNT ON;

				-- Cập nhật Don_Gia, Tong và Uu_Dai sau khi có thay đổi về So_Luong hoặc Gia_LK
				UPDATE C
				SET 
					C.Don_Gia = C.So_Luong * C.Gia_LK,  -- Tính lại Đơn Giá
					C.Tong = CASE
								WHEN (C.So_Luong * C.Gia_LK) >= 80000000 THEN (C.So_Luong * C.Gia_LK) * 0.85  -- Giảm 15% nếu Don_Gia >= 80 triệu
								WHEN (C.So_Luong * C.Gia_LK) >= 25000000 THEN (C.So_Luong * C.Gia_LK) * 0.90  -- Giảm 10% nếu Don_Gia >= 25 triệu
								WHEN (C.So_Luong * C.Gia_LK) >= 10000000 THEN (C.So_Luong * C.Gia_LK) * 0.92  -- Giảm 8% nếu Don_Gia >= 10 triệu
								WHEN (C.So_Luong * C.Gia_LK) >= 2000000 THEN (C.So_Luong * C.Gia_LK) * 0.95  -- Giảm 5% nếu Don_Gia >= 2 triệu
								ELSE (C.So_Luong * C.Gia_LK)  -- Không giảm nếu Don_Gia < 2 triệu
							 END,
					C.Uu_Dai = CASE
								WHEN (C.So_Luong * C.Gia_LK) >= 80000000 THEN '15%'  -- Ưu đãi 15% nếu Don_Gia >= 80 triệu
								WHEN (C.So_Luong * C.Gia_LK) >= 25000000 THEN '10%'  -- Ưu đãi 10% nếu Don_Gia >= 25 triệu
								WHEN (C.So_Luong * C.Gia_LK) >= 10000000 THEN '8%'   -- Ưu đãi 8% nếu Don_Gia >= 10 triệu
								WHEN (C.So_Luong * C.Gia_LK) >= 2000000 THEN '5%'    -- Ưu đãi 5% nếu Don_Gia >= 2 triệu
								ELSE '0%'  -- Không có ưu đãi nếu Don_Gia < 2 triệu
							 END
				FROM CTHD C
				JOIN inserted I ON C.MA_HD = I.MA_HD AND C.MA_LK = I.MA_LK
				WHERE I.So_Luong IS NOT NULL AND I.Gia_LK IS NOT NULL;

			END;
			--Tự điền So_Tien_Chi_Tieu = SUM(CTHD.Tong)
			GO
			CREATE TRIGGER trg_Update_DoanhThu_ChiTieu
			ON CTHD
			AFTER INSERT, UPDATE
			AS
			BEGIN
				SET NOCOUNT ON;

				-- Cập nhật Doanh Thu cho NHANSU
				UPDATE N
				SET N.Doanh_Thu = ISNULL(N.Doanh_Thu, 0) + ISNULL(T.Tong_NV, 0)
				FROM NHANSU N
				INNER JOIN (
					SELECT MA_NV, SUM(Tong) AS Tong_NV
					FROM inserted
					WHERE Tong IS NOT NULL AND Don_gia IS NOT NULL
					GROUP BY MA_NV
				) T ON N.MA_NS = T.MA_NV;

				-- Cập nhật Số Tiền Chi Tiêu cho KHACHHANG
				UPDATE K
				SET K.So_Tien_Chi_Tieu = ISNULL(K.So_Tien_Chi_Tieu, 0) + ISNULL(T.Tong_KH, 0)
				FROM KHACHHANG K
				INNER JOIN (
					SELECT MA_KH, SUM(Tong) AS Tong_KH
					FROM inserted
					WHERE Tong IS NOT NULL AND Don_gia IS NOT NULL
					GROUP BY MA_KH
				) T ON K.MA_KH = T.MA_KH;
			END;
			--Điền thông tin vào HOADON
			GO
			CREATE TRIGGER trg_Insert_HoaDon
			ON CTHD
			AFTER INSERT
			AS
			BEGIN
				SET NOCOUNT ON;

				-- Chèn thông tin vào bảng HOADON từ bảng CTHD
				INSERT INTO HOADON (MA_HD, MA_NV, MA_KH, Ngay_Xuat_HD, Dia_Chi, SDT)
				SELECT 
					I.MA_HD,           -- Mã Hóa Đơn từ CTHD
					I.MA_NV,           -- Mã Nhân Viên từ CTHD
					I.MA_KH,           -- Mã Khách Hàng từ CTHD
					I.Ngay_Xuat_HD,    -- Ngày Xuất Hóa Đơn từ CTHD
					K.Dia_Chi,         -- Địa Chỉ từ KHACHHANG
					K.SDT              -- Số Điện Thoại từ KHACHHANG
				FROM 
					inserted I
				JOIN 
					KHACHHANG K ON I.MA_KH = K.MA_KH;
			END;
			--Điền đơn giá vào hoá đơn
			GO
			CREATE TRIGGER trg_Update_DonGia_HoaDon
			ON CTHD
			AFTER INSERT, UPDATE
			AS
			BEGIN
				SET NOCOUNT ON;

				-- Cập nhật Don_Gia trong bảng HOADON từ Tong trong bảng CTHD
				UPDATE H
				SET H.Don_Gia = C.Tong  -- Cập nhật Don_Gia bằng Tong trong CTHD
				FROM HOADON H
				JOIN CTHD C ON H.MA_HD = C.MA_HD  -- Kết nối với bảng CTHD để lấy Tong
				JOIN inserted I ON C.MA_HD = I.MA_HD AND C.MA_LK = I.MA_LK  -- Kết nối với bảng inserted để lấy bản ghi mới
				WHERE C.Tong IS NOT NULL  -- Đảm bảo rằng Tong trong CTHD đã có giá trị
				AND H.MA_HD = I.MA_HD;   -- Đảm bảo rằng cập nhật đúng hóa đơn
			END;

	--Insert vào các bảng
	
		--MACV
		INSERT INTO MACV (MA_CV, Chuc_Vu, Luong, Tro_Cap)
		VALUES
		('GD', 'GiamDoc', 20000000, 5000000),
		('PD', 'PhoGiamDoc', 14000000, 3000000),
		('QL', 'QuanLy', 10000000, 2000000),
		('NV', 'NhanVien', 5000000, 1000000);
	
		--LINHKIEN
			-- CPU
			INSERT INTO LINHKIEN VALUES 
			('CPU01', 'Intel i5-12400F', 'CHIP', 'Intel', 4200000),
			('CPU02', 'Intel i7-12700K', 'CHIP', 'Intel', 8500000),
			('CPU03', 'AMD Ryzen 5 5600X', 'CHIP', 'AMD', 5200000),
			('CPU04', 'AMD Ryzen 7 5800X', 'CHIP', 'AMD', 8500000),
			('CPU05', 'Intel i3-12100F', 'CHIP', 'Intel', 2800000),
			('CPU06', 'AMD Ryzen 3 4100', 'CHIP', 'AMD', 2500000),
			('CPU07', 'Intel i9-13900K', 'CHIP', 'Intel', 13000000),
			('CPU08', 'AMD Ryzen 9 7950X', 'CHIP', 'AMD', 15000000);

			-- GPU
			INSERT INTO LINHKIEN VALUES 
			('GPU01', 'RTX 3060', 'GPU', 'NVIDIA', 9000000),
			('GPU02', 'RTX 3070', 'GPU', 'NVIDIA', 12000000),
			('GPU03', 'RTX 4060', 'GPU', 'NVIDIA', 10000000),
			('GPU04', 'RX 6600', 'GPU', 'AMD', 7000000),
			('GPU05', 'RX 6700XT', 'GPU', 'AMD', 10000000),
			('GPU06', 'GTX 1650', 'GPU', 'NVIDIA', 4000000),
			('GPU07', 'RTX 3080', 'GPU', 'NVIDIA', 18000000),
			('GPU08', 'RX 6800XT', 'GPU', 'AMD', 15000000);

			-- MAIN
			INSERT INTO LINHKIEN VALUES 
			('MAIN1', 'ASUS B660M', 'MAIN', 'ASUS', 3500000),
			('MAIN2', 'MSI B550', 'MAIN', 'MSI', 3000000),
			('MAIN3', 'Gigabyte B450', 'MAIN', 'Gigabyte', 2500000),
			('MAIN4', 'ASROCK B460M', 'MAIN', 'ASROCK', 2700000),
			('MAIN5', 'ASUS Z690', 'MAIN', 'ASUS', 6000000);

			-- RAM
			INSERT INTO LINHKIEN VALUES 
			('RAM01', 'Corsair Vengeance 8GB', 'RAM', 'Corsair', 800000),
			('RAM02', 'G.Skill 16GB', 'RAM', 'G.Skill', 1600000),
			('RAM03', 'Kingston 8GB', 'RAM', 'Kingston', 750000),
			('RAM04', 'ADATA 16GB', 'RAM', 'ADATA', 1500000),
			('RAM05', 'Teamgroup 8GB', 'RAM', 'Team', 700000),
			('RAM06', 'Corsair 32GB', 'RAM', 'Corsair', 3200000),
			('RAM07', 'Kingston 32GB', 'RAM', 'Kingston', 3100000),
			('RAM08', 'G.Skill 32GB', 'RAM', 'G.Skill', 3300000);

			-- SSD
			INSERT INTO LINHKIEN VALUES 
			('SSD01', 'Samsung 980 500GB', 'SSD', 'Samsung', 1500000),
			('SSD02', 'WD SN570 1TB', 'SSD', 'Western Digital', 2200000),
			('SSD03', 'Crucial P3 500GB', 'SSD', 'Crucial', 1300000),
			('SSD04', 'Kingston NV1 1TB', 'SSD', 'Kingston', 2100000),
			('SSD05', 'ADATA XPG 512GB', 'SSD', 'ADATA', 1400000);

			-- HDD
			INSERT INTO LINHKIEN VALUES 
			('HDD01', 'WD Blue 1TB', 'HDD', 'Western Digital', 1100000),
			('HDD02', 'Seagate Barracuda 1TB', 'HDD', 'Seagate', 1050000);

			-- PSU
			INSERT INTO LINHKIEN VALUES 
			('PSU01', 'Corsair 550W', 'PSU', 'Corsair', 1000000),
			('PSU02', 'Cooler Master 650W', 'PSU', 'Cooler Master', 1200000),
			('PSU03', 'Seasonic 750W', 'PSU', 'Seasonic', 1800000),
			('PSU04', 'Gigabyte 600W', 'PSU', 'Gigabyte', 1100000),
			('PSU05', 'MSI 500W', 'PSU', 'MSI', 950000),
			('PSU06', 'FSP 550W', 'PSU', 'FSP', 1050000),
			('PSU07', 'EVGA 600W', 'PSU', 'EVGA', 1150000),
			('PSU08', 'Xigmatek 650W', 'PSU', 'Xigmatek', 1000000);

			-- MH (Màn hình)
			INSERT INTO LINHKIEN VALUES 
			('MH01', 'ASUS 24 inch', 'MANHINH', 'ASUS', 3200000),
			('MH02', 'Samsung 27 inch', 'MANHINH', 'Samsung', 4500000),
			('MH03', 'LG 24 inch', 'MANHINH', 'LG', 3100000),
			('MH04', 'AOC 27 inch', 'MANHINH', 'AOC', 4000000),
			('MH05', 'MSI 24 inch', 'MANHINH', 'MSI', 3300000);

			-- CASE
			INSERT INTO LINHKIEN VALUES 
			('CASE1', 'Vitra Vitra', 'CASE', 'Vitra', 900000),
			('CASE2', 'Xigmatek NYX 3F', 'CASE', 'Xigmatek', 950000),
			('CASE3', 'MSI MAG Forge', 'CASE', 'MSI', 1200000),
			('CASE4', 'Cooler Master Q300L', 'CASE', 'Cooler Master', 1000000),
			('CASE5', 'GIGABYTE C200', 'CASE', 'Gigabyte', 1100000);

			-- COOL (Tản nhiệt)
			INSERT INTO LINHKIEN VALUES 
			('COOL1', 'Cooler Master T400i', 'TANNHIET', 'Cooler Master', 600000),
			('COOL2', 'ID Cooling SE-224-XT', 'TANNHIET', 'ID Cooling', 650000),
			('COOL3', 'Noctua NH-U12S', 'TANNHIET', 'Noctua', 1200000),
			('COOL4', 'Deepcool Gammaxx 400', 'TANNHIET', 'Deepcool', 550000),
			('COOL5', 'Thermaltake UX200', 'TANNHIET', 'Thermaltake', 700000);

			-- PK (Phụ kiện)
			INSERT INTO LINHKIEN VALUES 
			('PK01', 'Chuột Logitech G102', 'CHUOT', 'Logitech', 500000),
			('PK02', 'Bàn phím DareU EK1280', 'BANPHIM', 'DareU', 600000),
			('PK03', 'Tai nghe Razer Kraken', 'TAINGHE', 'Razer', 1500000),
			('PK04', 'Bàn di chuột ASUS', 'PHUKIEN', 'ASUS', 150000),
			('PK05', 'USB Kingston 32GB', 'PHUKIEN', 'Kingston', 250000),
			('PK06', 'Chuột không dây Logitech', 'CHUOT', 'Logitech', 550000),
			('PK07', 'Bàn phím cơ Akko 3068', 'BANPHIM', 'Akko', 1800000),
			('PK08', 'Loa Logitech Z120', 'PHUKIEN', 'Logitech', 400000),
			('PK09', 'Webcam A4Tech PK-910H', 'PHUKIEN', 'A4Tech', 900000),
			('PK10', 'Adapter chuyển HDMI', 'PHUKIEN', 'UGREEN', 200000);
	
		--XHCT
		INSERT INTO XHCT (MA_CT, Hang_XL, Uu_Dai)
		VALUES 
		('ELI', 'Elite Customer', 'Giam 15%'),
		('PRE', 'Premium Customer', 'Giam 10%'),
		('MEM', 'Member', 'Giam 8%'),
		('POT', 'Potential Customer', 'Giam 5%'),
		('NEW', 'Newbie', '');
	
		--KHACHHANG
		INSERT INTO KHACHHANG (MA_KH, Ho_Va_Ten_KH, Gioi_Tinh, Ngay_Sinh, Dia_Chi, SDT)
		VALUES
		('KH001', 'Nguyen Thi Lan', 'Nu', '1990-05-10', '123 Duong Le Loi, Quan 1, TP.HCM', '0123456789'),
		('KH002', 'Pham Minh Tu', 'Nam', '1985-08-15', '456 Duong Nguyen Thi Minh Khai, Quan 2, TP.HCM', '0987654321'),
		('KH003', 'Tran Thi Mai', 'Nu', '1992-12-20', '789 Duong Hai Ba Trung, Quan 3, TP.HCM', '0912345678'),
		('KH004', 'Hoang Thanh Son', 'Nam', '1980-03-25', '101 Duong Cach Mang Thang Tam, Quan 4, TP.HCM', '0976543210'),
		('KH005', 'Le Minh Tu', 'Nam', '1995-07-30', '202 Duong Pham Ngoc Thach, Quan 5, TP.HCM', '0911112222'),
		('KH006', 'Vu Thi Lan', 'Nu', '1998-11-05', '303 Duong Nguyen Trai, Quan 6, TP.HCM', '0933445566');
	
		--NHANSU
		INSERT INTO NHANSU (MA_NS, Ho_Va_Ten, Gioi_Tinh, Ngay_Sinh, Ngay_Vao_Lam)
		VALUES
		('GD001', 'Nguyen Thi Mai', 'Nu', '1990-02-10', '2015-01-01'),
		('PD001', 'Pham Minh Hoang', 'Nam', '1985-05-15', '2016-06-01'),
		('QL001', 'Tran Thi Lan', 'Nu', '1992-08-25', '2019-03-10'),
		('QL002', 'Le Thanh Son', 'Nam', '1988-12-30', '2021-07-15'),
		('NV001', 'Vu Thi Lan', 'Nu', '1995-04-05', '2022-02-18'),
		('NV002', 'Hoang Minh Tuan', 'Nam', '1983-06-18', '2022-02-18'),
		('NV003', 'Nguyen Hong Anh', 'Nu', '1980-11-23', '2022-02-18'),
		('NV004', 'Tran Hoang Son', 'Nam', '1978-03-10', '2022-02-18'),
		('NV005', 'Pham Minh Kien', 'Nam', '1990-01-25', '2022-02-18');
	
		--CTHD
		INSERT INTO CTHD (MA_HD, MA_LK, MA_KH, MA_NV, Ngay_Xuat_HD, So_Luong)
		VALUES 
		('HD01', 'CPU01', 'KH001', 'NV001', '2025-04-01', 1),
		('HD02', 'GPU02', 'KH002', 'NV002', '2025-04-02', 1),
		('HD03', 'RAM03', 'KH003', 'NV003', '2025-04-03', 2),
		('HD04', 'SSD04', 'KH004', 'NV004', '2025-04-04', 1),
		('HD05', 'PSU05', 'KH005', 'NV005', '2025-04-05', 1),
		('HD06', 'CPU02', 'KH001', 'NV001', '2025-04-06', 1),
		('HD07', 'GPU03', 'KH006', 'NV002', '2025-04-07', 1),
		('HD08', 'RAM04', 'KH003', 'NV003', '2025-04-08', 2),
		('HD09', 'SSD05', 'KH006', 'NV004', '2025-04-09', 1),
		('HD10', 'PSU06', 'KH005', 'NV005', '2025-04-10', 1)