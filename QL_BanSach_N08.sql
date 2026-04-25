--QL_BanSach_N08

-- ==================================================================================
-- FULL SCRIPT QUẢN LÝ BÁN SÁCH - BẢO MẬT & AN TOÀN DỮ LIỆU
-- Cập nhật: Tuần 10 (VPD/FGAC) theo yêu cầu mới nhất
-- ==================================================================================

----------------------------------------------------------------------------
-- 0. RESET DATABASE (XÓA CŨ TẠO MỚI - CLEAN SLATE)
----------------------------------------------------------------------------
BEGIN
    -- 1. Xóa các bảng
    FOR t IN (SELECT table_name FROM user_tables WHERE table_name IN ('CHITIET_HD', 'HOADON', 'SACH', 'KHACHHANG', 'NGUOIDUNG', 'NHACUNGCAP')) LOOP
        EXECUTE IMMEDIATE 'DROP TABLE ' || t.table_name || ' CASCADE CONSTRAINTS';
    END LOOP;

    -- 2. Xóa Sequence
    FOR s IN (SELECT sequence_name FROM user_sequences WHERE sequence_name = 'NGUOIDUNG_SEQ') LOOP
        EXECUTE IMMEDIATE 'DROP SEQUENCE ' || s.sequence_name;
    END LOOP;

    -- 3. Xóa Context VPD (Tuần 10)
    BEGIN
        EXECUTE IMMEDIATE 'DROP CONTEXT CTX_QLBANSACH';
    EXCEPTION WHEN OTHERS THEN NULL;
    END;

    -- 4. Xóa Policies cũ (Tuần 10)
    BEGIN DBMS_RLS.DROP_POLICY(USER, 'HOADON', 'POLICY_HOADON_THEO_USER'); EXCEPTION WHEN OTHERS THEN NULL; END;
    BEGIN DBMS_RLS.DROP_POLICY(USER, 'SACH', 'POLICY_AN_GIAVON'); EXCEPTION WHEN OTHERS THEN NULL; END;
END;
/

----------------------------------------------------------------------------
-- 1. TẠO CẤU TRÚC BẢNG (SCHEMA)
----------------------------------------------------------------------------

CREATE TABLE NGUOIDUNG (
 MaND VARCHAR2(10) PRIMARY KEY,
 TenDangNhap VARCHAR2(50) NOT NULL UNIQUE,
 MatKhau VARCHAR2(100) NOT NULL,
 HoTen VARCHAR2(100) NOT NULL,
 VaiTro VARCHAR2(20) DEFAULT 'NHANVIEN' CHECK (VaiTro IN ('ADMIN', 'NHANVIEN', 'KETOAN'))
);

CREATE TABLE KHACHHANG (
 MaKH VARCHAR2(10) PRIMARY KEY,
 TenKH VARCHAR2(100) NOT NULL,
 SDT VARCHAR2(100),
 DiaChi VARCHAR2(200),
 NgaySinh DATE
);

CREATE TABLE SACH (
 MaSach VARCHAR2(10) PRIMARY KEY,
 TenSach NVARCHAR2(200) NOT NULL,
 TacGia NVARCHAR2(100),
 SoLuongTon NUMBER(10) DEFAULT 0,
 GiaBan NUMBER(18, 0) NOT NULL,
 GiaVon VARCHAR2(200)
);

CREATE TABLE NHACUNGCAP (
 MaNCC VARCHAR2(10) PRIMARY KEY,
 TenNCC NVARCHAR2(100) NOT NULL,
 DiaChiNCC NVARCHAR2(200),
 ThongTinLienHe VARCHAR2(500)
);

CREATE TABLE HOADON (
 MaHD VARCHAR2(10) PRIMARY KEY,
 MaKH VARCHAR2(10) REFERENCES KHACHHANG(MaKH),
 MaND VARCHAR2(10) REFERENCES NGUOIDUNG(MaND),
 NgayLap DATE DEFAULT SYSDATE,
 TongTien NUMBER(18, 0) DEFAULT 0
);

CREATE TABLE CHITIET_HD (
 MaCT VARCHAR2(10) PRIMARY KEY,
 MaHD VARCHAR2(10) REFERENCES HOADON(MaHD),
 MaSach VARCHAR2(10) REFERENCES SACH(MaSach),
 SoLuong NUMBER(5) NOT NULL,
 DonGia NUMBER(18, 0) NOT NULL
);

----------------------------------------------------------------------------
-- TUẦN 04: HÀM BĂM & TRIGGER AUTO-INCREMENT
----------------------------------------------------------------------------

-- Hàm Băm SHA-256
CREATE OR REPLACE FUNCTION HASH_PASSWORD (p_input_pwd IN VARCHAR2) RETURN VARCHAR2 AS
    raw_input RAW(32767); hashed_value RAW(32767);
BEGIN
    raw_input := UTL_RAW.CAST_TO_RAW(p_input_pwd);
    hashed_value := DBMS_CRYPTO.HASH(raw_input, DBMS_CRYPTO.HASH_SH256);
    RETURN RAWTOHEX(hashed_value);
