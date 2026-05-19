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
    public partial class QLNCC : Form
    {
        QLNCC_BUS bus = new QLNCC_BUS();
        public QLNCC()
        {
            InitializeComponent();
        }

        // ---------------- Phần hiển thị dữ liệu lên datagridview và các textbox ----------------

        // hàm load dữ liệu lên datagridview
        void load()
        {
            dgvQLNCC.AutoGenerateColumns = false;
            
            dgvQLNCC.DataSource = bus.GetAll();
        }

        // load dữ liệu lên datagridview khi form được load
        private void QLNCC_Load(object sender, EventArgs e)
        {
            load();
        }

        // hàm click vào datagridview để hiển thị thông tin lên các textbox
        private void dgvQLNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           if (e.RowIndex >= 0)
           {
                txtMa.Text = dgvQLNCC.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
                txtTen.Text = dgvQLNCC.Rows[e.RowIndex].Cells["TenNCC"].Value.ToString();
                txtSDT.Text = dgvQLNCC.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
                txtDiaChi.Text = dgvQLNCC.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
                txtEmail.Text = dgvQLNCC.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                txtMaNV.Text = dgvQLNCC.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
           }
        }
        // -------------------------------------------------------------------------------------------------------
        // hàm xóa các textbox
        void clear()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
        }

        // Nút thoát
        private void btExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close();

        }

        // ------------------- Phần Thêm Nhà cung cấp mới vào CSDL -------------------

        private void btThem_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == string.Empty)
            {
                MessageBox.Show("Mã nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMa.Focus();
                return;
            }
            if (txtTen.Text == string.Empty)
            {
                MessageBox.Show("Tên nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus(); return;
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
            if (txtDiaChi.Text == string.Empty)
            {
                MessageBox.Show("Địa chỉ không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus(); return;
            }
            if (txtEmail.Text == string.Empty)
            {
                MessageBox.Show("Email không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus(); return;
            }
            bool kq = bus.Them(txtMa.Text,txtTen.Text,txtSDT.Text, txtDiaChi.Text, txtEmail.Text,luugiatri.MaNhanVienhientai);

            if (kq)
            {
                MessageBox.Show("Thêm thành công!");
                load();
                clear();
            }
            else
            {
                MessageBox.Show("Thêm thất bại / bị trùng!");
            }

        }
        
        

        private void btSua_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == string.Empty)
            {
                MessageBox.Show("Mã nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMa.Focus();
                return;
            }
            if (txtTen.Text == string.Empty)
            {
                MessageBox.Show("Tên nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus(); return;
            }
            if (txtSDT.Text == string.Empty )
            {
                MessageBox.Show("Số điện thoại không được để trống! và phải đủ 10 số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus(); return;
            }
            if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là số và đủ 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            if (txtDiaChi.Text == string.Empty)
            {
                MessageBox.Show("Địa chỉ không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus(); return;
            }
            if (txtEmail.Text == string.Empty)
            {
                MessageBox.Show("Email không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus(); return;
            }
            bool kq = bus.Sua(txtMa.Text, txtTen.Text, txtSDT.Text, txtDiaChi.Text, txtEmail.Text, luugiatri.MaNhanVienhientai);

            if (kq)
            {
                MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK);
                load();
                clear();
            }
            else
            {
                MessageBox.Show("Sửa thất bại / trùng dữ liệu!", "Thông báo", MessageBoxButtons.OK);
            }
        }


        private void btXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == string.Empty)
            {
                MessageBox.Show("Mã nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMa.Focus();
                return;
            }

            DialogResult drl = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                bool kq = bus.Xoa(txtMa.Text);
                if (kq)
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK);
                    load();
                    clear();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy mã!", "Thông báo", MessageBoxButtons.OK);
                }
            }

        }
        // ------------------- Phần Tìm kiếm nhà cung cấp trong CSDL -------------------
        private void btTim_Click(object sender, EventArgs e)
        {
            if (txtSDT.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là số và đủ 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            DataTable dt = bus.TimSDT(txtSDT.Text);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Tìm kiếm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvQLNCC.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhà cung cấp nào phù hợp với thông tin đã nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


        }
    }
}
