using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_1
{
    public partial class ChiTietBan : Form
    {
        Database sql = new Database();
        public ChiTietBan()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLHDB ql = new QLHDB();
            ql.ShowDialog();
            this.Close();
        }

        private void ChiTietBan_Load(object sender, EventArgs e)
        {
            lblTieude.Text = "CHI TIẾT HÓA ĐƠN BÁN:" + luugiatri.MaHDBhientai;
            txtMaHD.Text = luugiatri.MaHDBhientai;
            txtTenKH.Text = luugiatri.TenKHhientai;
            txtTenNV.Text = luugiatri.TenNV_taoHDB;
            LoadData();
        }

        void LoadData()
        {
            string query = @"select MaSP , TenSP , SoLuongBan , GiaBan, (SoLuongBan * GiaBan) AS ThanhTien
                             from CHI_TIET_BAN where MaHDB = " +luugiatri.MaHDBhientai+ "";
            DataTable dt = sql.Dulieu(query);
            dgvChiTietBan.DataSource = dt;
            TinhTongTienHDB(dt);

        }
        void TinhTongTienHDB(DataTable dt )
        {
            double Tong = 0;
            foreach (DataRow dr in dt.Rows)
            {
                Tong += Convert.ToDouble(dr["ThanhTien"]);
            }
            txtTongTien.Text = Tong.ToString("N0");
        }
    }
}