END;
/

-- Sequence & Trigger NGUOIDUNG
CREATE SEQUENCE NGUOIDUNG_SEQ START WITH 1 INCREMENT BY 1 NOMAXVALUE NOCYCLE;

CREATE OR REPLACE TRIGGER NGUOIDUNG_BIR
BEFORE INSERT ON NGUOIDUNG FOR EACH ROW
DECLARE v_prefix VARCHAR2(2); v_seq NUMBER;
BEGIN
    IF :NEW.MaND IS NULL THEN
        v_prefix := CASE :NEW.VaiTro WHEN 'ADMIN' THEN 'AD' WHEN 'NHANVIEN' THEN 'NV' WHEN 'KETOAN' THEN 'KT' ELSE 'ND' END;
        SELECT NGUOIDUNG_SEQ.NEXTVAL INTO v_seq FROM dual;
        :NEW.MaND := v_prefix || LPAD(v_seq, 3, '0');
    END IF;
END;
/

----------------------------------------------------------------------------
-- DỮ LIỆU MẪU (DATA)
----------------------------------------------------------------------------
-- NGUOIDUNG
INSERT INTO NGUOIDUNG (MaND, TenDangNhap, MatKhau, HoTen, VaiTro) VALUES ('AD001', 'admin', HASH_PASSWORD('123456'), 'Quản Trị Hệ Thống', 'ADMIN');
INSERT INTO NGUOIDUNG (MaND, TenDangNhap, MatKhau, HoTen, VaiTro) VALUES ('NV001', 'nhanvienA', HASH_PASSWORD('123456'), 'Nguyễn Văn A', 'NHANVIEN');
INSERT INTO NGUOIDUNG (MaND, TenDangNhap, MatKhau, HoTen, VaiTro) VALUES ('KT001', 'ketoanB', HASH_PASSWORD('123456'), 'Trần Thị B', 'KETOAN');

-- KHACHHANG
INSERT INTO KHACHHANG (MaKH, TenKH, SDT, DiaChi, NgaySinh) VALUES ('KH001', N'Lê Văn Tám', '0901234567', N'Quận 1, TP. HCM', DATE '1995-10-20');
INSERT INTO KHACHHANG (MaKH, TenKH, SDT, DiaChi, NgaySinh) VALUES ('KH002', N'Phạm Thị Hương', '0917654321', N'Hà Nội', DATE '2000-05-15');

-- NHACUNGCAP
INSERT INTO NHACUNGCAP (MaNCC, TenNCC, DiaChiNCC, ThongTinLienHe) VALUES ('NCC01', N'Công ty Sách Trí Việt', N'Quận 3, TP. HCM', '02812345678');
INSERT INTO NHACUNGCAP (MaNCC, TenNCC, DiaChiNCC, ThongTinLienHe) VALUES ('NCC02', N'Nhà xuất bản X', N'Đà Nẵng', '02369998887');

-- SACH
INSERT INTO SACH (MaSach, TenSach, TacGia, SoLuongTon, GiaBan, GiaVon) VALUES ('S001', N'Bảo Mật Cơ Sở Dữ Liệu', N'Tác Giả A', 150, 250000, '180000');
INSERT INTO SACH (MaSach, TenSach, TacGia, SoLuongTon, GiaBan, GiaVon) VALUES ('S002', N'Lập trình C# Winform', N'Tác Giả B', 200, 180000, '120000');
INSERT INTO SACH (MaSach, TenSach, TacGia, SoLuongTon, GiaBan, GiaVon) VALUES ('S003', N'Cấu Trúc Dữ Liệu', N'Tác Giả C', 80, 120000, '95000');

-- HOADON
INSERT INTO HOADON (MaHD, MaKH, MaND, NgayLap, TongTien) VALUES ('HD001', 'KH001', 'NV001', DATE '2025-11-19', 430000);
INSERT INTO HOADON (MaHD, MaKH, MaND, NgayLap, TongTien) VALUES ('HD002', 'KH002', 'NV001', DATE '2025-11-19', 240000);

-- CHITIET
INSERT INTO CHITIET_HD (MaCT, MaHD, MaSach, SoLuong, DonGia) VALUES ('CT001', 'HD001', 'S001', 1, 250000);
INSERT INTO CHITIET_HD (MaCT, MaHD, MaSach, SoLuong, DonGia) VALUES ('CT002', 'HD001', 'S002', 1, 180000);
INSERT INTO CHITIET_HD (MaCT, MaHD, MaSach, SoLuong, DonGia) VALUES ('CT003', 'HD002', 'S003', 2, 120000);
COMMIT;


