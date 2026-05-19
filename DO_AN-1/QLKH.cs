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
    public partial class QLKH : Form
    {
        QLKH_BUS bus = new QLKH_BUS();

        public QLKH()
        {
            InitializeComponent();
        }

        // hàm load dữ liệu lên datagridview
        void load()
        {
            dgvQLKH.AutoGenerateColumns = false;
            dgvQLKH.DataSource = bus.GetAll();
        }

        // hàm xóa
        void clear()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtMaNV.Clear();
        }


        private void QLKH_Load(object sender, EventArgs e)
        {
            load();
        }

        // hàm click vào datagridview để hiển thị thông tin lên các textbox
        private void dgvQLKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaKH.Text = dgvQLKH.Rows[e.RowIndex].Cells["MaKH"].Value.ToString();
                txtTenKH.Text = dgvQLKH.Rows[e.RowIndex].Cells["TenKH"].Value.ToString();
                txtSDT.Text = dgvQLKH.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
                txtDiaChi.Text = dgvQLKH.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
                txtMaNV.Text = dgvQLKH.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
            }
        }
        // HÀM THÊM KHÁCH HÀNG MỚI VÀO CSDL
       
        private void btThem_Click(object sender, EventArgs e)
        {
            if (txtTenKH.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.");
                txtTenKH.Focus();
                return;
            }

            if (txtDiaChi.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập địa chỉ.");
                txtDiaChi.Focus();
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

            bool kq = bus.Them(txtMaKH.Text, txtTenKH.Text, txtSDT.Text, txtDiaChi.Text, luugiatri.MaNhanVienhientai);

            if (kq)
            {
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load();
                clear();
            }
            else
            {
                MessageBox.Show("Thêm khách hàng thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void btExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close();
        }

        
        private void btSua_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mã khách hàng.");
                txtMaKH.Focus();
                return;
            }
            if (txtTenKH.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.");
                txtTenKH.Focus();
                return;
            }

            if (txtDiaChi.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập địa chỉ.");
                txtDiaChi.Focus();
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
            bool kq = bus.Sua(txtMaKH.Text, txtTenKH.Text, txtSDT.Text, txtDiaChi.Text, luugiatri.MaNhanVienhientai);

            if (kq)
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load();
                clear();
            }
            else
            {
                MessageBox.Show("Cập nhật khách hàng thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // hàm xóa

     

        private void btXoa_Click(object sender, EventArgs e)
        {

            DialogResult drl = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này không?",
                " Xác nhận xóa ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (drl == DialogResult.Yes)
            {
                if (txtMaKH.Text == string.Empty)
                {
                    MessageBox.Show("Vui lòng nhập mã khách hàng.");
                    txtMaKH.Focus();
                    return;
                }
                bool kq = bus.Xoa(txtMaKH.Text);

                if (kq)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load();
                    clear();
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        // hàm tìm kiếm khách hàng 
        
        private void btTim_Click(object sender, EventArgs e)
        {
            if (txtSDT.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại khách hàng cần tìm kiếm.");
                txtSDT.Focus();
                return;
            }
            if (!txtSDT.Text.All(char.IsDigit) || txtSDT.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là số và đủ 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            DataTable dt = bus.Tim(txtSDT.Text);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Tìm kiếm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvQLKH.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng nào phù hợp với thông tin đã nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
        }
            
    }
}

