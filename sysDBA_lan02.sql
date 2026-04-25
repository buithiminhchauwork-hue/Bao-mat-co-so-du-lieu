-- sysDBA
-- KẾT NỐI BẰNG USER SYS HOẶC SYSTEM
-- ======================================================================================
-- SCRIPT FULL: QUẢN TRỊ BẢO MẬT CSDL (TUẦN 8, 9, 10, 12, 13, 14)
-- NGƯỜI THỰC HIỆN: SYS/SYSTEM
-- MÔ TẢ: XÓA SẠCH CŨ -> TẠO MỚI USER -> TABLESPACE -> PROFILE -> DAC/RBAC -> VPD -> AUDITING
-- ======================================================================================
SET SERVEROUTPUT ON;

-- ======================================================================
-- PHẦN 0: CLEANUP - XÓA SẠCH SẼ DỮ LIỆU CŨ (PHIÊN BẢN FIX LỖI)
-- ======================================================================
BEGIN
    DBMS_OUTPUT.PUT_LINE('=== BAT DAU QUA TRINH DON DEP (CLEANUP) ===');

    -- 1. Vô hiệu hóa Auditing (Dùng Dynamic SQL để tránh lỗi biên dịch)
    BEGIN
        EXECUTE IMMEDIATE 'NOAUDIT ALL PRIVILEGES';
        EXECUTE IMMEDIATE 'NOAUDIT ROLE';
        EXECUTE IMMEDIATE 'NOAUDIT CONNECT';
        -- Tắt audit trên bảng cụ thể (nếu bảng còn tồn tại)
        BEGIN EXECUTE IMMEDIATE 'NOAUDIT DELETE ON QL_BANSACH_N08.HOADON'; EXCEPTION WHEN OTHERS THEN NULL; END;
        BEGIN EXECUTE IMMEDIATE 'NOAUDIT DELETE ON QL_BANSACH_N08.SACH'; EXCEPTION WHEN OTHERS THEN NULL; END;
        
        DBMS_OUTPUT.PUT_LINE('>> Da vo hieu hoa Standard Auditing.');
    EXCEPTION WHEN OTHERS THEN
        DBMS_OUTPUT.PUT_LINE('>> Thong bao Audit: ' || SQLERRM);
    END;
    
    -- 2. Xóa Context VPD
    BEGIN
        EXECUTE IMMEDIATE 'DROP CONTEXT CTX_QLBANSACH';
        DBMS_OUTPUT.PUT_LINE('>> Da xoa Context: CTX_QLBANSACH');
    EXCEPTION WHEN OTHERS THEN NULL;
    END;

    -- 3. QUAN TRỌNG: KILL SESSION & XÓA USER
    -- Danh sách tất cả User cần xóa
    FOR u IN (
        SELECT username FROM dba_users 
        WHERE username IN ('QL_BANSACH_N08', 'NHANVIEN_TEST', 'TEST_NV', 'TEST_KT', 'AD001', 'NV001', 'KT001')
    ) LOOP
        -- 3.1. Kill Session đang treo của User này trước
        FOR s IN (SELECT sid, serial# FROM v$session WHERE username = u.username) LOOP
            BEGIN
                EXECUTE IMMEDIATE 'ALTER SYSTEM KILL SESSION ''' || s.sid || ',' || s.serial# || ''' IMMEDIATE';
                DBMS_OUTPUT.PUT_LINE('>> Da kill session ' || s.sid || ' cua user ' || u.username);
            EXCEPTION WHEN OTHERS THEN NULL;
            END;
        END LOOP;

        -- 3.2. Xóa User
        BEGIN
            EXECUTE IMMEDIATE 'DROP USER ' || u.username || ' CASCADE';
            DBMS_OUTPUT.PUT_LINE('>> Da xoa user: ' || u.username);
        EXCEPTION WHEN OTHERS THEN 
            DBMS_OUTPUT.PUT_LINE('!! Loi xoa user ' || u.username || ': ' || SQLERRM);
        END;
    END LOOP;

    -- 4. Xóa Role (Cả DAC và RBAC)
    FOR r IN (
        SELECT role FROM dba_roles 
        WHERE role IN ('ADMIN_ROLE_DAC', 'NHANVIEN_ROLE_DAC', 'KETOAN_ROLE_DAC', 
                       'ADMIN_ROLE_RBAC', 'NHANVIEN_ROLE_RBAC', 'KETOAN_ROLE_RBAC')
    ) LOOP
        BEGIN
            EXECUTE IMMEDIATE 'DROP ROLE ' || r.role;
            DBMS_OUTPUT.PUT_LINE('>> Da xoa role: ' || r.role);
        EXCEPTION WHEN OTHERS THEN NULL;
        END;
    END LOOP;

    -- 5. Xóa Profile
    FOR p IN (SELECT profile FROM dba_profiles WHERE profile = 'PF_NHANVIEN') LOOP
        BEGIN
            EXECUTE IMMEDIATE 'DROP PROFILE PF_NHANVIEN CASCADE';
            DBMS_OUTPUT.PUT_LINE('>> Da xoa profile: PF_NHANVIEN');
        EXCEPTION WHEN OTHERS THEN NULL;
        END;
    END LOOP;

    -- 6. Xóa Tablespace và File vật lý
    -- Chỉ xóa nếu Tablespace tồn tại
    FOR t IN (SELECT tablespace_name FROM dba_tablespaces WHERE tablespace_name = 'TS_NHAYCAM') LOOP
        BEGIN
            EXECUTE IMMEDIATE 'DROP TABLESPACE TS_NHAYCAM INCLUDING CONTENTS AND DATAFILES';
            DBMS_OUTPUT.PUT_LINE('>> Da xoa Tablespace TS_NHAYCAM va file .dbf');
        EXCEPTION WHEN OTHERS THEN 
            DBMS_OUTPUT.PUT_LINE('!! Loi xoa Tablespace: ' || SQLERRM);
        END;
    END LOOP;
    
    DBMS_OUTPUT.PUT_LINE('==============================================');
    DBMS_OUTPUT.PUT_LINE('CLEANUP HOAN TAT. SAN SANG CHAY PHAN 1.');
    DBMS_OUTPUT.PUT_LINE('==============================================');
END;
/
-- ======================================================================
-- PHẦN 1: TẠO USER CHÍNH & CẤP QUYỀN CƠ BẢN
-- ======================================================================

-- 1. Tạo User Chính
CREATE USER QL_BANSACH_N08 IDENTIFIED BY 123
DEFAULT TABLESPACE users
QUOTA UNLIMITED ON users;

-- 2. Cấp quyền
GRANT CONNECT, RESOURCE TO QL_BANSACH_N08;
GRANT CREATE VIEW TO QL_BANSACH_N08;
GRANT UNLIMITED TABLESPACE TO QL_BANSACH_N08;

-- Cấp quyền dùng mã hóa, xem session
GRANT EXECUTE ON SYS.DBMS_CRYPTO TO QL_BANSACH_N08;
GRANT SELECT ON V_$SESSION TO QL_BANSACH_N08;

DBMS_OUTPUT.PUT_LINE('>> DA TAO XONG USER QL_BANSACH_N08');

-- !!! LƯU Ý QUAN TRỌNG !!!
-- SAU BƯỚC NÀY, BẠN PHẢI CHẠY SCRIPT TẠO BẢNG (CREATE TABLE...) CHO USER QL_BANSACH_N08
-- ======================================================================

-- ======================================================================
-- PHẦN 2 (TUẦN 8): BẢO MẬT STORAGE (TABLESPACE)
-- ======================================================================

-- 1. Tạo Tablespace mới
CREATE TABLESPACE TS_NHAYCAM 
DATAFILE 'TS_NHAYCAM.dbf' SIZE 50M REUSE 
AUTOEXTEND ON NEXT 10M MAXSIZE 500M;

-- 2. Cấp quota cho user trên tablespace mới
ALTER USER QL_BANSACH_N08 QUOTA UNLIMITED ON TS_NHAYCAM;

-- 3. Di chuyển bảng sang Tablespace nhạy cảm (Giả định đã có bảng NGUOIDUNG, KHACHHANG)
BEGIN
    EXECUTE IMMEDIATE 'ALTER TABLE QL_BANSACH_N08.NGUOIDUNG MOVE TABLESPACE TS_NHAYCAM';
    EXECUTE IMMEDIATE 'ALTER TABLE QL_BANSACH_N08.KHACHHANG MOVE TABLESPACE TS_NHAYCAM';
    DBMS_OUTPUT.PUT_LINE('>> Da Move bang sang TS_NHAYCAM (Neu bang co ton tai)');
EXCEPTION WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE('Warning: Khong tim thay bang de Move (Kiem tra lai viec tao bang)');
END;
/

-- 4. Tự động Rebuild các Index bị hỏng
BEGIN
    FOR idx IN (SELECT index_name, owner FROM dba_indexes 
                WHERE owner = 'QL_BANSACH_N08' AND status = 'UNUSABLE') 
    LOOP
        EXECUTE IMMEDIATE 'ALTER INDEX ' || idx.owner || '.' || idx.index_name || ' REBUILD TABLESPACE TS_NHAYCAM';
        DBMS_OUTPUT.PUT_LINE('>> Da Rebuild Index: ' || idx.index_name);
    END LOOP;
END;
/

-- ======================================================================
-- PHẦN 3 (TUẦN 8): PROFILE & SESSION
-- ======================================================================
-- 1. Kích hoạt giới hạn tài nguyên
ALTER SYSTEM SET RESOURCE_LIMIT = TRUE;

-- 2. Tạo Profile nhân viên
CREATE PROFILE PF_NHANVIEN LIMIT
    FAILED_LOGIN_ATTEMPTS 3         -- Sai pass 3 lần khóa
    PASSWORD_LIFE_TIME 60           -- Pass sống 60 ngày
    PASSWORD_GRACE_TIME 7           
    PASSWORD_REUSE_TIME 365         
    IDLE_TIME 30                    -- 30 phút không làm gì tự out
    CONNECT_TIME UNLIMITED;

-- 3. Tạo User Test Profile
CREATE USER NHANVIEN_TEST IDENTIFIED BY 123456;
GRANT CREATE SESSION TO NHANVIEN_TEST;

-- 4. Gán Profile
ALTER USER NHANVIEN_TEST PROFILE PF_NHANVIEN;

-- ======================================================================
-- PHẦN 4 (TUẦN 9): ĐIỀU KHIỂN TRUY CẬP (DAC) & ROLE
-- ======================================================================

-- 1. Tạo Role DAC
CREATE ROLE ADMIN_ROLE_DAC;
CREATE ROLE NHANVIEN_ROLE_DAC;
CREATE ROLE KETOAN_ROLE_DAC;

-- 2. Cấp quyền cho ADMIN (Full)
BEGIN
    EXECUTE IMMEDIATE 'GRANT ALL ON QL_BANSACH_N08.NGUOIDUNG TO ADMIN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT ALL ON QL_BANSACH_N08.KHACHHANG TO ADMIN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT ALL ON QL_BANSACH_N08.SACH TO ADMIN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT ALL ON QL_BANSACH_N08.NHACUNGCAP TO ADMIN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT ALL ON QL_BANSACH_N08.HOADON TO ADMIN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT ALL ON QL_BANSACH_N08.CHITIET_HD TO ADMIN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT EXECUTE ANY PROCEDURE TO ADMIN_ROLE_DAC';
    DBMS_OUTPUT.PUT_LINE('>> Da cap quyen cho ADMIN_ROLE_DAC');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

-- 3. Thiết lập cho NHANVIEN
-- 3.1 Tạo View công khai (Che giá vốn) - Cần chạy dưới User QL_BANSACH_N08 nếu script này bị lỗi
-- Tạm thời tạo View dưới SYS, nhưng nó sẽ thuộc SYS, nên View này thường được tạo dưới User Owner
-- Giả định User QL_BANSACH_N08 đã tạo View. Nếu không, khối này sẽ lỗi ORA-00942 nếu bảng SACH chưa tồn tại.
CREATE OR REPLACE VIEW QL_BANSACH_N08.V_SACH_PUBLIC AS
SELECT MaSach, TenSach, TacGia, SoLuongTon, GiaBan 
FROM QL_BANSACH_N08.SACH;

-- 3.2 Cấp quyền cho NHANVIEN
GRANT SELECT ON QL_BANSACH_N08.V_SACH_PUBLIC TO NHANVIEN_ROLE_DAC;
BEGIN
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE ON QL_BANSACH_N08.KHACHHANG TO NHANVIEN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE ON QL_BANSACH_N08.HOADON TO NHANVIEN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE ON QL_BANSACH_N08.CHITIET_HD TO NHANVIEN_ROLE_DAC';
    -- Cấp quyền thủ tục (nếu có SP_THEM_KHACHHANG, SP_THEM_HOADON_MOI)
    EXECUTE IMMEDIATE 'GRANT EXECUTE ON QL_BANSACH_N08.SP_THEM_KHACHHANG TO NHANVIEN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT EXECUTE ON QL_BANSACH_N08.SP_THEM_HOADON_MOI TO NHANVIEN_ROLE_DAC';
    DBMS_OUTPUT.PUT_LINE('>> Da cap quyen cho NHANVIEN_ROLE_DAC');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

-- 4. Thiết lập cho KETOAN (Read Only)
BEGIN
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.HOADON TO KETOAN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.CHITIET_HD TO KETOAN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.SACH TO KETOAN_ROLE_DAC';
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.KHACHHANG TO KETOAN_ROLE_DAC';
    DBMS_OUTPUT.PUT_LINE('>> Da cap quyen cho KETOAN_ROLE_DAC');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

-- 5. Tạo User Test Role DAC
CREATE USER TEST_NV IDENTIFIED BY 123;
GRANT CREATE SESSION TO TEST_NV;
GRANT NHANVIEN_ROLE_DAC TO TEST_NV;

CREATE USER TEST_KT IDENTIFIED BY 123;
GRANT CREATE SESSION TO TEST_KT;
GRANT KETOAN_ROLE_DAC TO TEST_KT;

-- ======================================================================
-- PHẦN 5 (TUẦN 10): VPD/FGAC PREPARATION
-- ======================================================================
-- 1. Cấp quyền cần thiết cho user chính
GRANT CREATE ANY CONTEXT TO QL_BANSACH_N08;
GRANT EXECUTE ON DBMS_RLS TO QL_BANSACH_N08;
GRANT EXECUTE ON DBMS_SESSION TO QL_BANSACH_N08;

-- 2. Tạo Context (Gắn với Package/Proc P_SET_CONTEXT sẽ tạo sau)
CREATE OR REPLACE CONTEXT CTX_QLBANSACH USING QL_BANSACH_N08.P_SET_CONTEXT;

-- 3. Cấp quyền EXEMPT ACCESS POLICY (cho phép User chính bypass VPD policy)
GRANT EXEMPT ACCESS POLICY TO QL_BANSACH_N08;

-- ======================================================================
-- TUẦN 12: ROLE-BASED ACCESS CONTROL (RBAC)
-- ======================================================================

-- 1. Tạo User Test cho RBAC
CREATE USER AD001 IDENTIFIED BY 123;
CREATE USER NV001 IDENTIFIED BY 123;
CREATE USER KT001 IDENTIFIED BY 123;

-- Cấp quyền Session cơ bản
GRANT CREATE SESSION TO AD001, NV001, KT001;

SET SERVEROUTPUT ON;

BEGIN
    DBMS_OUTPUT.PUT_LINE('>> Da tao xong User test cho RBAC: AD001, NV001, KT001');
END;
/
--------------------------------------------------------------
-- 2. Tạo lại 3 ROLE
--------------------------------------------------------------
CREATE ROLE ADMIN_ROLE_RBAC;
CREATE ROLE NHANVIEN_ROLE_RBAC;
CREATE ROLE KETOAN_ROLE_RBAC;

--------------------------------------------------------------
-- 3. CẤP QUYỀN CHO ROLE (Giả định bảng tồn tại trong QL_BANSACH_N08)
--------------------------------------------------------------
SET SERVEROUTPUT ON;

BEGIN
    -- ADMIN – Full quyền trên 3 bảng quan trọng
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE, DELETE ON QL_BANSACH_N08.KHACHHANG TO ADMIN_ROLE_RBAC';
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE, DELETE ON QL_BANSACH_N08.HOADON TO ADMIN_ROLE_RBAC';
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE, DELETE ON QL_BANSACH_N08.SACH TO ADMIN_ROLE_RBAC';

    -- NHÂN VIÊN – CRUD cơ bản (không xóa sách)
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE ON QL_BANSACH_N08.KHACHHANG TO NHANVIEN_ROLE_RBAC';
    EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE ON QL_BANSACH_N08.HOADON TO NHANVIEN_ROLE_RBAC';
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.SACH TO NHANVIEN_ROLE_RBAC';

    -- KẾ TOÁN – Chỉ xem (READ ONLY)
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.HOADON TO KETOAN_ROLE_RBAC';
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.SACH TO KETOAN_ROLE_RBAC';

    DBMS_OUTPUT.PUT_LINE('>> Da cap quyen cho 3 ROLE RBAC');

EXCEPTION WHEN OTHERS THEN 
    DBMS_OUTPUT.PUT_LINE('!! Loi cap quyen: ' || SQLERRM);
END;
/

--------------------------------------------------------------
-- 4. GÁN ROLE CHO USER ORACLE
--------------------------------------------------------------
GRANT ADMIN_ROLE_RBAC TO AD001;
GRANT NHANVIEN_ROLE_RBAC TO NV001;
GRANT KETOAN_ROLE_RBAC TO KT001;

SET SERVEROUTPUT ON;
BEGIN
    DBMS_OUTPUT.PUT_LINE('>> Da gan ROLE RBAC cho cac User test');
END;
/
--------------------------------------------------------------
-- 5. Cấp quyền SELECT ANY DICTIONARY cho ROLE ADMIN
--------------------------------------------------------------
GRANT SELECT ANY DICTIONARY TO ADMIN_ROLE_RBAC;
GRANT ADMIN_ROLE_RBAC TO QL_BANSACH_N08; -- Cấp cho user chính để kiểm tra Auditing
COMMIT;

-- ======================================================================
-- TUẦN 13 – STANDARD AUDITING + TRIGGER – FULL SCRIPT
-- ======================================================================

-- 1) Bật Standard Auditing (CẦN RESTART DB SAU LỆNH NÀY)
ALTER SYSTEM SET audit_trail = DB,EXTENDED SCOPE=SPFILE;
-- Ghi chú: Lệnh trên cần restart DB để có hiệu lực.
/*
SHUTDOWN IMMEDIATE;
STARTUP;
*/