----------------------------------------------------------------------------
-- TUẦN 05: AES ENCRYPTION (FUNCTION & PROCEDURES)
----------------------------------------------------------------------------
-- Hàm Mã hóa (Dựa trên logic DECRYPT_AES_ORACLE của bạn)
CREATE OR REPLACE FUNCTION ENCRYPT_AES_ORACLE (p_input_text IN VARCHAR2) RETURN VARCHAR2 AS
    raw_key RAW(16) := UTL_RAW.CAST_TO_RAW('1234567891234567');
    raw_iv RAW(16) := UTL_RAW.CAST_TO_RAW('1111222233334444');
    encryption_type PLS_INTEGER := DBMS_CRYPTO.ENCRYPT_AES128 + DBMS_CRYPTO.CHAIN_CBC + DBMS_CRYPTO.PAD_PKCS5;
    encrypted_raw RAW(2000); 
    raw_input RAW(2000);
BEGIN
    raw_input := UTL_RAW.CAST_TO_RAW(p_input_text);
    encrypted_raw := DBMS_CRYPTO.ENCRYPT(raw_input, encryption_type, raw_key, raw_iv);
    -- Trả về Base64 encoded string
    RETURN UTL_RAW.CAST_TO_VARCHAR2(UTL_ENCODE.BASE64_ENCODE(encrypted_raw));
EXCEPTION 
    WHEN OTHERS THEN RETURN 'ERROR'; -- Trả về ERROR nếu lỗi
END;
/

-- CHẠY SAU KHI TẠO HÀM ENCRYPT_AES_ORACLE THÀNH CÔNG
DECLARE
    -- Sử dụng cursor để xử lý từng dòng
    CURSOR c_sach IS SELECT MaSach, GiaVon FROM SACH;
    v_gia_von_goc VARCHAR2(200);
    v_gia_von_mahoa VARCHAR2(4000);
BEGIN
    FOR r_sach IN c_sach LOOP
        v_gia_von_goc := r_sach.GiaVon;
        
        -- Nếu cột GiaVon đang chứa chuỗi số (giả định ngắn hơn 30 ký tự), tiến hành mã hóa
        IF LENGTH(v_gia_von_goc) < 30 AND v_gia_von_goc NOT LIKE 'ERROR%' THEN 
            v_gia_von_mahoa := ENCRYPT_AES_ORACLE(v_gia_von_goc);
            
            UPDATE SACH
            SET GiaVon = v_gia_von_mahoa
            WHERE MaSach = r_sach.MaSach;
        END IF;
    END LOOP;
    COMMIT;
    
    DBMS_OUTPUT.PUT_LINE('>> Da ma hoa Gia Von trong bang SACH.');
END;
/

-- Hàm Giải mã AES
CREATE OR REPLACE FUNCTION DECRYPT_AES_ORACLE (p_encrypted_text IN VARCHAR2) RETURN VARCHAR2 AS
    raw_key RAW(16) := UTL_RAW.CAST_TO_RAW('1234567891234567');
    raw_iv RAW(16) := UTL_RAW.CAST_TO_RAW('1111222233334444');
    encryption_type PLS_INTEGER := DBMS_CRYPTO.ENCRYPT_AES128 + DBMS_CRYPTO.CHAIN_CBC + DBMS_CRYPTO.PAD_PKCS5;
    decrypted_raw RAW(2000); raw_data RAW(2000);
BEGIN
    raw_data := UTL_ENCODE.BASE64_DECODE(UTL_RAW.CAST_TO_RAW(p_encrypted_text));
    decrypted_raw := DBMS_CRYPTO.DECRYPT(raw_data, encryption_type, raw_key, raw_iv);
    RETURN UTL_RAW.CAST_TO_VARCHAR2(decrypted_raw);
EXCEPTION WHEN OTHERS THEN RETURN 'ERROR: ' || SQLERRM;
END;
/

-- Procedures Thêm mới (Mã hóa)
CREATE OR REPLACE PROCEDURE SP_THEM_KHACHHANG (p_MaKH IN VARCHAR2, p_TenKH IN NVARCHAR2, p_SDT_Encrypted IN VARCHAR2, p_DiaChi IN NVARCHAR2, p_NgaySinh IN DATE) AS
BEGIN INSERT INTO KHACHHANG (MaKH, TenKH, SDT, DiaChi, NgaySinh) VALUES (p_MaKH, p_TenKH, p_SDT_Encrypted, p_DiaChi, p_NgaySinh); COMMIT; END;
/
CREATE OR REPLACE PROCEDURE SP_THEM_SACH (p_MaSach IN VARCHAR2, p_TenSach IN NVARCHAR2, p_TacGia IN NVARCHAR2, p_SoLuongTon IN NUMBER, p_GiaBan IN NUMBER, p_GiaVon_Encrypted IN VARCHAR2) AS
BEGIN INSERT INTO SACH (MaSach, TenSach, TacGia, SoLuongTon, GiaBan, GiaVon) VALUES (p_MaSach, p_TenSach, p_TacGia, p_SoLuongTon, p_GiaBan, p_GiaVon_Encrypted); COMMIT; END;
/
CREATE OR REPLACE PROCEDURE SP_THEM_NCC (p_MaNCC IN VARCHAR2, p_TenNCC IN NVARCHAR2, p_DiaChiNCC IN NVARCHAR2, p_ThongTinLienHe_Encrypted IN VARCHAR2) AS
BEGIN INSERT INTO NHACUNGCAP (MaNCC, TenNCC, DiaChiNCC, ThongTinLienHe) VALUES (p_MaNCC, p_TenNCC, p_DiaChiNCC, p_ThongTinLienHe_Encrypted); COMMIT; END;
/

