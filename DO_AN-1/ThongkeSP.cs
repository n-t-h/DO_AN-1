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
    public partial class ThongKeSanPham : Form
    {
        public ThongKeSanPham()
        {
            InitializeComponent();
        }
        Database sql = new Database();

        private void btnQLai_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close();
        }

        void TinhTongDoanhThuChay(DataTable dt)
        {
            decimal Tong = 0;
            foreach (DataRow row in dt.Rows)
            {
                Tong += Convert.ToDecimal(row["TongTien"]);
            }

            txtTongDoanhThu.Text = Tong.ToString("N0") + " VNĐ";
        }

       
        void loadSPChay()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            string querry = @"SELECT ct.MaSP,ct.TenSP,
                              SUM(ct.SoLuongBan) AS TongSoLuong,
                              SUM(ct.SoLuongBan * ct.GiaBan) AS TongTien,
                              SUM(ct.SoLuongBan * ct.GiaBan) / SUM(ct.SoLuongBan) AS GiaTrungBinh
                              FROM CHI_TIET_BAN ct
                              JOIN HOA_DON_BAN hd ON ct.MaHDB = hd.MaHDB
                              WHERE HD.NgayBan >= '" + tuNgay + @"'AND HD.NgayBan < DATEADD(DAY,1,'" + denNgay + @"')
                              GROUP BY ct.MaSP, ct.TenSP
                              HAVING SUM(ct.SoLuongBan) > 10
                              ORDER BY TongSoLuong DESC";
            DataTable dt = sql.Dulieu(querry);
            dgvBanChay.DataSource = dt;
            TinhTongDoanhThuChay(dt);

        
        }

        void TinhTongDoanhThuCham(DataTable dt)
        {
            decimal Tong = 0;
            foreach (DataRow row in dt.Rows)
            {
                Tong += Convert.ToDecimal(row["TongTien"]);
            }

            txtDoanhThuCham.Text = Tong.ToString("N0") + " VNĐ";
        }
        void loadSPCham()
        {
            DateTime TuNgay = dtpTNgay.Value.Date;
            DateTime DenNgay = dtpDNgay.Value.Date;
            string querry = @"SELECT ct.MaSP,ct.TenSP,
                              SUM(ct.SoLuongBan) AS TongSoLuong,
                              SUM(ct.SoLuongBan * ct.GiaBan) AS TongTien,
                              SUM(ct.SoLuongBan * ct.GiaBan) / SUM(ct.SoLuongBan) AS GiaTrungBinh
                              FROM CHI_TIET_BAN ct
                              JOIN HOA_DON_BAN hd ON ct.MaHDB = hd.MaHDB
                              WHERE HD.NgayBan >= '" + TuNgay + @"'AND HD.NgayBan < DATEADD(DAY,1,'" + DenNgay + @"')
                              GROUP BY ct.MaSP, ct.TenSP
                              HAVING SUM(ct.SoLuongBan) <= 10
                              ORDER BY TongSoLuong DESC";
            DataTable dt = sql.Dulieu(querry);
            dgvBanCham.DataSource = dt;
            TinhTongDoanhThuCham(dt);
        }
        private void btnThongKeChay_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value > dtpDenNgay.Value)
            {
                MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.Vui lòng nhập lại.", "Thông báo", MessageBoxButtons.OK);
            }
            loadSPChay();

        }

        private void btnTKecham_Click(object sender, EventArgs e)
        {
            if (dtpTNgay.Value > dtpDNgay.Value)
            {
                MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.Vui lòng nhập lại.", "Thông báo", MessageBoxButtons.OK);
            }
            loadSPCham();
        }

        private void ThongKeSanPham_Load(object sender, EventArgs e)
        {
            loadSPCham();
            loadSPChay() ;
        }

        private void dtpTNgay_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
