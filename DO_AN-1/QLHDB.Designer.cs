namespace DO_AN_1
{
    partial class QLHDB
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
            this.btXOa = new System.Windows.Forms.Button();
            this.btChiTiet = new System.Windows.Forms.Button();
            this.btTim = new System.Windows.Forms.Button();
            this.btThoat = new System.Windows.Forms.Button();
            this.btThem = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.txtMaHD = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvQLHD = new System.Windows.Forms.DataGridView();
            this.MaHDB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongTienBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhuongThucTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtPhuongthucTT = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.txtTenNV = new System.Windows.Forms.TextBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQLHD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // btXOa
            // 
            this.btXOa.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btXOa.Location = new System.Drawing.Point(835, 556);
            this.btXOa.Name = "btXOa";
            this.btXOa.Size = new System.Drawing.Size(153, 51);
            this.btXOa.TabIndex = 27;
            this.btXOa.Text = "Xóa";
            this.btXOa.UseVisualStyleBackColor = false;
            this.btXOa.Click += new System.EventHandler(this.btXOa_Click);
            // 
            // btChiTiet
            // 
            this.btChiTiet.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btChiTiet.Location = new System.Drawing.Point(632, 556);
            this.btChiTiet.Name = "btChiTiet";
            this.btChiTiet.Size = new System.Drawing.Size(153, 51);
            this.btChiTiet.TabIndex = 26;
            this.btChiTiet.Text = "Xem Chi Tiết";
            this.btChiTiet.UseVisualStyleBackColor = false;
            this.btChiTiet.Click += new System.EventHandler(this.btChiTiet_Click);
            // 
            // btTim
            // 
            this.btTim.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btTim.Location = new System.Drawing.Point(835, 478);
            this.btTim.Name = "btTim";
            this.btTim.Size = new System.Drawing.Size(153, 51);
            this.btTim.TabIndex = 25;
            this.btTim.Text = "Tìm kiếm";
            this.btTim.UseVisualStyleBackColor = false;
            this.btTim.Click += new System.EventHandler(this.btTim_Click);
            // 
            // btThoat
            // 
            this.btThoat.BackColor = System.Drawing.Color.Red;
            this.btThoat.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btThoat.Location = new System.Drawing.Point(1085, 516);
            this.btThoat.Name = "btThoat";
            this.btThoat.Size = new System.Drawing.Size(149, 51);
            this.btThoat.TabIndex = 24;
            this.btThoat.Text = "Thoát";
            this.btThoat.UseVisualStyleBackColor = false;
            this.btThoat.Click += new System.EventHandler(this.btThoat_Click);
            // 
            // btThem
            // 
            this.btThem.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btThem.Location = new System.Drawing.Point(632, 478);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(153, 51);
            this.btThem.TabIndex = 23;
            this.btThem.Text = "Thêm Hóa Đơn";
            this.btThem.UseVisualStyleBackColor = false;
            this.btThem.Click += new System.EventHandler(this.btThem_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(688, 394);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 22);
            this.label4.TabIndex = 21;
            this.label4.Text = "Ngày Lập:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 408);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 22);
            this.label3.TabIndex = 20;
            this.label3.Text = "Tên Nhân Viên:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(681, 341);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 22);
            this.label2.TabIndex = 19;
            this.label2.Text = "Tên Khách Hàng:";
            // 
            // dtpTime
            // 
            this.dtpTime.CustomFormat = "dd/MM/yyyy";
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTime.Location = new System.Drawing.Point(885, 388);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.Size = new System.Drawing.Size(260, 30);
            this.dtpTime.TabIndex = 18;
            // 
            // txtMaHD
            // 
            this.txtMaHD.Location = new System.Drawing.Point(272, 342);
            this.txtMaHD.Name = "txtMaHD";
            this.txtMaHD.Size = new System.Drawing.Size(260, 30);
            this.txtMaHD.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 350);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 22);
            this.label1.TabIndex = 15;
            this.label1.Text = "Mã Hóa Đơn:";
            // 
            // dgvQLHD
            // 
            this.dgvQLHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQLHD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaHDB,
            this.NgayBan,
            this.TenKH,
            this.TenNV,
            this.TongTienBan,
            this.PhuongThucTT});
            this.dgvQLHD.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvQLHD.Location = new System.Drawing.Point(0, 0);
            this.dgvQLHD.Name = "dgvQLHD";
            this.dgvQLHD.RowHeadersWidth = 51;
            this.dgvQLHD.RowTemplate.Height = 24;
            this.dgvQLHD.Size = new System.Drawing.Size(1286, 304);
            this.dgvQLHD.TabIndex = 14;
            this.dgvQLHD.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvQLHD_CellClick_1);
            // 
            // MaHDB
            // 
            this.MaHDB.DataPropertyName = "MaHDB";
            this.MaHDB.HeaderText = "Mã Hóa Đơn";
            this.MaHDB.MinimumWidth = 6;
            this.MaHDB.Name = "MaHDB";
            this.MaHDB.Width = 150;
            // 
            // NgayBan
            // 
            this.NgayBan.DataPropertyName = "NgayBan";
            this.NgayBan.HeaderText = "Ngày Lập";
            this.NgayBan.MinimumWidth = 6;
            this.NgayBan.Name = "NgayBan";
            this.NgayBan.Width = 150;
            // 
            // TenKH
            // 
            this.TenKH.DataPropertyName = "TenKH";
            this.TenKH.HeaderText = "Tên Khách Hàng";
            this.TenKH.MinimumWidth = 6;
            this.TenKH.Name = "TenKH";
            this.TenKH.Width = 300;
            // 
            // TenNV
            // 
            this.TenNV.DataPropertyName = "TenNV";
            this.TenNV.HeaderText = "Tên Nhân Viên";
            this.TenNV.MinimumWidth = 6;
            this.TenNV.Name = "TenNV";
            this.TenNV.Width = 300;
            // 
            // TongTienBan
            // 
            this.TongTienBan.DataPropertyName = "TongTienBan";
            this.TongTienBan.HeaderText = "Tổng Tiền";
            this.TongTienBan.MinimumWidth = 6;
            this.TongTienBan.Name = "TongTienBan";
            this.TongTienBan.Width = 175;
            // 
            // PhuongThucTT
            // 
            this.PhuongThucTT.DataPropertyName = "PhuongThucTT";
            this.PhuongThucTT.HeaderText = "Phương thức TT";
            this.PhuongThucTT.MinimumWidth = 6;
            this.PhuongThucTT.Name = "PhuongThucTT";
            this.PhuongThucTT.Width = 150;
            // 
            // txtPhuongthucTT
            // 
            this.txtPhuongthucTT.Location = new System.Drawing.Point(272, 464);
            this.txtPhuongthucTT.Name = "txtPhuongthucTT";
            this.txtPhuongthucTT.Size = new System.Drawing.Size(260, 30);
            this.txtPhuongthucTT.TabIndex = 28;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(47, 472);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(199, 22);
            this.label5.TabIndex = 29;
            this.label5.Text = "Phương thức thanh toán:";
            // 
            // txtTenKH
            // 
            this.txtTenKH.Location = new System.Drawing.Point(885, 333);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.Size = new System.Drawing.Size(260, 30);
            this.txtTenKH.TabIndex = 30;
            // 
            // txtTenNV
            // 
            this.txtTenNV.Location = new System.Drawing.Point(272, 400);
            this.txtTenNV.Name = "txtTenNV";
            this.txtTenNV.Size = new System.Drawing.Size(260, 30);
            this.txtTenNV.TabIndex = 31;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.DecimalPlaces = 2;
            this.numericUpDown1.Location = new System.Drawing.Point(272, 528);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(260, 30);
            this.numericUpDown1.TabIndex = 32;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(47, 536);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 22);
            this.label6.TabIndex = 33;
            this.label6.Text = "Tổng Tiền :";
            // 
            // QLHDB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(1286, 619);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.txtTenNV);
            this.Controls.Add(this.txtTenKH);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtPhuongthucTT);
            this.Controls.Add(this.btXOa);
            this.Controls.Add(this.btChiTiet);
            this.Controls.Add(this.btTim);
            this.Controls.Add(this.btThoat);
            this.Controls.Add(this.btThem);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpTime);
            this.Controls.Add(this.txtMaHD);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvQLHD);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QLHDB";
            this.Text = "Quản lý hóa đơn bán";
            this.Load += new System.EventHandler(this.QLHDB_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQLHD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btXOa;
        private System.Windows.Forms.Button btChiTiet;
        private System.Windows.Forms.Button btTim;
        private System.Windows.Forms.Button btThoat;
        private System.Windows.Forms.Button btThem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.TextBox txtMaHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvQLHD;
        private System.Windows.Forms.TextBox txtPhuongthucTT;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.TextBox txtTenNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHDB;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongTienBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhuongThucTT;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label6;
    }
}