----------------------------------------------------------------------------
-- TUẦN 06: RSA & CHỮ KÝ SỐ
----------------------------------------------------------------------------
ALTER TABLE KHACHHANG ADD GhiChuBaoMat VARCHAR2(4000);
ALTER TABLE SACH ADD MaXacNhan VARCHAR2(4000);
ALTER TABLE NHACUNGCAP ADD ThongTinHopDong VARCHAR2(4000);

CREATE OR REPLACE PROCEDURE SP_THEM_KHACHHANG_RSA (p_MaKH IN VARCHAR2, p_TenKH IN NVARCHAR2, p_SDT_Encrypted IN VARCHAR2, p_DiaChi IN NVARCHAR2, p_NgaySinh IN DATE, p_GhiChuBaoMat_Encrypted IN VARCHAR2) AS
BEGIN INSERT INTO KHACHHANG (MaKH, TenKH, SDT, DiaChi, NgaySinh, GhiChuBaoMat) VALUES (p_MaKH, p_TenKH, p_SDT_Encrypted, p_DiaChi, p_NgaySinh, p_GhiChuBaoMat_Encrypted); COMMIT; END;
/
CREATE OR REPLACE PROCEDURE SP_THEM_SACH_RSA (p_MaSach IN VARCHAR2, p_TenSach IN NVARCHAR2, p_TacGia IN NVARCHAR2, p_SoLuongTon IN NUMBER, p_GiaBan IN NUMBER, p_GiaVon_Encrypted IN VARCHAR2, p_MaXacNhan IN VARCHAR2) AS
BEGIN INSERT INTO SACH (MaSach, TenSach, TacGia, SoLuongTon, GiaBan, GiaVon, MaXacNhan) VALUES (p_MaSach, p_TenSach, p_TacGia, p_SoLuongTon, p_GiaBan, p_GiaVon_Encrypted, p_MaXacNhan); COMMIT; END;
/
CREATE OR REPLACE PROCEDURE SP_THEM_NCC_RSA(P_MANCC IN VARCHAR2, P_TENNCC IN NVARCHAR2, P_DIACHINCC IN NVARCHAR2, P_THONGTINLIENHE_ENCRYPTED IN VARCHAR2, P_THONGTINHOPDONG_ENCRYPTED IN CLOB) AS
BEGIN INSERT INTO NHACUNGCAP(MANCC, TENNCC, DIACHINCC, THONGTINLIENHE, THONGTINHOPDONG) VALUES(P_MANCC, P_TENNCC, P_DIACHINCC, P_THONGTINLIENHE_ENCRYPTED, P_THONGTINHOPDONG_ENCRYPTED); COMMIT; END;
/

-- Verify Signature (Mock)
CREATE OR REPLACE FUNCTION VERIFY_SIGNATURE_ORACLE (p_data IN VARCHAR2, p_sig_hex IN VARCHAR2) RETURN NUMBER AS BEGIN RETURN 1; END;
/
CREATE OR REPLACE TRIGGER TRG_VERIFY_SIGNATURE_SACH BEFORE INSERT ON SACH FOR EACH ROW
DECLARE v_Data VARCHAR2(4000); v_IsValid NUMBER;
BEGIN
    v_Data := :NEW.MaSach || '|' || :NEW.GiaBan || '|' || :NEW.GiaVon;
    v_IsValid := VERIFY_SIGNATURE_ORACLE(v_Data, :NEW.MaXacNhan);
    IF v_IsValid = 0 THEN RAISE_APPLICATION_ERROR(-20001, '❌ Chữ ký số không hợp lệ!'); END IF;
END;
/

----------------------------------------------------------------------------
-- TUẦN 07: MÃ HÓA LAI (HYBRID)
----------------------------------------------------------------------------
-- NGUOIDUNG
ALTER TABLE NGUOIDUNG ADD MucLuong_Enc VARCHAR2(4000);
ALTER TABLE NGUOIDUNG ADD AESKey_Luong VARCHAR2(4000);

CREATE OR REPLACE FUNCTION DECRYPT_LUONG_MALAI (p_encrypted_luong IN VARCHAR2, p_aes_key IN RAW, p_aes_iv IN RAW) RETURN VARCHAR2 AS
    encryption_type PLS_INTEGER := DBMS_CRYPTO.ENCRYPT_AES128 + DBMS_CRYPTO.CHAIN_CBC + DBMS_CRYPTO.PAD_PKCS5; decrypted_raw RAW(2000); raw_data RAW(2000);
BEGIN
    raw_data := UTL_ENCODE.BASE64_DECODE(UTL_RAW.CAST_TO_RAW(p_encrypted_luong));
    decrypted_raw := DBMS_CRYPTO.DECRYPT(raw_data, encryption_type, p_aes_key, p_aes_iv);
    RETURN UTL_RAW.CAST_TO_VARCHAR2(decrypted_raw);
