using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_1
{
    class Login_BUS
    {
        Login_DAL dal = new Login_DAL();

        public DataTable Login(string tk, string mk)
        {
            return dal.CheckLogin(tk, mk);
        }

        public bool IsValid(DataTable dt)
        {
            return dt.Rows.Count > 0;
        }
    }
}
