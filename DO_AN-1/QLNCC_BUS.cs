using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLNCC_BUS
    {
        QLNCC_DAL dal = new QLNCC_DAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public bool Them(string ma, string ten, string sdt, string dc, string email, string manv)
        {
            if (dal.CheckMa(ma).Rows.Count > 0) return false;
            if (dal.CheckSDT(sdt).Rows.Count > 0) return false;
            if (dal.CheckEmail(email).Rows.Count > 0) return false;

            return dal.Insert(ma, ten, sdt, dc, email, manv) > 0;
        }

        public bool Sua(string ma, string ten, string sdt, string dc, string email, string manv)
        {
            if (dal.CheckMa(ma).Rows.Count == 0) return false;
            if (dal.CheckSDTUpdate(sdt, ma).Rows.Count > 0) return false;
            if (dal.CheckEmailUpdate(email, ma).Rows.Count > 0) return false;

            return dal.Update(ma, ten, sdt, dc, email, manv) > 0;
        }

        public bool Xoa(string ma)
        {
            if (dal.CheckMa(ma).Rows.Count == 0) return false;
            return dal.Delete(ma) > 0;
        }

        public DataTable TimSDT(string sdt)
        {
            return dal.CheckSDT(sdt);
        }
    }
}