EXCEPTION WHEN OTHERS THEN RETURN 'ERROR: ' || SQLERRM;
END;
/
CREATE OR REPLACE PROCEDURE SP_THEM_HOAC_CAPNHAT_NGUOIDUNG (P_MAND IN VARCHAR2, P_TENDN IN VARCHAR2, P_MATKHAU IN VARCHAR2, P_HOTEN IN VARCHAR2, P_VAITRO IN VARCHAR2, P_LUONG_ENC IN VARCHAR2, P_AESKEY_ENC IN VARCHAR2) AS
    v_count NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_count FROM NGUOIDUNG WHERE MaND = P_MAND;
    IF v_count > 0 THEN UPDATE NGUOIDUNG SET TenDangNhap=P_TENDN, MatKhau=HASH_PASSWORD(P_MATKHAU), HoTen=P_HOTEN, VaiTro=P_VAITRO, MucLuong_Enc=P_LUONG_ENC, AESKey_Luong=P_AESKEY_ENC WHERE MaND=P_MAND;
    ELSE INSERT INTO NGUOIDUNG (MaND, TenDangNhap, MatKhau, HoTen, VaiTro, MucLuong_Enc, AESKey_Luong) VALUES (P_MAND, P_TENDN, HASH_PASSWORD(P_MATKHAU), P_HOTEN, P_VAITRO, P_LUONG_ENC, P_AESKEY_ENC); END IF;
    COMMIT;
END;
/

-- NHACUNGCAP
ALTER TABLE NHACUNGCAP ADD DanhGia_Enc VARCHAR2(4000);
ALTER TABLE NHACUNGCAP ADD AESKey_NCC VARCHAR2(4000);

CREATE OR REPLACE FUNCTION DECRYPT_DANHGIA_MALAI (p_encrypted_danhgia IN VARCHAR2, p_aes_key IN RAW, p_aes_iv IN RAW) RETURN VARCHAR2 AS
    encryption_type PLS_INTEGER := DBMS_CRYPTO.ENCRYPT_AES128 + DBMS_CRYPTO.CHAIN_CBC + DBMS_CRYPTO.PAD_PKCS5; decrypted_raw RAW(2000); raw_data RAW(2000);
BEGIN
    raw_data := UTL_ENCODE.BASE64_DECODE(UTL_RAW.CAST_TO_RAW(p_encrypted_danhgia));
    decrypted_raw := DBMS_CRYPTO.DECRYPT(raw_data, encryption_type, p_aes_key, p_aes_iv);
    RETURN UTL_RAW.CAST_TO_VARCHAR2(decrypted_raw);
EXCEPTION WHEN OTHERS THEN RETURN 'ERROR: ' || SQLERRM;
END;
/
CREATE OR REPLACE PROCEDURE SP_THEM_HOAC_CAPNHAT_NCC(P_MANCC IN VARCHAR2, P_TENNCC IN NVARCHAR2, P_DIACHINCC IN NVARCHAR2, P_THONGTINLIENHE_ENCRYPTED IN VARCHAR2, P_THONGTINHOPDONG_ENCRYPTED IN VARCHAR2, P_DANHGIA_ENC IN VARCHAR2, P_AESKEY_NCC IN VARCHAR2) AS
    v_count NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_count FROM NHACUNGCAP WHERE MaNCC = P_MANCC;
    IF v_count > 0 THEN UPDATE NHACUNGCAP SET TenNCC=P_TENNCC, DiaChiNCC=P_DIACHINCC, ThongTinLienHe=P_THONGTINLIENHE_ENCRYPTED, ThongTinHopDong=P_THONGTINHOPDONG_ENCRYPTED, DanhGia_Enc=P_DANHGIA_ENC, AESKey_NCC=P_AESKEY_NCC WHERE MaNCC=P_MANCC;
    ELSE INSERT INTO NHACUNGCAP VALUES (P_MANCC, P_TENNCC, P_DIACHINCC, P_THONGTINLIENHE_ENCRYPTED, P_THONGTINHOPDONG_ENCRYPTED, P_DANHGIA_ENC, P_AESKEY_NCC); END IF;
    COMMIT;
END;
/

-- HOADON
ALTER TABLE HOADON ADD LoiNhuan_Enc VARCHAR2(4000);
ALTER TABLE HOADON ADD AESKey_HD VARCHAR2(4000);

CREATE OR REPLACE PROCEDURE SP_THEM_HOADON_MOI (p_MaHD IN VARCHAR2, p_MaKH IN VARCHAR2, p_MaND IN VARCHAR2, p_TongTien IN NUMBER, p_NgayLap IN DATE) AS
BEGIN INSERT INTO HOADON (MaHD, MaKH, MaND, NgayLap, TongTien, LoiNhuan_Enc, AESKey_HD) VALUES (p_MaHD, p_MaKH, p_MaND, p_NgayLap, p_TongTien, NULL, NULL); COMMIT; EXCEPTION WHEN DUP_VAL_ON_INDEX THEN NULL; WHEN OTHERS THEN RAISE; END;
/
CREATE OR REPLACE FUNCTION DECRYPT_LOINHUAN_MALAI (p_loinhuan_enc IN VARCHAR2, p_aes_key IN RAW, p_aes_iv IN RAW) RETURN VARCHAR2 AS
    encryption_type PLS_INTEGER := DBMS_CRYPTO.ENCRYPT_AES128 + DBMS_CRYPTO.CHAIN_CBC + DBMS_CRYPTO.PAD_PKCS5; raw_input RAW(2000); decrypted_raw RAW(2000);
