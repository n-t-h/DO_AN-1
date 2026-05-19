using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLNV_BUS
    {
        QLNV_DAL dal = new QLNV_DAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public bool CheckMaNV(string ma)
        {
            return dal.CheckMaNV(ma).Rows.Count > 0;
        }

        public bool CheckSDT(string sdt)
        {
            return dal.CheckSDT(sdt).Rows.Count > 0;
        }

        public bool CheckSDTUpdate(string sdt, string ma)
        {
            return dal.CheckSDTUpdate(sdt, ma).Rows.Count > 0;
        }

        public bool Add(string ma, string ten, string dc, string cv, string gt, string sdt, string luong)
        {
            return dal.Insert(ma, ten, dc, cv, gt, sdt, luong) > 0;
        }

        public bool Update(string ma, string ten, string dc, string cv, string gt, string sdt, string luong)
        {
            return dal.Update(ma, ten, dc, cv, gt, sdt, luong) > 0;
        }

        public bool Delete(string ma)
        {
            return dal.Delete(ma) > 0;
        }
    }
}
