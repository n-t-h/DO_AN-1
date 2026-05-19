using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_1
{
    public partial class HoadonNhap : Form
    {
        Database sql = new Database();
        public HoadonNhap()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLHDN hd = new QLHDN();
            hd.ShowDialog();
            this.Close();
        }
        // biến kiểm soát load
        bool isLoading = false;

        // load Sản phẩm chọn tên tự hiện mã
        void LoadcboSP()
        {
            isLoading = true;
            string query = "Select MaSP,TenSP from SAN_PHAM";
            DataTable dt = sql.Dulieu(query);
            cboTenSP.DataSource = dt;
            cboTenSP.DisplayMember = "TenSP";
            cboTenSP.ValueMember = "MaSP";
            cboTenSP.SelectedIndex = -1;
            isLoading = false;
        }
        // hàm lấy mã hóa đơn tiếp theo bằng cách lấy mã lớn nhất + 1
        string MaHD_Tiep()
        {
            // Lấy ID lớn nhất hiện tại + 1 để hiển thị cho người dùng biết
            string query = "SELECT ISNULL(MAX(MaHDN), 0) + 1 FROM HOA_DON_NHAP";
            DataTable dt = sql.Dulieu(query);
            return dt.Rows[0][0].ToString();
        }

        // hàm xóa dữ liệu trên ô textbox
        void Clear()
        {
            cboTenSP.SelectedIndex = -1;
            txtMaSP.Clear();
            txtGiaTien.Value = 0;
            txtSoluong.Value = 1;
            dtpHSD.Value = DateTime.Now;
        }
        private void HoadonNhap_Load(object sender, EventArgs e)
        {
            txtTenNV.Text = luugiatri.TenNhanVienhientai;
            txtMaHD.Text = MaHD_Tiep();
            cbPTTT.Items.Add("Chuyển khoản");
            cbPTTT.Items.Add("Tiền mặt");
            cbPTTT.Items.Add("Ghi nợ");
            cbPTTT.SelectedIndex = 0;
            LoadcboSP();

        }
        // Nhập số điện thoại đẩy dữ liệu liên quan vào ô txt 
        private void txtSDT_Leave(object sender, EventArgs e)
        {
            if (!txtSDT.Text.All(char.IsDigit))
            {
                return;
            }
            if (txtSDT.Text.Length != 10)
            {
                return;
            }
            string query = "SELECT * FROM NHA_CUNG_CAP WHERE SDT = '" + txtSDT.Text + "'";
            DataTable dt = sql.Dulieu(query);

            if (dt.Rows.Count > 0)
            {
                txtMaNCC.Text = dt.Rows[0]["MaNCC"].ToString();
                txtTenNCC.Text = dt.Rows[0]["TenNCC"].ToString();
                txtDiachi.Text = dt.Rows[0]["DiaChi"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                // khóa lại tránh sửa nhầm
                txtMaNCC.ReadOnly = true;
                txtTenNCC.ReadOnly = true;
                txtEmail.ReadOnly = true;
                txtDiachi.ReadOnly = true;
            }
            
        }

        // khi chọn tên sản phẩm thì đẩy mã sản phẩm vào ô txtMaSP
        private void cboTenSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading)  return; 
            if (cboTenSP.SelectedIndex != -1) 
            {
                txtMaSP.Text = cboTenSP.SelectedValue.ToString();
            }
        }
        // hàm tính tổng tiền 
        void TinhTongTien()
        {
            double tong = 0;
            foreach (DataGridViewRow row in dgvChiTietTS.Rows)
            {
                if (!row.IsNewRow && row.Cells["ThanhTien"].Value != null)
                {
                    // Xóa dấu phân cách nếu có để tránh lỗi Format
                    string value = row.Cells["ThanhTien"].Value.ToString();
                    if (double.TryParse(value, out double thanhTien))
                    {
                        tong += thanhTien;
                    }
                }
                txtTongTien.Text = tong.ToString("N0") + " VNĐ"; 
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn tên sản phẩm để hiển thị mã SP.", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            if (cboTenSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn tên sản phẩm trước khi thêm vào", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            // tính giá tiền để add vào ô thành tiền
            double Gia = double.Parse(txtGiaTien.Text);
            int sl = (int)txtSoluong.Value;
            double ThanhTien = Gia * sl;

            bool daTonTai = false;

            // 🔥 kiểm tra trùng mã SP
            foreach (DataGridViewRow row in dgvChiTietTS.Rows)
            {
                if (row.Cells["MaSP"].Value != null &&
                    row.Cells["MaSP"].Value.ToString() == txtMaSP.Text)
                {
                    // cộng dồn số lượng
                    int slCu = int.Parse(row.Cells["SoLuong"].Value.ToString());
                    int slMoi = slCu + sl;
                    row.Cells["SoLuong"].Value = slMoi;

                    // cập nhật lại thành tiền
                    row.Cells["ThanhTien"].Value = slMoi * Gia;

                    daTonTai = true;
                    break;
                }
            }

            // nếu chưa có thì thêm mới
            if (!daTonTai)
            {
                dgvChiTietTS.Rows.Add(txtMaSP.Text, cboTenSP.Text, sl, Gia, dtpHSD.Value, ThanhTien);
            }

            TinhTongTien();
            Clear();

        }

        private void dgvChiTietTS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dgvChiTietTS.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dgvChiTietTS.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                cboTenSP.Text = row.Cells["TenSP"].Value.ToString();
                txtSoluong.Text = row.Cells["SoLuong"].Value.ToString() ;
                txtGiaTien.Text = row.Cells["Dongia"].Value.ToString();
                dtpHSD.Text = row.Cells["HSD"].Value.ToString();
                cboTenSP.Enabled = false;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvChiTietTS.CurrentRow != null)
            {

                // 1. Lấy thông tin mới từ các ô nhập liệu
                int slMoi = (int)txtSoluong.Value;
                double gia = double.Parse(txtGiaTien.Text);
                double thanhTienMoi = slMoi * gia;

                // 2. Cập nhật vào dòng đang chọn trong DataGridView
                dgvChiTietTS.CurrentRow.Cells["SoLuong"].Value = slMoi;
                dgvChiTietTS.CurrentRow.Cells["ThanhTien"].Value = thanhTienMoi;

                // 3. Tính lại tổng hóa đơn
                TinhTongTien();

                // 4. Mở lại ComboBox và thông báo
                cboTenSP.Enabled = true;
                MessageBox.Show("Đã cập nhật số lượng!");
                Clear();
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có chọn dòng nào không
            if (dgvChiTietTS.CurrentRow != null && !dgvChiTietTS.CurrentRow.IsNewRow)
            {
                // Hỏi xác nhận trước khi xóa
                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    // Xóa dòng đang chọn
                    dgvChiTietTS.Rows.Remove(dgvChiTietTS.CurrentRow);

                    // Cập nhật lại tổng tiền sau khi xóa
                    TinhTongTien();
                    Clear();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }
        }

        void ThemNCC()
        {
            string themncc = @"Insert into NHA_CUNG_CAP (MaNCC, TenNCC, DiaChi, Email, SDT, MaNV) 
                                       VALUES ('" + txtMaNCC.Text + "', N'" + txtTenNCC.Text + "', N'" + txtDiachi.Text + "' , '" + txtEmail.Text + "', '" + txtSDT.Text + "', '" + luugiatri.MaNhanVienhientai + "')";
            int kq = sql.thucthi(themncc);
            if (kq > 0)
            {
                AddHDN();
            }
            else
            {
                MessageBox.Show("Đã có lỗi khi thêm NCC mới này.Vui lòng thử lại", "Lỗi", MessageBoxButtons.OK);
                return;
            }
        }

        void AddHDN()
        {
            string tongTienStr = txtTongTien.Text
                                        .Replace("VNĐ", "")
                                        .Replace(",", "")
                                        .Trim();

            double tongTien = double.Parse(tongTienStr);

            //2 .Insert vào bảng Hóa đơn nhập
            string sqlHD = $"Insert into HOA_DON_NHAP (NgayNhap, TongTienNhap, PhuongThucTT, MaNV, MaNCC)" +
                           $"Values ('" + dTpNgayLap.Value + "', " + tongTien + ", N'" + cbPTTT.Text + "', '" + luugiatri.MaNhanVienhientai + "', '" + txtMaNCC.Text + "') " +
                           $"SELECT SCOPE_IDENTITY();";

            DataTable dtHD = sql.Dulieu(sqlHD);
            string MaHDvuatao = dtHD.Rows[0][0].ToString();

            foreach (DataGridViewRow row in dgvChiTietTS.Rows)
            {
                if (!row.IsNewRow && row.Cells["MaSP"].Value != null)
                {
                    string maSP = row.Cells["MaSP"].Value.ToString();
                    string TenSP = row.Cells["TenSP"].Value.ToString();

                    int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    double gia = Convert.ToDouble(row.Cells["Dongia"].Value);

                    DateTime hsd = (DateTime)row.Cells["HSD"].Value;
                    string HSD = hsd.ToString("yyyy-MM-dd");



                    string sqlCT = $"INSERT INTO CHI_TIET_NHAP (MaHDN, MaSP, TenSP, SoLuongNhap, GiaNhap, HSD) " +
                                   $"VALUES ({MaHDvuatao}, '{maSP}',N'{TenSP}', {sl}, {gia},'{HSD}')";
                    sql.thucthi(sqlCT);
                }
            }

            MessageBox.Show("Thanh toán thành công!");
            this.Hide();
            QLHDN ql = new QLHDN();
            ql.ShowDialog();
            this.Close();
        }

        private void btThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvChiTietTS.Rows.Count <= 0 || (dgvChiTietTS.Rows.Count == 1 && dgvChiTietTS.Rows[0].IsNewRow))
            {
                MessageBox.Show("Vui lòng thêm sản phẩm vào danh sách trước khi thanh toán!");
                return;
            }
            string SqlTimKH = "Select MaNCC from NHA_CUNG_CAP where SDT ='" + txtSDT.Text + "'";
            DataTable dt = sql.Dulieu(SqlTimKH);
            if (dt.Rows.Count == 0)
            {
                if (txtMaNCC.Text == string.Empty)
                {
                    MessageBox.Show("Mã nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNCC.Focus();
                    return;
                }
                if (txtTenNCC.Text == string.Empty)
                {
                    MessageBox.Show("Tên nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenNCC.Focus(); return;
                }
                if (txtSDT.Text == string.Empty)
                {
                    MessageBox.Show("Số điện thoại không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSDT.Focus(); return;
                }
                if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
                {
                    MessageBox.Show("Số điện thoại phải là số và đủ 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSDT.Focus();
                    return;
                }
                if (txtDiachi.Text == string.Empty)
                {
                    MessageBox.Show("Địa chỉ không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiachi.Focus(); return;
                }
                if (txtEmail.Text == string.Empty)
                {
                    MessageBox.Show("Email không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus(); return;
                }
                string queryMaNCC = "select * from NHA_CUNG_CAP where MaNCC = '" + txtMaNCC.Text + "'";
                DataTable dtma = sql.Dulieu(queryMaNCC);
                if (dtma.Rows.Count > 0)
                {
                    MessageBox.Show("Mã nhà cung cấp đã tồn tại. Vui lòng nhập mã khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNCC.Focus();
                    return;
                }
                else
                {
                    string querySDT = "select * from NHA_CUNG_CAP where SDT = '" + txtSDT.Text + "'";
                    DataTable dta = sql.Dulieu(querySDT);
                    if (dta.Rows.Count > 0)
                    {
                        MessageBox.Show("Số điện thoại đã được sử dụng. Vui lòng nhập số điện thoại khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtSDT.Focus(); return;
                    }
                    else
                    {
                        string queryEmail = "select * from NHA_CUNG_CAP where Email = '" + txtEmail.Text + "'";
                        DataTable dtb = sql.Dulieu(queryEmail);
                        if (dtb.Rows.Count > 0)
                        {
                            MessageBox.Show("Email đã được sử dụng. Vui lòng nhập email khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtEmail.Focus(); return;
                        }
                        else
                        {
                            ThemNCC();
                        }
                    }
                }
            }
            else
            {
                AddHDN();
            }

        }

        
    }
}
