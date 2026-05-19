using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SqlClient;
using System.Security.Policy;
namespace DO_AN_1
{
    public partial class QLHDB : Form
    {
        Database sql = new Database();
        public QLHDB()
        {
            InitializeComponent();

        }
        // Nút thoát quay lại trang chủ
        private void btThoat_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close();
        }

        void LoadData()
        {
            string query = @"Select HD.MaHDB , HD.NgayBan, KH.TenKH , NV.TenNV , HD.TongTienBan , HD.PhuongThucTT 
                             From HOA_DON_BAN HD
                             LEFT JOIN KHACH_HANG KH on HD.MaKH = KH.MaKH 
                             LEFT JOIN NHAN_VIEN NV on HD.MaNV = NV.MaNV ";
            DataTable dt = sql.Dulieu(query);
            dgvQLHD.DataSource = dt;
        }
        private void QLHDB_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvQLHD_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvQLHD.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHDB"].Value.ToString();
                txtTenKH.Text = row.Cells["TenKH"].Value.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value.ToString();
                txtPhuongthucTT.Text = row.Cells["PhuongThucTT"].Value.ToString();
                dtpTime.Text = row.Cells["NgayBan"].Value.ToString();
                numericUpDown1.Text = row.Cells["TongTienBan"].Value.ToString();

            }
        }
       
        private void btThem_Click(object sender, EventArgs e)
        {
            this.Hide();
            HoadonBan hdb = new HoadonBan();
            hdb.ShowDialog();
            this.Close();
        }

        private void btChiTiet_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn hoặc chọn mã hóa đơn để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaHD.Focus();
                return;
            }
            DialogResult drl = MessageBox.Show("Bạn có chắc chắn muốn xem chi tiết hóa đơn này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                string query = "SELECT * FROM CHI_TIET_BAN WHERE MaHDB = '" + txtMaHD.Text + "'";
                DataTable dt = sql.Dulieu(query);
                if (dt.Rows.Count > 0)
                {
                    luugiatri.TenNV_taoHDB = txtTenNV.Text;
                    luugiatri.MaHDBhientai = txtMaHD.Text;
                    luugiatri.TenKHhientai = txtTenKH.Text;
                    this.Hide();
                    ChiTietBan ct = new ChiTietBan();
                    ct.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Hóa đơn này chưa có chi tiết hoặc mã không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }

        private void btXOa_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn hoặc chọn mã hóa đơn để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaHD.Focus();
                return;
            }
            DialogResult drl = MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                string query = "Select MaHDB from HOA_DON_BAN where MaHDB = " + txtMaHD.Text + "";
                DataTable dt = sql.Dulieu(query);
                if (dt.Rows.Count > 0)
                {
                    string XoaHDB = "Delete from HOA_DON_BAN where MaHDB = " + txtMaHD.Text + "";
                    string XoaCTB = "Delete from CHI_TIET_BAN where MaHDB = " + txtMaHD.Text + "";
                    int kq = sql.thucthi(XoaCTB + XoaHDB);
                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa hóa đơn thành công", "Thông báo", MessageBoxButtons.OK);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa hóa đơn không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Hóa đơn này không tồn tại trên hệ thống. Vui lòng nhập Mã hóa đơn khác để tiếp tục xóa", "Thông báo", MessageBoxButtons.OK);
                }
            }
        }

        private void btTim_Click(object sender, EventArgs e)
        {
            string queryTim = @" SELECT HD.MaHDB , HD.NgayBan , HD.TongTienBan , HD.PhuongThucTT , KH.TenKH , NV.TenNV
                             FROM HOA_DON_BAN HD
                             LEFT JOIN NHAN_VIEN NV ON HD.MaNV = NV.MaNV
                             lEFT JOIN KHACH_HANG KH ON HD.MaKH = KH.MaKH 
                             Where 1 = 1 "; // 1 = 1 để nối chuỗi hoặc + chuỗi and cho dễ

            if (txtMaHD.Text == string.Empty && txtTenKH.Text == string.Empty && txtTenNV.Text == string.Empty)
            {
                MessageBox.Show("Nhập Mã hóa đơn - tên khách hàng - tên nhân viên để tìm kiếm hóa đơn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtMaHD.Text != string.Empty)
            {
                queryTim += "AND HD.MaHDB = " + txtMaHD.Text + " ";
            }
            if (txtTenKH.Text != string.Empty)
            {
                queryTim += "AND KH.TenKH LIKE '%" + txtTenKH.Text + "%' ";
            }
            if (txtTenNV.Text != string.Empty)
            {
                queryTim += "AND NV.TenNV LIKE '%" + txtTenNV.Text + "%' ";
            }
            DataTable dt = sql.Dulieu(queryTim);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Tìm kiếm hóa đơn nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvQLHD.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin hóa đơn nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
