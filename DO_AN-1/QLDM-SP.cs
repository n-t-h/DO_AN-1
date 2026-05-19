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
    public partial class QLDM_SP : Form
    {

        Database sql = new Database();
        public QLDM_SP()
        {
            InitializeComponent();
        }
        void Clear()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtMoTa.Clear();
            txtSLT.Clear();
            
        }

        void Loadcbo()
        {
            string query = "SELECT MaLoaiSP  FROM DANH_MUC";
            DataTable dt = sql.Dulieu(query);
            cboMaLoaiSP.DataSource = dt;
            cboMaLoaiSP.DisplayMember = "LoaiSP";
            cboMaLoaiSP.ValueMember = "MaLoaiSP";
            string query2 = "SELECT MaNCC FROM NHA_CUNG_CAP";
            DataTable dt2 = sql.Dulieu(query2);
            cboMaNCC.DataSource = dt2;
            cboMaNCC.DisplayMember = "TenNCC";
            cboMaNCC.ValueMember = "MaNCC";
        }

        // --------------- Load dữ liệu lên DataGridView ----------------------------
        void loadData()
        {
            string query = "SELECT * FROM SAN_PHAM";
            DataTable dt = sql.Dulieu(query);
            dgvQLSP.DataSource = dt;
        }

        private void QLDM_SP_Load(object sender, EventArgs e)
        {
            loadData();
            Loadcbo();
        }

        private void dgvQLSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvQLSP.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                cboMaLoaiSP.Text = row.Cells["MaLoaiSP"].Value.ToString();
                cboMaNCC.Text = row.Cells["MaNCC"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value.ToString();
                txtSLT.Text = row.Cells["SoLuongTon"].Value.ToString();
                txtGiaban.Text = row.Cells["GiaBan"].Value.ToString();
            }
        }
        //--------------- Nút thoát ----------------------------
        private void btExit_Click(object sender, EventArgs e)
        {
            DialogResult drl = MessageBox.Show(" Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                this.Hide();
                TRANG_CHU tc = new TRANG_CHU();
                tc.ShowDialog();
                this.Close();
            }

        }
        // --------------- Nút thêm ----------------------------
        void Add()
        {
            string query = "INSERT INTO SAN_PHAM (MaSP, TenSP, MaLoaiSP, MaNCC, MoTa, GiaBan) VALUES " +
                "('" + txtMaSP.Text+ "' , N'"+ txtTenSP.Text +"','"+ cboMaLoaiSP.Text +"', '"+ cboMaNCC.Text+"', N'"+ txtMoTa.Text +"', '"+ txtGiaban.Text +"')";
            DataTable dt = sql.Dulieu(query);
            if (dt.Rows.Count >= 0)
            {
                MessageBox.Show("Thêm sản phẩm thành công.",  "Thông báo" , MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadData();
                
                Clear();
            }
            else
            {
                MessageBox.Show("Thêm sản phẩm thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private void btThem_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSP.Focus();
                return;
            }
            if (txtTenSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSP.Focus();
                return;
            }
            if (cboMaLoaiSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn mã loại sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaLoaiSP.Focus();
                return;
            }
            if (cboMaNCC.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn mã nhà cung cấp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaNCC.Focus();
                return;
            }
            if (txtMoTa.Text == string.Empty)
            {
                MessageBox.Show("Nhập mô tả cho sản phẩm ", "Thông báo" , MessageBoxButtons.OK , MessageBoxIcon.Warning);
                txtMoTa.Focus();
                return;
            }
            
            if (txtGiaban.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập giá bán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaban.Focus();
                return;
            }
            string query = "SELECT * FROM SAN_PHAM WHERE MaSP = '" + txtMaSP.Text + "'";
            DataTable dt = sql.Dulieu(query);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Mã sản phẩm đã tồn tại. Vui lòng chọn mã khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSP.Focus();
                return;
            }
            else
            {
                Add();
            }
           
        }
        // --------------- Nút sửa ----------------------------

        void Edit()
        {
            string query = "UPDATE SAN_PHAM SET TenSP = N'" + txtTenSP.Text + "', MaLoaiSP = '" + cboMaLoaiSP.Text + "', MaNCC = '" + cboMaNCC.Text + "', MoTa = N'" + txtMoTa.Text + "',  GiaBan = '" + txtGiaban.Text + "' WHERE MaSP = '" + txtMaSP.Text + "'";
            DataTable dt = sql.Dulieu(query);
            if (dt.Rows.Count >= 0)
            {
                MessageBox.Show("Sửa sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadData();
                
                Clear();
            }
            else
            {
                MessageBox.Show("Sửa sản phẩm thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSP.Focus();
                return;
            }
            if (txtTenSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSP.Focus();
                return;
            }
            if (cboMaLoaiSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn mã loại sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaLoaiSP.Focus();
                return;
            }
            if (cboMaNCC.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn mã nhà cung cấp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaNCC.Focus();
                return;
            }
            if (txtMoTa.Text == string.Empty)
            {
                MessageBox.Show("Nhập mô tả cho sản phẩm ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMoTa.Focus();
                return;
            }

            if (txtGiaban.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập giá bán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaban.Focus();
                return;
            }
            
            string query = "SELECT * FROM SAN_PHAM WHERE MaSP = '" + txtMaSP.Text + "'";
            DataTable dt = sql.Dulieu(query);
            if (dt.Rows.Count > 0)
            {
                Edit();
            }
            else
            {
                MessageBox.Show("Mã sản phẩm không tồn tại. Vui lòng kiểm tra lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
        // --------------- Nút xóa ----------------------------
        void Delete()
        {
            string query = "DELETE FROM SAN_PHAM WHERE MaSP = '" + txtMaSP.Text + "'";
            DataTable dt = sql.Dulieu(query);
            if (dt.Rows.Count >= 0)
            {
                MessageBox.Show("Xóa sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadData();
                
                Clear();
            }
            else
            {
                MessageBox.Show("Xóa sản phẩm thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSP.Focus();
                return;
            }
            DialogResult drl = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                string query = "SELECT * FROM SAN_PHAM WHERE MaSP = '" + txtMaSP.Text + "'";
                DataTable dt = sql.Dulieu(query);
                if (dt.Rows.Count > 0)
                {
                    Delete();
                }
                else
                {
                    MessageBox.Show("Mã sản phẩm không tồn tại. Vui lòng kiểm tra lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            
        }

        // -------------- Nút tìm kiếm -------------------------

        void Timkiem()
        {
            string query = "SELECT * FROM SAN_PHAM WHERE  TenSP LIKE N'%" + txtTenSP.Text + "%'";
            DataTable dt = sql.Dulieu(query);
            if (dt.Rows.Count >= 0)
            {
                MessageBox.Show("Tìm kiếm sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvQLSP.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy sản phẩm nào với tên đã nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadData();
               
            }
        }

        private void btTim_Click(object sender, EventArgs e)
        {
           if(txtTenSP.Text == string.Empty)
           {
                MessageBox.Show("Vui lòng nhập tên sản phẩm cần tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSP.Focus();
                return;
           }
            Timkiem();
        }
    }
}
