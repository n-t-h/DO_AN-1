using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLTK_DAL
    {

        Database db = new Database();

        // LOAD DANH SÁCH
        public DataTable GetAll()
        {
            string sql = @"
        SELECT NV.MaNV, NV.TenNV, TK.QUYENHAN, TK.TK, TK.MK
        FROM TAI_KHOAN TK
        JOIN NHAN_VIEN NV ON TK.MaNV = NV.MaNV";

            return db.Dulieu(sql);
        }

        // CHECK NHÂN VIÊN
        public bool CheckNhanVien(string maNV)
        {
            string sql = "SELECT * FROM NHAN_VIEN WHERE MaNV = '" + maNV + "'";
            return db.Dulieu(sql).Rows.Count > 0;
        }

        // CHECK TÀI KHOẢN
        public bool CheckTaiKhoan(string maNV)
        {
            string sql = "SELECT * FROM TAI_KHOAN WHERE MaNV = '" + maNV + "'";
            return db.Dulieu(sql).Rows.Count > 0;
        }

        // THÊM
        public bool Add(string tk, string mk, string quyen, string maNV)
        {
            string sql = "INSERT INTO TAI_KHOAN VALUES ('" + tk + "','" + mk + "',N'" + quyen + "','" + maNV + "')";
            return db.thucthi(sql) > 0;
        }

        // SỬA
        public bool Update(string tk, string mk, string quyen, string maNV)
        {
            string sql = @"  UPDATE TAI_KHOAN 
                         SET TK='" + tk + "', MK='" + mk + "', QUYENHAN=N'" + quyen + @"'
                         WHERE MaNV='" + maNV + "'";

            return db.thucthi(sql) > 0;
        }

        // XÓA
        public bool Delete(string maNV)
        {
            string sql = "DELETE FROM TAI_KHOAN WHERE MaNV='" + maNV + "'";
            return db.thucthi(sql) > 0;
        }
    }
}
