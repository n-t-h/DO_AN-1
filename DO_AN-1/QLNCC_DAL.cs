using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLNCC_DAL
    {
        Database db = new Database();

        public DataTable GetAll()
        {
            return db.Dulieu("select * from NHA_CUNG_CAP");
        }

        public DataTable CheckMa(string ma)
        {
            return db.Dulieu("select * from NHA_CUNG_CAP where MaNCC = '" + ma + "'");
        }

        public DataTable CheckSDT(string sdt)
        {
            return db.Dulieu("select * from NHA_CUNG_CAP where SDT = '" + sdt + "'");
        }

        public DataTable CheckEmail(string email)
        {
            return db.Dulieu("select * from NHA_CUNG_CAP where Email = '" + email + "'");
        }

        public DataTable CheckSDTUpdate(string sdt, string ma)
        {
            return db.Dulieu("select * from NHA_CUNG_CAP where SDT = '" + sdt + "' and MaNCC != '" + ma + "'");
        }

        public DataTable CheckEmailUpdate(string email, string ma)
        {
            return db.Dulieu("select * from NHA_CUNG_CAP where Email = '" + email + "' and MaNCC != '" + ma + "'");
        }

        public int Insert(string ma, string ten, string sdt, string dc, string email, string manv)
        {
            string query = "insert into NHA_CUNG_CAP values('" + ma + "', N'" + ten + "', '" + sdt + "', N'" + dc + "', '" + email + "', '" + manv + "')";
            return db.thucthi(query);
        }

        public int Update(string ma, string ten, string sdt, string dc, string email, string manv)
        {
            string query = "update NHA_CUNG_CAP set TenNCC=N'" + ten + "', SDT='" + sdt + "', DiaChi=N'" + dc + "', Email='" + email + "', MaNV='" + manv + "' where MaNCC='" + ma + "'";
            return db.thucthi(query);
        }

        public int Delete(string ma)
        {
            return db.thucthi("delete from NHA_CUNG_CAP where MaNCC='" + ma + "'");
        }
    }
}

