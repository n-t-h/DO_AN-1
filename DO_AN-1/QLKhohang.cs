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
    public partial class QLKhohang : Form
    {
        Database sql = new Database();
        public QLKhohang()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRANG_CHU tc = new TRANG_CHU();
            tc.ShowDialog();
            this.Close();
        }
        void LoadData()
        {
           string query = @"
        SELECT 
            n.MaHDN,
            n.MaSP,
            n.TenSP,
            n.SoLuongNhap,
            n.GiaNhap,
            (
                SELECT TOP 1 GiaBan 
                FROM CHI_TIET_BAN b 
                WHERE b.MaSP = n.MaSP
                ORDER BY b.MaSP
            ) AS GiaBan,
            n.HSD
        FROM CHI_TIET_NHAP n";


            DataTable dt = sql.Dulieu(query);
            dgvSanPham.AutoGenerateColumns = true;
            dgvSanPham.DataSource = dt;
        
            // 👉 Tính tổng
            int tongSP = dt.Rows.Count;
            int tongSL = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["SoLuongNhap"] != DBNull.Value)
                    tongSL += Convert.ToInt32(row["SoLuongNhap"]);
            }

            txtTongSP.Text = tongSP.ToString();
            txtTongSLTon.Text = tongSL.ToString();
        }
        void TinhTong(DataTable dt)
        {
            int tongSP = dt.Rows.Count;
            int tongSL = 0;

            foreach (DataRow row in dt.Rows)
            {
                tongSL += Convert.ToInt32(row["SoLuongNhap"]);
            }

            txtTongSP.Text = tongSP.ToString();
            txtTongSLTon.Text = tongSL.ToString();
        }
        void LocDuLieu()
        {
            string query = "";

            if (rbToanBo.Checked)
                query = "SELECT * FROM CHI_TIET_NHAP";

            else if (rbHetHSD.Checked)
                query = "SELECT * FROM CHI_TIET_NHAP WHERE HSD < GETDATE()";

            else if (rbSapHetHSD.Checked)
                query = "SELECT * FROM CHI_TIET_NHAP WHERE HSD BETWEEN GETDATE() AND DATEADD(DAY, 7, GETDATE())";

            else if (rbHetHang.Checked)
                query = "SELECT * FROM CHI_TIET_NHAP WHERE SoluongNhap = 0";

            else if (rbSapHetHang.Checked)
                query = "SELECT * FROM CHI_TIET_NHAP WHERE SoLuongNhap <= 5";

            else if (rbHangTonNhieu.Checked)
                query = "SELECT * FROM CHI_TIET_NHAP WHERE SoLuongNhap >= 20";

            
            DataTable dt = sql.Dulieu(query);

            dgvSanPham.DataSource = dt;

            TinhTong(dt);
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void QLKhohang_Load(object sender, EventArgs e)
        {
            rbToanBo.CheckedChanged -= rbToanBo_CheckedChanged;
            rbToanBo.Checked = true;
            rbToanBo.CheckedChanged += rbToanBo_CheckedChanged;

            LocDuLieu();
            LoadData();
        }
       
        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvSanPham.Refresh();
        }

        private void rbToanBo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbToanBo.Checked) LocDuLieu();
        }

        private void rbHetHSD_CheckedChanged(object sender, EventArgs e)
        {
            if (rbHetHSD.Checked) LocDuLieu();
        }

        private void rbSapHetHSD_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSapHetHSD.Checked) LocDuLieu();
        }

        private void rbHetHang_CheckedChanged(object sender, EventArgs e)
        {
            if (rbHetHang.Checked) LocDuLieu();
        }

        private void rbSapHetHang_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSapHetHang.Checked) LocDuLieu();
        }

        private void rbHangTonNhieu_CheckedChanged(object sender, EventArgs e)
        {
            if (rbHangTonNhieu.Checked) LocDuLieu();
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            string ten = txtTenSP.Text.Trim();

            if (ten == "")
            {
                MessageBox.Show("Nhập tên sản phẩm!");
                return;
            }

            string qr = "SELECT * FROM CHI_TIET_NHAP WHERE TenSP LIKE N'%" + ten + "%'";

            
            DataTable dt = sql.Dulieu(qr);

            dgvSanPham.DataSource = dt;

            TinhTong(dt);
        }
    }
}
