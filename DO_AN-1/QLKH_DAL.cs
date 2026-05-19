using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLKH_DAL
    {
        Database db = new Database();

        public DataTable GetAll()
        {
            return db.Dulieu("select * from KHACH_HANG");
        }

        public DataTable CheckMa(string ma)
        {
            return db.Dulieu("select * from KHACH_HANG where MaKH = '" + ma + "'");
        }

        public DataTable CheckSDT(string sdt)
        {
            return db.Dulieu("select * from KHACH_HANG where SDT = '" + sdt + "'");
        }

        public DataTable CheckSDTUpdate(string sdt, string ma)
        {
            return db.Dulieu("select * from KHACH_HANG where SDT = '" + sdt + "' and MaKH != '" + ma + "'");
        }

        public int Insert(string ma, string ten, string sdt, string dc, string manv)
        {
            string query = "insert into KHACH_HANG values('" + ma + "', N'" + ten + "', '" + sdt + "', N'" + dc + "', '" + manv + "')";
            return db.thucthi(query);
        }

        public int Update(string ma, string ten, string sdt, string dc, string manv)
        {
            string query = "update KHACH_HANG set TenKH=N'" + ten + "', SDT='" + sdt + "', DiaChi=N'" + dc + "', MaNV='" + manv + "' where MaKH='" + ma + "'";
            return db.thucthi(query);
        }

        public int Delete(string ma)
        {
            return db.thucthi("delete from KHACH_HANG where MaKH='" + ma + "'");
        }

        public DataTable SearchSDT(string sdt)
        {
            return db.Dulieu("select * from KHACH_HANG where SDT like '%" + sdt + "%'");
        }
    }
}
