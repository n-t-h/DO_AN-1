using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class DoiMK_BUS
    {
        DoiMK_DAL dal = new DoiMK_DAL();

        // LẤY mật khẩu cũ
        public string GetMK(string maNV)
        {
            DataTable dt = dal.GetPassword(maNV);

            if (dt.Rows.Count > 0)
                return dt.Rows[0]["MK"].ToString();

            return null;
        }

        // ĐỔI mật khẩu
        public bool DoiMatKhau(string maNV, string mkMoi)
        {
            return dal.UpdatePassword(maNV, mkMoi) > 0;
        }
    }
}
