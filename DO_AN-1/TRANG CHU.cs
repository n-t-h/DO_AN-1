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
    public partial class TRANG_CHU : Form
    {
        public TRANG_CHU()
        {
            InitializeComponent();
        }

        private void quanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (luugiatri.QuyenHanhientai == "Admin")
            {
                this.Hide();
                QLTaiKhoan qltk = new QLTaiKhoan();
                qltk.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        

        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            DoiMK doimk = new DoiMK();
            doimk.ShowDialog();
            this.Close();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult drt = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất hay không ",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (drt == DialogResult.Yes)
            {
                this.Hide();
                Login lg = new Login();
                lg.ShowDialog();
                this.Close();
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult drt = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát hay không ",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (drt == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (luugiatri.QuyenHanhientai == "Admin")
            {
                this.Hide();
                QLNV qlnv = new QLNV();
                qlnv.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền hạn để thực hiện chức năng này","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }


        }

        private void quảnLýTàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLKH qlkh = new QLKH();
            qlkh.ShowDialog();
            this.Close();
        }

        private void quảnLýNhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLNCC qlcc = new QLNCC();
            qlcc.ShowDialog();
            this.Close();
        }

        private void quảnLýDanhMụcSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLDM_SP qldm = new QLDM_SP();
            qldm.ShowDialog();
            this.Close();
        }

        private void quảnLýDanhMụcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLDanhMuc dm = new QLDanhMuc();
            dm.ShowDialog();
            this.Close(); 
        }

        private void hóaĐơnNhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLHDN qlhdn = new QLHDN();
            qlhdn.ShowDialog();
            this.Close();
        }
        private void báoCáoDoanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (luugiatri.QuyenHanhientai == "Admin")
            {
                this.Hide();
                BCDT bc = new BCDT();
                bc.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }


        private void thốngKêSảnPhẩmBánChạyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            ThongKeSanPham spbc = new ThongKeSanPham();
            spbc.ShowDialog();
            this.Close();
        }

        private void quảnLýHóaĐơnBánToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLHDB ql = new QLHDB();
            ql.ShowDialog();
            this.Close();
        }

        private void tìmKiêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            QLKhohang tk = new QLKhohang();
            tk.ShowDialog();
            this.Close();
        }

       

        private void thốngKêSảnPhẩmBánChậmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (luugiatri.QuyenHanhientai == "Admin")
            {
                this.Hide();
                ThongKeSanPham tk = new ThongKeSanPham();
                tk.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập vào chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}