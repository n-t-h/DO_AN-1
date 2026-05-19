using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace DO_AN_1
{
    public partial class BCDT : Form
    {
        public BCDT()
        {
            InitializeComponent();
        }
        Database sql = new Database();

        void LoadNgay()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date; 

            string query = @"SELECT HD.MaHDB ,HD.NgayBan, KH.TenKH, NV.TenNV, HD.TongTienBan, HD.PhuongThucTT 
                              FROM HOA_DON_BAN HD
                              JOIN KHACH_HANG KH ON HD.MaKH = KH.MaKH
                              JOIN NHAN_VIEN NV ON HD.MaNV = NV.MaNV
                              WHERE HD.NgayBan >= '" + tuNgay + @"'
                              AND HD.NgayBan < DATEADD(DAY,1,'" + denNgay + "')";
            DataTable dt = sql.Dulieu(query);
            dgvtheongay.DataSource = dt;
            decimal tong = 0;
            foreach (DataRow row in dt.Rows)
            {
                tong += Convert.ToDecimal(row["TongTienBan"]);
            }

            txtDoanhThuNgay.Text =  tong.ToString("N0") + " VNĐ";

        }
        private void btTheongay_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value > dtpDenNgay.Value)
            {
                MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng đến ngày!");
                return;
            }
            LoadNgay();

        }

        private void BCDT_Load(object sender, EventArgs e)
        {
            LoadNgay();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close();
        }
    }
}
