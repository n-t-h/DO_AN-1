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
    public partial class QLNV : Form
    {
        QLNV_BUS bus = new QLNV_BUS();
        public QLNV()
        {
            // Giới tính
            InitializeComponent();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");

            // chức vụ 
            cboChucVu .Items.Add("Quản lý");
            cboChucVu.Items.Add("Nhân viên");
        }

        // hàm load dữ liệu lên datagridview
        void load()
        {
            dgvNV.AutoGenerateColumns = false;
            dgvNV.DataSource = bus.GetAll();
        }

        // hàm click vào datagridview để hiển thị dữ liệu lên các textbox và combobox
        private void dgvNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNV.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value.ToString();
                txtDiachi.Text = row.Cells["DiaChi"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();
                cboChucVu.Text = row.Cells["ChucVu"].Value.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                txtTime.Text = row.Cells["Time"].Value.ToString();
                txtLuongCB.Text = row.Cells["LuongCB"].Value.ToString();
            }
        }

        // hàm load form
        private void QLNV_Load(object sender, EventArgs e)
        {
            load();
        }
        // nút thoát
        private void btThoat_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close();
        }

        // hàm xóa dữ liệu trên ô texxtbox và combobox
        void clear()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtDiachi.Clear();
            txtSDT.Clear();
            cboChucVu.SelectedIndex = -1;
            cboGioiTinh.SelectedIndex = -1;
            txtLuongCB.Clear();
        }

       
       
        // nút thêm nhân viên
        private void btThem_Click(object sender, EventArgs e)
        { 
            if (txtMaNV.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }
            if (txtTenNV.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;
            }
            if (txtDiachi.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập địa chỉ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (cboGioiTinh.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGioiTinh.Focus();
                return;
            }
            if (cboChucVu.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboChucVu.Focus();
                return;
            }
            if (txtTime.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập thời gian làm việc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTime.Focus();
                return; 
            }
            if (txtLuongCB.Text == string.Empty || !txtLuongCB.Text.All(char.IsDigit))
            {
                MessageBox.Show("Vui lòng nhập lương cơ bản và nhập bằng số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuongCB.Focus();
                return;
            }
            if (txtSDT.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            // kiểm tra số điện thoại có phải là số hay ko và phải đủ 10 số

            if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là số và đủ 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            if (bus.CheckMaNV(txtMaNV.Text))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại!", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            if (bus.CheckSDT(txtSDT.Text))
            {
                MessageBox.Show("SĐT đã tồn tại!", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            if (bus.Add(
                txtMaNV.Text,
                txtTenNV.Text,
                txtDiachi.Text,
                cboChucVu.Text,
                cboGioiTinh.Text,
                txtSDT.Text,
                txtLuongCB.Text))
            {
                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK);
                load();
            }

        }

       
        private void btSua_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }
            if(txtTenNV.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;
            }
            if (txtDiachi.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập địa chỉ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (cboGioiTinh.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGioiTinh.Focus();
                return;
            }

            if (cboChucVu.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboChucVu.Focus();
                return;
            }
            if (txtTime.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập thời gian làm việc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTime.Focus();
                return;
            }
            if (txtLuongCB.Text == string.Empty || !txtLuongCB.Text.All(char.IsDigit))
            {
                MessageBox.Show("Vui lòng nhập lương cơ bản và nhập bằng số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuongCB.Focus();
                return;
            }
            if (txtSDT.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            // kiểm tra số điện thoại có phải là số hay ko và phải đủ 10 số

            if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là số và đủ 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            if (bus.CheckSDTUpdate(txtSDT.Text, txtMaNV.Text))
            {
                MessageBox.Show("SĐT đã tồn tại!", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            if (bus.Update(
                txtMaNV.Text,
                txtTenNV.Text,
                txtDiachi.Text,
                cboChucVu.Text,
                cboGioiTinh.Text,
                txtSDT.Text,
                txtLuongCB.Text))
            {
                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK);
                load();
            }
        }
       
        private void btXoa_Click(object sender, EventArgs e)
        {   
            DialogResult drt = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này hay không? ",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (drt == DialogResult.Yes)
            {
                if (txtMaNV.Text == string.Empty)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNV.Focus();
                    return;
                }
                if (bus.Delete(txtMaNV.Text))
                {
                    MessageBox.Show("Xóa thành công","Thông báo", MessageBoxButtons.OK);
                    load();
                }
            }
        }
    }
}
