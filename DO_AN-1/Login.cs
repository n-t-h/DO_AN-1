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

namespace DO_AN_1
{
    public partial class Login : Form
    {
        
        
        Login_BUS bus = new Login_BUS();

        public Login()
        {
            InitializeComponent();
            txtMK.UseSystemPasswordChar = true; // Ẩn mật khẩu khi nhập
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            string TK = txtTK.Text.Trim();
            string MK = txtMK.Text.Trim();
            // Kiểm tra nếu chưa nhập tên đăng nhập hoặc mật khẩu
            if (txtMK.Text == string.Empty )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMK.Focus();
                return;
            }
            if (txtTK.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTK.Focus();
                return;
            }
            DataTable dt = bus.Login(TK, MK);

            if (dt.Rows.Count > 0)
            {
                luugiatri.TKhientai = TK;
                luugiatri.MK = MK;
                luugiatri.QuyenHanhientai = dt.Rows[0]["QuyenHan"].ToString(); 
                luugiatri.MaNhanVienhientai = dt.Rows[0]["MaNV"].ToString();
                luugiatri.TenNhanVienhientai = dt.Rows[0]["TenNV"].ToString();
                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                TRANG_CHU tc = new TRANG_CHU();
                tc.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng! ", "Lỗi" , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ckbHienMK_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbHienMK.Checked)
            {
                txtMK.UseSystemPasswordChar = false; // Hiển thị mật khẩu
            }
            else
            {
                txtMK.UseSystemPasswordChar = true; // Ẩn mật khẩu
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            txtTK.Focus();
        }
    }
}