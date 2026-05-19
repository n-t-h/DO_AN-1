using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLKH_BUS
    {
        QLKH_DAL dal = new QLKH_DAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public bool Them(string ma, string ten, string sdt, string dc, string manv)
        {
            if (dal.CheckMa(ma).Rows.Count > 0) return false;
            if (dal.CheckSDT(sdt).Rows.Count > 0) return false;

            return dal.Insert(ma, ten, sdt, dc, manv) > 0;
        }

        public bool Sua(string ma, string ten, string sdt, string dc, string manv)
        {
            if (dal.CheckMa(ma).Rows.Count == 0) return false;
            if (dal.CheckSDTUpdate(sdt, ma).Rows.Count > 0) return false;

            return dal.Update(ma, ten, sdt, dc, manv) > 0;
        }

        public bool Xoa(string ma)
        {
            if (dal.CheckMa(ma).Rows.Count == 0) return false;
            return dal.Delete(ma) > 0;
        }

        public DataTable Tim(string sdt)
        {
            return dal.SearchSDT(sdt);
        }
    }
}

