using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class QLTK_BUS
    {
        QLTK_DAL dal = new QLTK_DAL();

        // LOAD danh sách tài khoản
        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        // CHECK nhân viên tồn tại
        public bool CheckNhanVien(string maNV)
        {
            return dal.CheckNhanVien(maNV);
        }

        // CHECK tài khoản tồn tại
        public bool CheckTaiKhoan(string maNV)
        {
            return dal.CheckTaiKhoan(maNV);
        }

        // THÊM tài khoản
        public bool Add(string tk, string mk, string quyen, string maNV)
        {
            return dal.Add(tk, mk, quyen, maNV);
        }

        // SỬA tài khoản
        public bool Update(string tk, string mk, string quyen, string maNV)
        {
            return dal.Update(tk, mk, quyen, maNV);
        }

        // XÓA tài khoản
        public bool Delete(string maNV)
        {
            return dal.Delete(maNV);
        }
    }
}
