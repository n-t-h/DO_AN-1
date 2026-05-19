using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLNV_DAL
    {
        Database sql = new Database();

        public DataTable GetAll()
        {
            return sql.Dulieu("Select * from NHAN_VIEN");
        }

        public DataTable CheckMaNV(string ma)
        {
            return sql.Dulieu("Select * from NHAN_VIEN where MaNV = '" + ma + "'");
        }

        public DataTable CheckSDT(string sdt)
        {
            return sql.Dulieu("Select * from NHAN_VIEN where SDT = '" + sdt + "'");
        }

        public DataTable CheckSDTUpdate(string sdt, string ma)
        {
            return sql.Dulieu("Select * from NHAN_VIEN where SDT = '" + sdt + "' and MaNV != '" + ma + "'");
        }

        public int Insert(string ma, string ten, string dc, string cv, string gt, string sdt, string luong)
        {
            string query = @"
            INSERT INTO NHAN_VIEN (MaNV,TenNV, DiaChi, ChucVu, GioiTinh, SDT, LuongCB)
            VALUES ('" + ma + "', N'" + ten + "', N'" + dc + "', N'" + cv + "', N'" + gt + "', '" + sdt + "', " + luong + ")";
            return sql.thucthi(query);
        }

        public int Update(string ma, string ten, string dc, string cv, string gt, string sdt, string luong)
        {
            string query = @"UPDATE NHAN_VIEN SET TenNV=N'" + ten + "',DiaChi = N'" + dc + "',ChucVu = N'" + cv + "',GioiTinh = N'" + gt + "',SDT = '" + sdt + "',LuongCB = " + luong + "WHERE MaNV = '" + ma + "'";
            return sql.thucthi(query);
        }

        public int Delete(string ma)
        {
            return sql.thucthi("Delete from NHAN_VIEN where MaNV = '" + ma + "'");
        }
    }
}

