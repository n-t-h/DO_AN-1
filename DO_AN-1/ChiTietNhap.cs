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
    public partial class ChiTietNhap : Form
    {
        Database sql = new Database();
        public ChiTietNhap()
        {
            InitializeComponent();
        }

        void loadData()
        {
            string query = @"Select CT.MaSP , CT.TenSP , CT.SoLuongNhap , CT.GiaNhap , CT.HSD,
                                   (CT.SoLuongNhap * CT.GiaNhap) as ThanhTien 
                                   FROM CHI_TIET_NHAP CT
                                   JOIN SAN_PHAM SP ON CT.MaSP = SP.MaSP
                                   WHERE CT.MaHDN = " + luugiatri.MaHDhientai +" ";
            DataTable dt = sql.Dulieu(query);
            dgvChiTietNhap.DataSource = dt;
            TinhTong(dt);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
           this.Hide();
           QLHDN hd = new QLHDN();
           hd.ShowDialog();
           this.Close();
        }

        private void ChiTietNhap_Load(object sender, EventArgs e)
        {
            
            loadData();
            lblTieude.Text = "CHI TIẾT HÓA ĐƠN NHẬP:" + luugiatri.MaHDhientai;
            txtMaHD.Text = luugiatri.MaHDhientai;
            txtTenNV.Text = luugiatri.TenNV_taoHD;
            txtTenNCC.Text = luugiatri.TenNCChientai;
        }

        void TinhTong(DataTable dt)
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
