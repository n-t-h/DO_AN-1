using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_1
{
    public partial class QLHDN : Form
    {
        Database sql = new Database();
        public QLHDN()
        {
            InitializeComponent();
            cboPTTT.Items.Add("Chuyển khoản");
            cboPTTT.Items.Add("Tiền mặt");
            cboPTTT.Items.Add("Ghi nợ");
        }
        
        void loadData()
        {
            string query = @" SELECT HD.MaHDN , HD.NgayNhap , HD.TongTienNhap , HD.PhuongThucTT , NCC.TenNCC , NV.TenNV
                             FROM HOA_DON_NHAP HD
                             LEFT JOIN NHAN_VIEN NV ON HD.MaNV = NV.MaNV
                             lEFT JOIN NHA_CUNG_CAP NCC ON HD.MaNCC = NCC.MaNCC ";

            DataTable dt = sql.Dulieu(query);
            dgvQLHD.DataSource = dt;
           
        }
        private void QLHDN_Load(object sender, EventArgs e)
        {
            loadData();
        }
        private void dgvQLHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvQLHD.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHDN"].Value.ToString();
                dtpTime.Text = row.Cells["NgayNhap"].Value.ToString();
                txtNV.Text = row.Cells["TenNV"].Value.ToString();
                txtNCC.Text = row.Cells["TenNCC"].Value.ToString();
                txtTongTien.Text = row.Cells["TongTienNhap"].Value.ToString();
                cboPTTT.Text = row.Cells["PhuongThucTT"].Value.ToString();

            }
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            this.Hide();
            HoadonNhap hd = new HoadonNhap();
            hd.ShowDialog();
            this.Close();
        }

        private void btChiTiet_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == string.Empty )
            {
                MessageBox.Show("Vui lòng chọn Mã hóa đơn cần xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult drl = MessageBox.Show("Bạn có chắc chắn muốn xem chi tiết hóa đơn này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                string query = "SELECT * FROM CHI_TIET_NHAP WHERE MaHDN = '"+ txtMaHD.Text +"'";
                DataTable dt = sql.Dulieu(query);
                if (dt.Rows.Count > 0)
                {
                    luugiatri.TenNV_taoHD = txtNV.Text;
                    luugiatri.MaHDhientai = txtMaHD.Text;
                    luugiatri.TenNCChientai = txtNCC.Text;
                    this.Hide();
                    ChiTietNhap ct = new ChiTietNhap();
                    ct.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Hóa đơn này chưa có chi tiết hoặc mã không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }

        private void btTim_Click(object sender, EventArgs e)
        {
            string queryTim = @" SELECT HD.MaHDN , HD.NgayNhap , HD.TongTienNhap , HD.PhuongThucTT , NCC.TenNCC , NV.TenNV
                             FROM HOA_DON_NHAP HD
                             LEFT JOIN NHAN_VIEN NV ON HD.MaNV = NV.MaNV
                             lEFT JOIN NHA_CUNG_CAP NCC ON HD.MaNCC = NCC.MaNCC 
                             Where 1 = 1 "; // 1 = 1 để nối chuỗi hoặc + chuỗi and cho dễ
            
            if (txtMaHD.Text == string.Empty && txtNCC.Text == string.Empty && txtNV.Text == string.Empty)
            {
               MessageBox.Show("Nhập Mã hóa đơn - tên nhà cung cấp - tên nhân viên để tìm kiếm hóa đơn", "Thông báo" , MessageBoxButtons.OK , MessageBoxIcon.Warning);
               return;
            }
            if (txtMaHD.Text != string.Empty)
            {
                queryTim += "AND HD.MaHDN = " + txtMaHD.Text + " "; 
            }
            if (txtNCC.Text != string.Empty)
            {
                queryTim += "AND NCC.TenNCC LIKE '%" + txtNCC.Text + "%' ";
            }
            if (txtNV.Text != string.Empty)
            {
                queryTim += "AND NV.TenNV LIKE '%" + txtNV.Text + "%' ";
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

        private void btXOa_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập Mã Hóa Đơn Nhập để xóa " , "Thông báo" , MessageBoxButtons.OK );
                txtMaHD.Focus();
                return;
            }
     
            DialogResult drl = MessageBox.Show("Bạn có muốn xóa hóa đơn này không", " Thông báo", MessageBoxButtons.YesNo , MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                string checkMaHD = "Select MaHDN from HOA_DON_NHAP where MaHDN = " + txtMaHD.Text + "";
                DataTable dt = sql.Dulieu(checkMaHD);
                if (dt.Rows.Count > 0)
                {
                    string query1 = "DELETE from CHI_TIET_NHAP Where MaHDN = " + txtMaHD.Text + "";
                    string query2 = "DELETE from HOA_DON_NHAP Where MaHDN = " + txtMaHD.Text + "";
                    int kq = sql.thucthi(query1 + query2);
                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa hóa đơn thành công ", "Thông báo", MessageBoxButtons.OK);
                        loadData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa hóa đơn thất bại - Hóa đơn không tồn tại hoặc đã được xóa ", "Thông báo", MessageBoxButtons.OK);
                    }
                }
                else
                {
                    MessageBox.Show("Mã hóa đơn này không tồn tại trên hệ thống. Vui lòng chọn hoặc nhập mã khác để tiếp tục xóa", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
            }
            
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            DialogResult drl = MessageBox.Show("Bạn có chắc muốn quay lại trang chủ không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                this.Hide();
                TRANG_CHU tc = new TRANG_CHU();
                tc.ShowDialog();
                this.Close();
            }
        }
    }
}
