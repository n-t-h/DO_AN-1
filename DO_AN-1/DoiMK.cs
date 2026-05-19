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
using System.Xml.Serialization;

namespace DO_AN_1
{
    public partial class DoiMK : Form
    {
        DoiMK_BUS bus = new DoiMK_BUS();

        public DoiMK()
        {
            InitializeComponent();
        }
        //  hàm cập nhật mật khẩu mới
        // CHECK mật khẩu cũ
        void ktraMKC()
        {
            string mkHienTai = bus.GetMK(luugiatri.MaNhanVienhientai);

            if (mkHienTai == null)
            {
                MessageBox.Show("Không tìm thấy tài khoản!");
                return;
            }

            if (txtMKC.Text.Trim() != mkHienTai)
            {
                MessageBox.Show("Mật khẩu cũ không đúng!");
                txtMKC.Focus();
                return;
            }

            up();
        }

        // UPDATE mật khẩu
        void up()
        {
            if (bus.DoiMatKhau(luugiatri.MaNhanVienhientai, txtMKM.Text))
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                Clear();
            }
            else
            {
                MessageBox.Show("Đổi mật khẩu thất bại!");
            }
        }

        // hàm xóa dữ liệu sau khi đổi mật khẩu thành công
        void Clear()
        {
            txtMKC.Text = string.Empty;
            txtMKM.Text = string.Empty;
            txtMKC.Focus();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtMKC.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMKC.Focus();
                return;
            }
            if (txtMKM.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMKM.Focus();
                return;
            }
            if (txtMKC.Text == txtMKM.Text)
            {
                MessageBox.Show("Mật khẩu mới không được trùng với mật khẩu cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMKM.Focus();
                return;
            }
            ktraMKC();

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close(); 
        }

        
    }
}
