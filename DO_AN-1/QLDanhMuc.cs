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
    public partial class QLDanhMuc : Form
    {
        Database sql = new Database();
        public QLDanhMuc()
        {
            InitializeComponent();
        }

        // Load dữ liệu vào DataGridView
        void loadData()
        {
            string query = "SELECT * FROM DANH_MUC";
            DataTable dt = sql.Dulieu(query);
            dataGridView1.DataSource = dt;
        }

        private void QLDanhMuc_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["MaLoaiSP"].Value.ToString();
                txtTenLoai.Text = row.Cells["LoaiSP"].Value.ToString();

            }
        }

        // ------------------------Thêm mới danh mục-----------------------
        private void btThem_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập Mã loại sản phẩm!");
                txtMaLoai.Focus();
                return;
            }
            if (txtTenLoai.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập Tên loại sản phẩm!");
                txtTenLoai.Focus();
                return;
            }
            string checkMaLoai = "Select * from DANH_MUC where MaLoaiSP = '" + txtMaLoai.Text + "'";
            DataTable dt = sql.Dulieu(checkMaLoai);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Mã loại sản phẩm đã tồn tại!");  
                txtMaLoai.Focus();
                return;
            }
            else
            {
                string query = "INSERT INTO DANH_MUC (MaLoaiSP, LoaiSP) VALUES ('" + txtMaLoai.Text + "', N'" + txtTenLoai.Text + "')";
                int kq = sql.thucthi(query);
                if (kq > 0)
                {
                    MessageBox.Show("Thêm danh mục thành công !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadData();
                    txtMaLoai.Clear();
                    txtTenLoai.Clear();
                }
                else
                {
                    MessageBox.Show("Thêm danh mục thất bại !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        // ------------------------Sửa danh mục-----------------------
        private void btSua_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập Mã loại sản phẩm!");
                txtMaLoai.Focus();
                return;
            }
            if (txtTenLoai.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập Tên loại sản phẩm!");
                txtTenLoai.Focus();
                return;
            }
            string checkMaLoai = "Select * from DANH_MUC where MaLoaiSP = '" + txtMaLoai.Text + "'";
            DataTable dt = sql.Dulieu(checkMaLoai);
            if (dt.Rows.Count > 0)
            {
                string query = "UPDATE DANH_MUC SET LoaiSP = N'" + txtTenLoai.Text + "' WHERE MaLoaiSP = '" + txtMaLoai.Text + "'";
                int kq = sql.thucthi(query);
                if (kq > 0)
                {
                    MessageBox.Show("Sửa danh mục thành công !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadData();
                    txtMaLoai.Clear();
                    txtTenLoai.Clear();
                }
                else
                {
                    MessageBox.Show("Sửa danh mục thất bại !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Mã loại sản phẩm không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaLoai.Focus();
                return;
            }
        }
        // ------------------------Xóa danh mục-----------------------
        private void btXoa_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập Mã loại sản phẩm!");
                txtMaLoai.Focus();
                return;
            }
            DialogResult drl = MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                    string query = "DELETE FROM DANH_MUC WHERE MaLoaiSP = '" + txtMaLoai.Text + "'";
                    int kq = sql.thucthi(query);
                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa danh mục thành công !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadData();
                        txtMaLoai.Clear();
                        txtTenLoai.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Xóa danh mục thất bại mã không tồn tại hoặc đã bị xóa trc đó rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
            }
            
        }

        private void btTimkiem_Click(object sender, EventArgs e)
        {
            if (txtTenLoai.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập Tên loại sản phẩm để tìm kiếm!");
                txtTenLoai.Focus();
                return;
            }

            string query = "SELECT * FROM DANH_MUC WHERE LoaiSP LIKE N'%" + txtTenLoai.Text + "%'";
            DataTable dt = sql.Dulieu(query);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Tìm kiếm danh mục thành công !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy danh mục nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            DialogResult drl = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                this.Hide();
                TRANG_CHU tc = new TRANG_CHU();
                tc.ShowDialog();
                this.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