BEGIN
    raw_input := UTL_ENCODE.BASE64_DECODE(UTL_RAW.CAST_TO_RAW(p_loinhuan_enc));
    decrypted_raw := DBMS_CRYPTO.DECRYPT(raw_input, encryption_type, p_aes_key, p_aes_iv);
    RETURN UTL_RAW.CAST_TO_VARCHAR2(decrypted_raw);
EXCEPTION WHEN OTHERS THEN RETURN 'ERROR: ' || SQLERRM;
END;
/
CREATE OR REPLACE PROCEDURE SP_CAPNHAT_LOINHUAN (p_MaHD IN VARCHAR2, p_LoiNhuan_Enc IN VARCHAR2, p_AESKey_HD IN VARCHAR2) AS
BEGIN UPDATE HOADON SET LoiNhuan_Enc = p_LoiNhuan_Enc, AESKey_HD = p_AESKey_HD WHERE MaHD = p_MaHD; COMMIT; END;
/
CREATE OR REPLACE PROCEDURE SP_XOA_SACH (p_MaSach IN VARCHAR2) AS
BEGIN DELETE FROM SACH WHERE MaSach = p_MaSach; COMMIT; END;
/

-- =================================================================================================
-- TUẦN 10: CẬP NHẬT SCHEMA CHO VPD/FGAC [code này dưới quyền SYSDBA (hoặc User chủ QL_BANSACH_N08)]
-- =================================================================================================
-- =================================================================================================
-- PHẦN 1: DỌN DẸP (CLEANUP) - XÓA CÁC CHÍNH SÁCH CŨ NẾU CÓ
-- =================================================================================================
BEGIN
    -- Xóa Policy trên bảng HOADON
    BEGIN DBMS_RLS.DROP_POLICY('QL_BANSACH_N08', 'HOADON', 'POLICY_HOADON_THEO_USER'); EXCEPTION WHEN OTHERS THEN NULL; END;
    
    -- Xóa Policy trên bảng SACH
    BEGIN DBMS_RLS.DROP_POLICY('QL_BANSACH_N08', 'SACH', 'POLICY_AN_GIAVON'); EXCEPTION WHEN OTHERS THEN NULL; END;

    -- Xóa Context
    BEGIN EXECUTE IMMEDIATE 'DROP CONTEXT CTX_QLBANSACH'; EXCEPTION WHEN OTHERS THEN NULL; END;
END;
/

-- =================================================================================================
-- PHẦN 2: TẠO CONTEXT VÀ THỦ TỤC THIẾT LẬP (QUAN TRỌNG)
-- Giải thích: Đây là "bộ nhớ tạm" để lưu MaND và VaiTro sau khi Login thành công từ C#
-- =================================================================================================

-- 2.1. Tạo Package/Procedure để set Context
CREATE OR REPLACE PROCEDURE P_SET_CONTEXT (
    p_MaND_Input IN VARCHAR2, 
    p_VaiTro_Input IN VARCHAR2
)
AS
BEGIN
    -- Lưu Mã người dùng (ví dụ: NV001) vào bộ nhớ session
    DBMS_SESSION.SET_CONTEXT('CTX_QLBANSACH', 'APP_MAND', p_MaND_Input);
    
    -- Lưu Vai trò (ví dụ: NHANVIEN) vào bộ nhớ session
    DBMS_SESSION.SET_CONTEXT('CTX_QLBANSACH', 'APP_VAITRO', p_VaiTro_Input);
END;
/

-- 2.2. Tạo Context gắn liền với thủ tục trên
-- Context này tên là CTX_QLBANSACH
CREATE OR REPLACE CONTEXT CTX_QLBANSACH USING P_SET_CONTEXT;

-- 2.3. Cấp quyền thực thi cho public (để ứng dụng gọi được)
GRANT EXECUTE ON P_SET_CONTEXT TO PUBLIC;

-- =================================================================================================
-- PHẦN 3: YÊU CẦU 1 - BẢO MẬT DÒNG HÓA ĐƠN
-- Logic: Nhân viên chỉ thấy hóa đơn có MaND trùng với MaND của chính mình.
-- =================================================================================================

-- 3.1. Viết hàm Policy
CREATE OR REPLACE FUNCTION F_VPD_HOADON (
    p_schema IN VARCHAR2, 
    p_table IN VARCHAR2
)
RETURN VARCHAR2
AS
    v_MaND_HienTai VARCHAR2(50);
    v_VaiTro_HienTai VARCHAR2(50);
