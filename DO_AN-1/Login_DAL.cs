using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    internal class Login_DAL
    {
        Database sql = new Database();


        public DataTable CheckLogin(string tk, string mk)
        {
            string query = @"SELECT TK.TK , NV.TenNV , TK.QUYENHAN, NV.MaNV
							 FROM TAI_KHOAN TK
							 INNER JOIN NHAN_VIEN NV ON TK.MaNV = NV.MaNV
							 WHERE TK.TK = '" + tk + "' AND TK.MK = '" + mk + "'";

            return sql.Dulieu(query);
        }
    }
}
