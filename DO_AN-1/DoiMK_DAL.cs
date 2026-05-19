using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class DoiMK_DAL
    {
        Database db = new Database();

        // LẤY mật khẩu hiện tại theo MaNV
        public DataTable GetPassword(string maNV)
        {
            string sql = "SELECT MK FROM TAI_KHOAN WHERE MaNV = '" + maNV + "'";
            return db.Dulieu(sql);
        }

        // CẬP NHẬT mật khẩu mới
        public int UpdatePassword(string maNV, string mkMoi)
        {
            string sql = "UPDATE TAI_KHOAN SET MK = '" + mkMoi + "' WHERE MaNV = '" + maNV + "'";
            return db.thucthi(sql);
        }
    }
}