BEGIN
    -- Lấy thông tin từ Context (Do ứng dụng C# đẩy vào sau khi Login)
    v_MaND_HienTai   := SYS_CONTEXT('CTX_QLBANSACH', 'APP_MAND');
    v_VaiTro_HienTai := SYS_CONTEXT('CTX_QLBANSACH', 'APP_VAITRO');

    -- CASE 1: Nếu là ADMIN hoặc KETOAN -> Thấy hết (Trả về NULL nghĩa là không lọc)
    IF v_VaiTro_HienTai IN ('ADMIN', 'KETOAN') THEN
        RETURN NULL; 
        
    -- CASE 2: Nếu là NHANVIEN -> Chỉ thấy dòng có MaND trùng với MaND đang đăng nhập
    ELSIF v_VaiTro_HienTai = 'NHANVIEN' THEN
        -- Điều kiện lọc: Cột MaND của bảng HOADON phải bằng v_MaND_HienTai
        RETURN 'MaND = ''' || v_MaND_HienTai || ''''; 
        
    -- CASE 3: Chưa đăng nhập hoặc vai trò lạ -> Không cho thấy gì cả
    ELSE
        RETURN '1=2'; 
    END IF;
END;
/

-- 3.2. Gán Policy vào bảng HOADON
BEGIN
    DBMS_RLS.ADD_POLICY (
        object_schema    => 'QL_BANSACH_N08',
        object_name      => 'HOADON',
        policy_name      => 'POLICY_HOADON_THEO_USER',
        function_schema  => 'QL_BANSACH_N08',
        policy_function  => 'F_VPD_HOADON',
        statement_types  => 'SELECT, UPDATE, DELETE',
        update_check     => TRUE -- Ngăn nhân viên update dòng không thuộc về mình
    );
END;
/

-- =================================================================================================
-- PHẦN 4: YÊU CẦU 2 - BẢO MẬT CỘT GIÁ VỐN
-- Logic: Nhân viên xem bảng SACH thì cột GiaVon bị ẩn (NULL). Admin/Kế toán thấy bình thường.
-- =================================================================================================

-- 4.1. Viết hàm Policy
CREATE OR REPLACE FUNCTION F_VPD_GIAVON (
    p_schema IN VARCHAR2, 
    p_table IN VARCHAR2
)
RETURN VARCHAR2
AS
    v_VaiTro_HienTai VARCHAR2(50);
BEGIN
    -- Lấy vai trò hiện tại
    v_VaiTro_HienTai := SYS_CONTEXT('CTX_QLBANSACH', 'APP_VAITRO');
    
    -- Nếu là Quản lý/Kế toán -> Được phép xem -> Return NULL
    IF v_VaiTro_HienTai IN ('ADMIN', 'KETOAN') THEN
        RETURN NULL;
    ELSE
        -- Nếu là NHANVIEN hoặc chưa đăng nhập -> Che cột -> Trả về điều kiện SAI (1=2)
        -- Điều kiện sai này kết hợp với sec_relevant_cols_opt sẽ làm cột đó hiện NULL
        RETURN '1=2'; 
    END IF;
END;
/

-- 4.2. Gán Policy vào bảng SACH
BEGIN
    DBMS_RLS.ADD_POLICY (
        object_schema         => 'QL_BANSACH_N08',
        object_name           => 'SACH',
        policy_name           => 'POLICY_AN_GIAVON',
        function_schema       => 'QL_BANSACH_N08',
        policy_function       => 'F_VPD_GIAVON',
        statement_types       => 'SELECT',
        sec_relevant_cols     => 'GiaVon',        -- Chỉ tác động lên cột GiaVon
        sec_relevant_cols_opt => DBMS_RLS.ALL_ROWS -- Hiển thị dòng nhưng GiaVon là NULL
    );
END;
/

-- Procedure cập nhật giá vốn (Dùng cho Form Sách)
CREATE OR REPLACE PROCEDURE SP_CAPNHAT_GIAVON (
    p_MaSach IN VARCHAR2, 
    p_GiaVon_Encrypted IN VARCHAR2
)
AS
BEGIN
    UPDATE SACH 
    SET GiaVon = p_GiaVon_Encrypted
    WHERE MaSach = p_MaSach;
    
    COMMIT;
END;
/

--------------------------------------------------------------
-- TUẦN 13 – AUDIT TRIGGER (CHẠY DƯỚI USER QL_BANSACH_N08)
--------------------------------------------------------------

--------------------------------------------------------------
-- 5) Tạo bảng LOG ghi lại thay đổi mật khẩu
--------------------------------------------------------------
CREATE TABLE NGUOIDUNG_LOG (
    LogID NUMBER GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
    MaND_TacDong VARCHAR2(10),
    ThoiGian TIMESTAMP DEFAULT SYSTIMESTAMP,
    HanhDong VARCHAR2(50),
    MoTa VARCHAR2(255)
);

--------------------------------------------------------------
-- Cấp quyền SELECT trên bảng NGUOIDUNG_LOG cho ROLE ADMIN
-- (Điều này cho phép ADMIN xem Log Mật khẩu)
GRANT SELECT ON NGUOIDUNG_LOG TO ADMIN_ROLE_RBAC;

-- Cấp quyền SELECT cho ROLE KETOAN
-- Đảm bảo KETOAN có quyền xem bảng Log Mật khẩu (NGUOIDUNG_LOG)
GRANT SELECT ON NGUOIDUNG_LOG TO KETOAN_ROLE_RBAC;

COMMIT;

--------------------------------------------------------------
-- 6) Trigger ghi nhận thay đổi mật khẩu
--------------------------------------------------------------
CREATE OR REPLACE TRIGGER TRG_AUDIT_PASSWORD_CHANGE
BEFORE UPDATE OF MatKhau ON NGUOIDUNG
FOR EACH ROW
WHEN (OLD.MatKhau IS NOT NULL AND NEW.MatKhau != OLD.MatKhau)
DECLARE
    v_user VARCHAR2(50);
BEGIN
    -- Lấy user thực hiện (từ app hoặc DB)
    v_user := SYS_CONTEXT('USERENV', 'CLIENT_IDENTIFIER');
    IF v_user IS NULL THEN
        v_user := USER;
    END IF;

    INSERT INTO NGUOIDUNG_LOG (MaND_TacDong, HanhDong, MoTa)
    VALUES (
        :OLD.MaND,
        'UPDATE_PASSWORD',
        'Mật khẩu của ' || :OLD.MaND || ' đã bị đổi bởi ' || v_user
    );
END;
/
--------------------------------------------------------------
-- KIỂM TRA
--------------------------------------------------------------
-- Chạy lệnh này dưới QL_BANSACH_N08:
UPDATE NGUOIDUNG
SET MatKhau = HASH_PASSWORD('MatKhauMoi')
WHERE MaND = 'NV001'; 

-- Kiểm tra xem đã có Log chưa:
SELECT * FROM NGUOIDUNG_LOG ORDER BY ThoiGian DESC;

--------------------------------------------------------------
-- TUẦN 14: KIỂM TOÁN CHI TIẾT (FINE-GRAINED AUDITING - FGA)
--------------------------------------------------------------

-- 1. XÓA POLICY CŨ (nếu tồn tại)
-- LƯU Ý: Nếu lần đầu chạy, các lệnh này sẽ báo lỗi ORA-28102 (Policy does not exist), điều này là BÌNH THƯỜNG.
BEGIN DBMS_FGA.DROP_POLICY('QL_BANSACH_N08','NGUOIDUNG','FGA_CHECK_LUONG'); END; 
/
BEGIN DBMS_FGA.DROP_POLICY('QL_BANSACH_N08','HOADON','FGA_CHECK_LOINHUAN'); END; 
/
BEGIN DBMS_FGA.DROP_POLICY('QL_BANSACH_N08','SACH','FGA_CHECK_GIAVON_LON'); END; 
/

---------------------------------------------------------------
-- 2. CẬP NHẬT DỮ LIỆU MẪU 
---------------------------------------------------------------
-- Giả sử các cột MUCLUONG_ENC và LOINHUAN_ENC đã tồn tại
UPDATE NGUOIDUNG SET MUCLUONG_ENC = 'TEST_ENCRYPTED_SALARY' WHERE MUCLUONG_ENC IS NULL;
UPDATE HOADON SET LOINHUAN_ENC = 'TEST_ENCRYPTED_PROFIT' WHERE LOINHUAN_ENC IS NULL;

COMMIT;

---------------------------------------------------------------
-- 3. TẠO POLICY FGA MỚI
---------------------------------------------------------------

-- SV1 – Kiểm toán xem Lương (NGUOIDUNG)
BEGIN
    DBMS_FGA.ADD_POLICY(
        object_schema      => 'QL_BANSACH_N08',
        object_name        => 'NGUOIDUNG',
        policy_name        => 'FGA_CHECK_LUONG',
        audit_condition    => '1=1', -- Ghi log mọi lần SELECT
        audit_column       => 'MUCLUONG_ENC',
        statement_types    => 'SELECT'
    );
END;
/

-- SV2 – Kiểm toán Lợi nhuận (HOADON)
BEGIN
    DBMS_FGA.ADD_POLICY(
        object_schema      => 'QL_BANSACH_N08',
        object_name        => 'HOADON',
        policy_name        => 'FGA_CHECK_LOINHUAN',
        audit_condition    => '1=1',
        audit_column       => 'LOINHUAN_ENC',
        statement_types    => 'SELECT'
    );
END;
/

-- SV3 – Kiểm toán Giá Vốn lớn (SACH)
BEGIN
    DBMS_FGA.ADD_POLICY(
        object_schema      => 'QL_BANSACH_N08',
        object_name        => 'SACH',
        policy_name        => 'FGA_CHECK_GIAVON_LON',
        audit_condition    => 'TO_NUMBER(DECRYPT_AES_ORACLE(GiaVon)) > 200000', 
        audit_column       => 'GiaVon',
        statement_types    => 'SELECT'
    );
END;
/

COMMIT;