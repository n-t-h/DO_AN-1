using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace DO_AN_1
{
    public partial class QLTaiKhoan : Form
    {
        QLTK_BUS bus = new QLTK_BUS();
        public QLTaiKhoan()
        {
            InitializeComponent();
            cboQuyenHan.Items.Add("Admin");
            cboQuyenHan.Items.Add("Nhân viên");
        }
        void load()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = bus.GetAll();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value.ToString();
                cboQuyenHan.Text = row.Cells["Quyenhan"].Value.ToString();
                txtTK.Text = row.Cells["TK"].Value.ToString();
                txtMK.Text = row.Cells["MK"].Value.ToString();
            }

        }
        private void QLTaiKhoan_Load(object sender, EventArgs e)
        {
            load();
        }
        // Nút thoát trở về trang chủ
        private void btThoat_Click(object sender, EventArgs e)
        {
   
                this.Hide();
                TRANG_CHU tc = new TRANG_CHU();
                tc.ShowDialog();
                this.Close();

        }
        
        // Nút thêm
        private void btAddTK_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaNV.Focus();
                return;
            }
            if (txtTK.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTK.Focus();
                return;
            }
            if (txtMK.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMK.Focus();
                return;
            }
            if (cboQuyenHan.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn quyền hạn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboQuyenHan.Focus();
                return;
            }

            if (!bus.CheckNhanVien(txtMaNV.Text)) return;

            if (bus.Add(txtTK.Text, txtMK.Text, cboQuyenHan.Text, txtMaNV.Text))
            {
                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK);
                load();
            }
        }

        // Nút sửa
        private void btSuaTK_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaNV.Focus();
                return;
            }
            if (txtTK.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTK.Focus();
                return;
            }
            if (txtMK.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMK.Focus();
                return;
            }
            if (cboQuyenHan.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn quyền hạn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboQuyenHan.Focus();
                return;
            }
            if (!bus.CheckTaiKhoan(txtMaNV.Text))
            {
                MessageBox.Show("Tài khoản không tồn tại", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            if (bus.Update(txtTK.Text, txtMK.Text, cboQuyenHan.Text, txtMaNV.Text))
            {
                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK);
                load();
            }
        }

        
        private void btXoaTK_Click(object sender, EventArgs e)
        {
            DialogResult drt = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa tài khoản này hay không ",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (drt == DialogResult.Yes)
            {
                if (txtMaNV.Text == string.Empty)
                {
                    MessageBox.Show("Vui lòng nhập mã nhân viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMaNV.Focus();
                    return;
                }
                if (!bus.CheckTaiKhoan(txtMaNV.Text))
                {
                    MessageBox.Show("Tài khoản không tồn tại", "Thông báo", MessageBoxButtons.OK);
                    return;
                }

                if (bus.Delete(txtMaNV.Text))
                {
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK);
                    load();
                }
            }
            
        }
    }
}
