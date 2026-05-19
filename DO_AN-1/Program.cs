using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DO_AN_1
{
    public static class luugiatri
    {
        public static string TKhientai { get; set; }
        public static string MK { get; set; }
        public static string QuyenHanhientai { get; set; }
        public static string TenNhanVienhientai { get; set; }
        public static string MaNhanVienhientai { get; set; }

        public static string MaHDhientai { get; set; }
        public static string TenNV_taoHD { get; set; }

        public static string TenNCChientai { get; set; }

        public static string MaHDBhientai { get; set; }
        public static string TenNV_taoHDB { get; set; }
        public static string TenKHhientai { get; set; }

    }

    public class Database
    {
        string chuoikn = @"Data Source=NGUYENTIENHIEU;Initial Catalog=DOAN_1_DAILYOKULA;Integrated Security=True;";
        SqlConnection con; // kết nối dữa vsual và SQl
        SqlCommand cmd; // dùng để thực thi câu lệnh 
        SqlDataAdapter da; // Nó lấy dữ liệu từ SQL đổ vào dt hoặc ngược lại
        SqlDataReader dr; // dùng để đọc CSDL
        DataTable dt; // bảng ảo lưu trong ram

        public void ketnoi()
        {
            if (con == null)
            {
                con = new SqlConnection(chuoikn);
            }
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }
        public void ngatketnoi()
        {
            if (con != null && con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        // dùng để thực thi câu lệnh insert, update, delete
        public int thucthi(string query)
        {
            ketnoi();
            cmd = new SqlCommand(query, con); // tạo một đối tượng để thực thi câu lệnh
            int kq = cmd.ExecuteNonQuery(); // thực thi câu lệnh và trả về số dòng bị ảnh hưởng
            ngatketnoi();
            return kq; // trả về số dòng bị ảnh hưởng

        }
        // dùng để lấy dữ liệu từ SQL đổ vào dt hoặc ngược lại
        public DataTable Dulieu(string query)
        {
            ketnoi();
            da = new SqlDataAdapter(query, con); // tạo một đối tượng để lấy dữ liệu từ SQL
            dt = new DataTable(); // tạo một bảng ảo để lưu dữ liệu
            da.Fill(dt); // đổ dữ liệu từ SQL vào dt
            ngatketnoi();
            return dt; // trả về bảng ảo chứa dữ liệu
        }
    }

    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login());
        }
    }
}