--------------------------------------------------------------
-- 2) Ghi nhật ký kết nối 
--------------------------------------------------------------
AUDIT CONNECT;

--------------------------------------------------------------
-- 3) Ghi nhật ký khi DELETE dữ liệu HOADON, SACH
--------------------------------------------------------------
AUDIT DELETE ON QL_BANSACH_N08.HOADON BY ACCESS;
AUDIT DELETE ON QL_BANSACH_N08.SACH BY ACCESS;

--------------------------------------------------------------
-- 4) Ghi nhật ký thay đổi quyền (DCL)
--------------------------------------------------------------
-- Ghi lại việc tạo, thay đổi, xóa Role
AUDIT ROLE;

-- Ghi lại việc cấp/thu hồi mọi quyền hệ thống (Bao gồm GRANT/REVOKE Role cho User)
AUDIT ALL PRIVILEGES;

COMMIT;

-- ======================================================================
-- TUẦN 14: KIỂM TOÁN CHI TIẾT (FINE-GRAINED AUDITING - FGA)
-- ======================================================================

-- 1. CẤP QUYỀN TRUY VẤN LOG FGA CHO APP USER VÀ ADMIN ROLE
GRANT EXECUTE ON DBMS_FGA TO QL_BANSACH_N08;

-- Cấp quyền SELECT trên các view FGA cho User Schema và Admin Role 
GRANT SELECT ON SYS.DBA_FGA_AUDIT_TRAIL TO QL_BANSACH_N08;
GRANT SELECT ON SYS.DBA_FGA_AUDIT_TRAIL TO ADMIN_ROLE_RBAC;

-- 2. Cấp quyền SELECT trên các bảng bị kiểm toán cho vai trò NHANVIEN
BEGIN
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.NGUOIDUNG TO NHANVIEN_ROLE_RBAC';
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.HOADON TO NHANVIEN_ROLE_RBAC';
    EXECUTE IMMEDIATE 'GRANT SELECT ON QL_BANSACH_N08.SACH TO NHANVIEN_ROLE_RBAC';
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

COMMIT;

SET SERVEROUTPUT ON;
BEGIN
    DBMS_OUTPUT.PUT_LINE('>> TAT CA BUOC CAI DAT BAO MAT DA HOAN TAT (TRU VPD POLICY CHUA DUOC TAO)');
END;
/