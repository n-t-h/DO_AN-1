namespace DO_AN_1
{
    partial class QLKhohang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btTimKiem = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.rbHetHSD = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbHangTonNhieu = new System.Windows.Forms.RadioButton();
            this.rbSapHetHang = new System.Windows.Forms.RadioButton();
            this.rbHetHang = new System.Windows.Forms.RadioButton();
            this.rbSapHetHSD = new System.Windows.Forms.RadioButton();
            this.rbToanBo = new System.Windows.Forms.RadioButton();
            this.txtTongSP = new System.Windows.Forms.TextBox();
            this.txtTongSLTon = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.MaHDN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HSD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaHDN,
            this.MaSP,
            this.TenSP,
            this.SoLuong,
            this.GiaNhap,
            this.GiaBan,
            this.HSD});
            this.dgvSanPham.Location = new System.Drawing.Point(12, 276);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.RowHeadersWidth = 51;
            this.dgvSanPham.RowTemplate.Height = 24;
            this.dgvSanPham.Size = new System.Drawing.Size(1307, 392);
            this.dgvSanPham.TabIndex = 0;
            this.dgvSanPham.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPham_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(4, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1326, 92);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(340, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(639, 49);
            this.label1.TabIndex = 0;
            this.label1.Text = "QUẢN LÝ KHO HÀNG OKULA";
            // 
            // txtTenSP
            // 
            this.txtTenSP.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenSP.Location = new System.Drawing.Point(253, 15);
            this.txtTenSP.Name = "txtTenSP";
            this.txtTenSP.Size = new System.Drawing.Size(302, 34);
            this.txtTenSP.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel2.Controls.Add(this.btTimKiem);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.txtTenSP);
            this.panel2.Location = new System.Drawing.Point(680, 110);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(642, 137);
            this.panel2.TabIndex = 3;
            // 
            // btTimKiem
            // 
            this.btTimKiem.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTimKiem.Location = new System.Drawing.Point(238, 65);
            this.btTimKiem.Name = "btTimKiem";
            this.btTimKiem.Size = new System.Drawing.Size(147, 59);
            this.btTimKiem.TabIndex = 6;
            this.btTimKiem.Text = "Tìm Kiếm";
            this.btTimKiem.UseVisualStyleBackColor = true;
            this.btTimKiem.Click += new System.EventHandler(this.btTimKiem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(64, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 26);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tên Sản Phẩm:";
            // 
            // rbHetHSD
            // 
            this.rbHetHSD.AutoSize = true;
            this.rbHetHSD.Location = new System.Drawing.Point(258, 39);
            this.rbHetHSD.Name = "rbHetHSD";
            this.rbHetHSD.Size = new System.Drawing.Size(114, 30);
            this.rbHetHSD.TabIndex = 4;
            this.rbHetHSD.TabStop = true;
            this.rbHetHSD.Text = "Hết HSD";
            this.rbHetHSD.UseVisualStyleBackColor = true;
            this.rbHetHSD.CheckedChanged += new System.EventHandler(this.rbHetHSD_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.groupBox1.Controls.Add(this.rbHangTonNhieu);
            this.groupBox1.Controls.Add(this.rbSapHetHang);
            this.groupBox1.Controls.Add(this.rbHetHang);
            this.groupBox1.Controls.Add(this.rbSapHetHSD);
            this.groupBox1.Controls.Add(this.rbToanBo);
            this.groupBox1.Controls.Add(this.rbHetHSD);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 98);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(670, 149);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = " Lọc dữ liệu";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // rbHangTonNhieu
            // 
            this.rbHangTonNhieu.AutoSize = true;
            this.rbHangTonNhieu.Location = new System.Drawing.Point(463, 91);
            this.rbHangTonNhieu.Name = "rbHangTonNhieu";
            this.rbHangTonNhieu.Size = new System.Drawing.Size(175, 30);
            this.rbHangTonNhieu.TabIndex = 9;
            this.rbHangTonNhieu.TabStop = true;
            this.rbHangTonNhieu.Text = "Hàng tồn nhiều";
            this.rbHangTonNhieu.UseVisualStyleBackColor = true;
            this.rbHangTonNhieu.CheckedChanged += new System.EventHandler(this.rbHangTonNhieu_CheckedChanged);
            // 
            // rbSapHetHang
            // 
            this.rbSapHetHang.AutoSize = true;
            this.rbSapHetHang.Location = new System.Drawing.Point(258, 91);
            this.rbSapHetHang.Name = "rbSapHetHang";
            this.rbSapHetHang.Size = new System.Drawing.Size(153, 30);
            this.rbSapHetHang.TabIndex = 8;
            this.rbSapHetHang.TabStop = true;
            this.rbSapHetHang.Text = "Sắp hết hàng";
            this.rbSapHetHang.UseVisualStyleBackColor = true;
            this.rbSapHetHang.CheckedChanged += new System.EventHandler(this.rbSapHetHang_CheckedChanged);
            // 
            // rbHetHang
            // 
            this.rbHetHang.AutoSize = true;
            this.rbHetHang.Location = new System.Drawing.Point(76, 91);
            this.rbHetHang.Name = "rbHetHang";
            this.rbHetHang.Size = new System.Drawing.Size(115, 30);
            this.rbHetHang.TabIndex = 7;
            this.rbHetHang.TabStop = true;
            this.rbHetHang.Text = "Hết hàng";
            this.rbHetHang.UseVisualStyleBackColor = true;
            this.rbHetHang.CheckedChanged += new System.EventHandler(this.rbHetHang_CheckedChanged);
            // 
            // rbSapHetHSD
            // 
            this.rbSapHetHSD.AutoSize = true;
            this.rbSapHetHSD.Location = new System.Drawing.Point(463, 39);
            this.rbSapHetHSD.Name = "rbSapHetHSD";
            this.rbSapHetHSD.Size = new System.Drawing.Size(152, 30);
            this.rbSapHetHSD.TabIndex = 6;
            this.rbSapHetHSD.TabStop = true;
            this.rbSapHetHSD.Text = "Sắp hết HSD";
            this.rbSapHetHSD.UseVisualStyleBackColor = true;
            this.rbSapHetHSD.CheckedChanged += new System.EventHandler(this.rbSapHetHSD_CheckedChanged);
            // 
            // rbToanBo
            // 
            this.rbToanBo.AutoSize = true;
            this.rbToanBo.Location = new System.Drawing.Point(76, 39);
            this.rbToanBo.Name = "rbToanBo";
            this.rbToanBo.Size = new System.Drawing.Size(111, 30);
            this.rbToanBo.TabIndex = 5;
            this.rbToanBo.TabStop = true;
            this.rbToanBo.Text = "Toàn Bộ";
            this.rbToanBo.UseVisualStyleBackColor = true;
            this.rbToanBo.CheckedChanged += new System.EventHandler(this.rbToanBo_CheckedChanged);
            // 
            // txtTongSP
            // 
            this.txtTongSP.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongSP.Location = new System.Drawing.Point(216, 682);
            this.txtTongSP.Name = "txtTongSP";
            this.txtTongSP.ReadOnly = true;
            this.txtTongSP.Size = new System.Drawing.Size(340, 39);
            this.txtTongSP.TabIndex = 6;
            // 
            // txtTongSLTon
            // 
            this.txtTongSLTon.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongSLTon.Location = new System.Drawing.Point(858, 688);
            this.txtTongSLTon.Name = "txtTongSLTon";
            this.txtTongSLTon.ReadOnly = true;
            this.txtTongSLTon.Size = new System.Drawing.Size(321, 39);
            this.txtTongSLTon.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 688);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(198, 33);
            this.label4.TabIndex = 8;
            this.label4.Text = "Tổng Sản Phẩm:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(613, 688);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(227, 33);
            this.label5.TabIndex = 9;
            this.label5.Text = "Tổng số lượng tồn:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1201, 679);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(113, 48);
            this.button1.TabIndex = 10;
            this.button1.Text = "Thoát";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MaHDN
            // 
            this.MaHDN.DataPropertyName = "MaHDN";
            this.MaHDN.HeaderText = "Mã Nhập";
            this.MaHDN.MinimumWidth = 6;
            this.MaHDN.Name = "MaHDN";
            // 
            // MaSP
            // 
            this.MaSP.DataPropertyName = "MaSP";
            this.MaSP.HeaderText = "Mã SP";
            this.MaSP.MinimumWidth = 6;
            this.MaSP.Name = "MaSP";
            // 
            // TenSP
            // 
            this.TenSP.DataPropertyName = "TenSP";
            this.TenSP.HeaderText = "Tên Sản Phẩm";
            this.TenSP.MinimumWidth = 6;
            this.TenSP.Name = "TenSP";
            // 
            // SoLuong
            // 
            this.SoLuong.DataPropertyName = "SoLuongNhap";
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 6;
            this.SoLuong.Name = "SoLuong";
            // 
            // GiaNhap
            // 
            this.GiaNhap.DataPropertyName = "GiaNhap";
            this.GiaNhap.HeaderText = "Giá Nhập";
            this.GiaNhap.MinimumWidth = 6;
            this.GiaNhap.Name = "GiaNhap";
            // 
            // GiaBan
            // 
            this.GiaBan.DataPropertyName = "GiaBan";
            this.GiaBan.HeaderText = "Giá Bán";
            this.GiaBan.MinimumWidth = 6;
            this.GiaBan.Name = "GiaBan";
            // 
            // HSD
            // 
            this.HSD.DataPropertyName = "HSD";
            this.HSD.HeaderText = "HSD";
            this.HSD.MinimumWidth = 6;
            this.HSD.Name = "HSD";
            // 
            // QLKhohang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1326, 736);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTongSLTon);
            this.Controls.Add(this.txtTongSP);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvSanPham);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "QLKhohang";
            this.Text = "Quản Lý Kho Hàng";
            this.Load += new System.EventHandler(this.QLKhohang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btTimKiem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbHetHSD;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbSapHetHSD;
        private System.Windows.Forms.RadioButton rbToanBo;
        private System.Windows.Forms.RadioButton rbHangTonNhieu;
        private System.Windows.Forms.RadioButton rbSapHetHang;
        private System.Windows.Forms.RadioButton rbHetHang;
        private System.Windows.Forms.TextBox txtTongSP;
        private System.Windows.Forms.TextBox txtTongSLTon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHDN;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn HSD;
    }
}