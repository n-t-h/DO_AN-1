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
    public partial class HoadonBan : Form
    {
        Database sql = new Database();
        public HoadonBan()
        {
            InitializeComponent();
        }
        void Clear()
        {
            cboTenSP.SelectedIndex = -1;
            txtMaSP.Clear();
            txtGiatien.Clear();
            txtSoluong.Value = 1;
            txtSoLuongTon.Clear();
            
        }

        string MaHD_tiep()
        {
     
            {
                // Lấy ID lớn nhất hiện tại + 1 để hiển thị cho người dùng biết
                string query = "SELECT ISNULL(MAX(MaHDB), 0) + 1 FROM HOA_DON_BAN";
                DataTable dt = sql.Dulieu(query);
                return dt.Rows[0][0].ToString();
            }
        }
        private void txtSDT_Leave(object sender, EventArgs e)
        {
            if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
            {
                return;
            }
            string query = "SELECT * FROM KHACH_HANG WHERE SDT = '" + txtSDT.Text + "'";
            DataTable dt = sql.Dulieu(query);

            if (dt.Rows.Count > 0)
            {
                txtMaKH.Text = dt.Rows[0]["MaKH"].ToString();
                txtTenKH.Text = dt.Rows[0]["TenKH"].ToString();
                txtDiachi.Text = dt.Rows[0]["DiaChi"].ToString();
                
                // khóa lại tránh sửa nhầm
                txtMaKH.ReadOnly = true;
                txtTenKH.ReadOnly = true;
               
                txtDiachi.ReadOnly = true;
            }
            
        }


        void LoadcboSP()
        {   
            string query = "Select MaSP,TenSP from SAN_PHAM";
            DataTable dt = sql.Dulieu(query);
            cboTenSP.DataSource = dt;
            cboTenSP.DisplayMember = "TenSP";
            cboTenSP.ValueMember = "MaSP";
            cboTenSP.SelectedIndex = -1;   
        }

        private void cboTenSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenSP.SelectedValue != null && cboTenSP.SelectedIndex != -1)
            {
                // Lấy Mã SP từ ValueMember
                string maDuocChon = cboTenSP.SelectedValue.ToString();

                // Truy vấn lấy Đơn giá từ SQL dựa vào mã này
                string query = "SELECT MaSP, GiaBan , SoLuongTon FROM SAN_PHAM WHERE MaSP = '" + maDuocChon + "'";
                DataTable dt = sql.Dulieu(query);

                if (dt.Rows.Count > 0)
                {
                    txtMaSP.Text = dt.Rows[0]["MaSP"].ToString();
                    txtGiatien.Text = dt.Rows[0]["GiaBan"].ToString();
                    txtSoLuongTon.Text = dt.Rows[0]["SoLuongTon"].ToString();

                }
            }
        }

        private void HoadonBan_Load(object sender, EventArgs e)
        {
            txtTenNV.Text = luugiatri.TenNhanVienhientai;
            txtMaHD.Text = MaHD_tiep();
            cbPTTT.Items.Add("Chuyển khoản");
            cbPTTT.Items.Add("Tiền mặt");
            cbPTTT.Items.Add("Ghi nợ");
            cbPTTT.SelectedIndex = 0;
            LoadcboSP();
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
            if (txtSoluong.Value <= 0)
            {
                MessageBox.Show("Vui lòng chọn số lượng sản phẩm  cần bán lớn hơn 0 ", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            string MaSPchon = cboTenSP.SelectedValue.ToString();
            string checkSLT = "Select SoLuongTon from SAN_PHAM where MaSP = '" + MaSPchon + "'";
            DataTable dt = sql.Dulieu(checkSLT);
            if (dt.Rows.Count <= 0)
            {
                MessageBox.Show("Sản phẩm này đã hết hàng .Vui lòng chọn sản phẩm khác", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            int slt = int.Parse(dt.Rows[0]["SoLuongTon"].ToString());
            int slban = (int)txtSoluong.Value;

            int tongsl = slban;
            foreach (DataGridViewRow row in dgvChiTietTS.Rows)
            {
                if (row.Cells["MaSP"].Value != null &&
                    row.Cells["MaSP"].Value.ToString() == txtMaSP.Text)
                {
                    int slCu = int.Parse(row.Cells["SoLuongBan"].Value.ToString());
                    tongsl += slCu;
                }
            }

            // 4. Check vượt tồn kho
            if (tongsl > slt)
            {
                MessageBox.Show("Số lượng bán vượt quá tồn kho!", "Lỗi");
                return;
            }

            // 5. Tính tiền
            double Gia = double.Parse(txtGiatien.Text);
            double ThanhTien = Gia * slban;

            bool daTonTai = false;

            // 6. Nếu đã có thì cộng dồn
            foreach (DataGridViewRow row in dgvChiTietTS.Rows)
            {
                if (row.Cells["MaSP"].Value != null &&
                    row.Cells["MaSP"].Value.ToString() == txtMaSP.Text)
                {
                    int slCu = int.Parse(row.Cells["SoLuongBan"].Value.ToString());
                    int slMoi = slCu + slban;

                    row.Cells["SoLuongBan"].Value = slMoi;
                    row.Cells["ThanhTien"].Value = slMoi * Gia;

                    daTonTai = true;
                    break;
                }
            }

            // 7. Nếu chưa có thì thêm mới
            if (!daTonTai)
            {
                dgvChiTietTS.Rows.Add(txtMaSP.Text, cboTenSP.Text, slban, Gia, ThanhTien);
            }

            // 8. Tính tổng tiền hóa đơn
            TinhTongTien();

            // 9. Clear input
            Clear();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvChiTietTS.CurrentRow != null)
            {

                // 1. Lấy thông tin mới từ các ô nhập liệu
                int slMoi = (int)txtSoluong.Value;
                double gia = double.Parse(txtGiatien.Text);
                double thanhTienMoi = slMoi * gia;

                // 2. Cập nhật vào dòng đang chọn trong DataGridView
                dgvChiTietTS.CurrentRow.Cells["SoLuongBan"].Value = slMoi;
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
                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này khỏi giỏ hàng?",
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

        private void dgvChiTietTS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dgvChiTietTS.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dgvChiTietTS.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                cboTenSP.Text = row.Cells["TenSP"].Value.ToString();
                txtSoluong.Value = Convert.ToDecimal(row.Cells["SoLuongBan"].Value);
                txtGiatien.Text = row.Cells["GiaBan"].Value.ToString();
                cboTenSP.Enabled = false;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLHDB hd = new QLHDB();
            hd.ShowDialog();
            this.Close();
        }


        void ThemKH()
        {

            string Query = "insert into KHACH_HANG values('" + txtMaKH.Text + "', N'" + txtTenKH.Text + "','" + txtSDT.Text + "',N'" + txtDiachi.Text + "' , '" + luugiatri.MaNhanVienhientai + "')";
            int kq = sql.thucthi(Query);
            if (kq > 0)
            {

                AddHDB();
            }
            else
            {
                MessageBox.Show("Đã có lỗi khi thêm khách hàng mới này.Vui lòng thử lại", "Lỗi", MessageBoxButtons.OK);
                return;
            }
        }

        void AddHDB()
        {
            // 2. Lấy các thông tin cần thiết
            string maHD = txtMaHD.Text;
            DateTime ngayLap = dTpNgayLap.Value;
            

            string pttt = cbPTTT.Text;


            // Làm sạch tổng tiền (xóa dấu phẩy/chấm) trước khi lưu vào SQL
            string tongTienStr = txtTongTien.Text
                                    .Replace("VNĐ", "")
                                    .Replace(",", "")
                                    .Trim();
            double tongTien = double.Parse(tongTienStr);

            // 3. Chèn dữ liệu vào bảng HOA_DON
            // Lưu ý: Tên cột phải khớp với SQL của bạn 
            // 2. Insert vào HOA_DON (Sử dụng maKH vừa tìm được)
            string sqlHD = $"INSERT INTO HOA_DON_BAN (NgayBan, TongTienBan, PhuongThucTT, MaKH, MaNV) " +
                           $"VALUES ('{ngayLap}', {tongTien}, N'{pttt}', '"+ txtMaKH.Text+"', '"+ luugiatri.MaNhanVienhientai +"'); " +
                           $"SELECT SCOPE_IDENTITY();";

            DataTable dtID = sql.Dulieu(sqlHD);
            string maHDVuaTao = dtID.Rows[0][0].ToString();

            // 3. Insert vào CHI_TIET_HOA_DON
            foreach (DataGridViewRow row in dgvChiTietTS.Rows)
            {
                if (!row.IsNewRow && row.Cells["MaSP"].Value != null)
                {
                    string maSP = row.Cells["MaSP"].Value.ToString();
                    string tenSP = row.Cells["TenSP"].Value.ToString();
                    int sl = int.Parse(row.Cells["SoLuongBan"].Value.ToString());
                    string gia = row.Cells["GiaBan"].Value.ToString().Replace(".", "").Replace(",", "");

                    string sqlCT = $"INSERT INTO CHI_TIET_BAN (MaHDB, MaSP, TenSP, SoLuongBan, GiaBan) " +
                                   $"VALUES ({maHDVuaTao}, '{maSP}', N'{tenSP}',{sl}, {gia})";
                    sql.thucthi(sqlCT);
                }
            }

            MessageBox.Show("Thanh toán thành công!");
            this.Hide();
            QLHDB ql = new QLHDB();
            ql.ShowDialog();
            this.Close();

        }

        private void btThanhToan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra giỏ hàng có sản phẩm chưa
            if (dgvChiTietTS.Rows.Count <= 0 || (dgvChiTietTS.Rows.Count == 1 && dgvChiTietTS.Rows[0].IsNewRow))
            {
                MessageBox.Show("Vui lòng thêm sản phẩm vào danh sách trước khi thanh toán!");
                return;
            }
            string sqlTimKH = $"SELECT MaKH FROM KHACH_HANG WHERE SDT = '" + txtSDT.Text + "'";
            DataTable dtKH = sql.Dulieu(sqlTimKH);

            if (dtKH.Rows.Count == 0)
            {
                if (txtTenKH.Text == string.Empty)
                {
                    MessageBox.Show("Vui lòng nhập tên khách hàng.");
                    txtTenKH.Focus();
                    return;
                }

                if (txtDiachi.Text == string.Empty)
                {
                    MessageBox.Show("Vui lòng nhập địa chỉ.");
                    txtDiachi.Focus();
                    return;
                }

                if (txtSDT.Text == string.Empty)
                {
                    MessageBox.Show("Vui lòng nhập số điện thoại.");
                    txtSDT.Focus();
                    return;
                }
                if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
                {
                    MessageBox.Show("Số điện thoại phải là số và đủ 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSDT.Focus();
                    return;
                }
                string queryMaKH = "select * from KHACH_HANG where MaKH = '" + txtMaKH.Text + "'";
                DataTable dlMaKH = sql.Dulieu(queryMaKH);
                if (dlMaKH.Rows.Count > 0)
                {
                    MessageBox.Show("Mã khách hàng đã tồn tại. Vui lòng nhập mã khác.");
                    txtMaKH.Focus();
                    return;
                }
                else
                {
                    string query = "select * from KHACH_HANG where SDT = '" + txtSDT.Text + "'";
                    DataTable dt = sql.Dulieu(query);
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("Số điện thoại đã được sử dụng. Vui lòng nhập số điện thoại khác.");
                        txtSDT.Focus();
                        return;
                    }
                    else
                    {
                        ThemKH();
                    }
                }
            }
            else
            {
                AddHDB();
            }
        }
    }
    
}
