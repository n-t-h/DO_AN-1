namespace DO_AN_1
{
    partial class QLHDN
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
            this.label5 = new System.Windows.Forms.Label();
            this.btXOa = new System.Windows.Forms.Button();
            this.btChiTiet = new System.Windows.Forms.Button();
            this.btTim = new System.Windows.Forms.Button();
            this.btThoat = new System.Windows.Forms.Button();
            this.btThem = new System.Windows.Forms.Button();
            this.txtNV = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.txtMaHD = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvQLHD = new System.Windows.Forms.DataGridView();
            this.MaHDN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenNCC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongTienNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhuongThucTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cboPTTT = new System.Windows.Forms.ComboBox();
            this.txtNCC = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTongTien = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQLHD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTongTien)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(61, 473);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(199, 22);
            this.label5.TabIndex = 45;
            this.label5.Text = "Phương thức thanh toán:";
            // 
            // btXOa
            // 
            this.btXOa.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btXOa.Location = new System.Drawing.Point(887, 556);
            this.btXOa.Name = "btXOa";
            this.btXOa.Size = new System.Drawing.Size(153, 51);
            this.btXOa.TabIndex = 43;
            this.btXOa.Text = "Xóa";
            this.btXOa.UseVisualStyleBackColor = false;
            this.btXOa.Click += new System.EventHandler(this.btXOa_Click);
            // 
            // btChiTiet
            // 
            this.btChiTiet.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btChiTiet.Location = new System.Drawing.Point(624, 556);
            this.btChiTiet.Name = "btChiTiet";
            this.btChiTiet.Size = new System.Drawing.Size(153, 51);
            this.btChiTiet.TabIndex = 42;
            this.btChiTiet.Text = "Xem Chi Tiết";
            this.btChiTiet.UseVisualStyleBackColor = false;
            this.btChiTiet.Click += new System.EventHandler(this.btChiTiet_Click);
            // 
            // btTim
            // 
            this.btTim.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btTim.Location = new System.Drawing.Point(887, 473);
            this.btTim.Name = "btTim";
            this.btTim.Size = new System.Drawing.Size(153, 51);
            this.btTim.TabIndex = 41;
            this.btTim.Text = "Tìm kiếm";
            this.btTim.UseVisualStyleBackColor = false;
            this.btTim.Click += new System.EventHandler(this.btTim_Click);
            // 
            // btThoat
            // 
            this.btThoat.BackColor = System.Drawing.Color.Red;
            this.btThoat.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btThoat.Location = new System.Drawing.Point(1101, 504);
            this.btThoat.Name = "btThoat";
            this.btThoat.Size = new System.Drawing.Size(149, 51);
            this.btThoat.TabIndex = 40;
            this.btThoat.Text = "Thoát";
            this.btThoat.UseVisualStyleBackColor = false;
            this.btThoat.Click += new System.EventHandler(this.btThoat_Click);
            // 
            // btThem
            // 
            this.btThem.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btThem.Location = new System.Drawing.Point(624, 473);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(153, 51);
            this.btThem.TabIndex = 39;
            this.btThem.Text = "Thêm Hóa Đơn";
            this.btThem.UseVisualStyleBackColor = false;
            this.btThem.Click += new System.EventHandler(this.btThem_Click);
            // 
            // txtNV
            // 
            this.txtNV.Location = new System.Drawing.Point(343, 395);
            this.txtNV.Name = "txtNV";
            this.txtNV.Size = new System.Drawing.Size(260, 30);
            this.txtNV.TabIndex = 38;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(647, 403);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 22);
            this.label4.TabIndex = 37;
            this.label4.Text = "Ngày Lập:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(209, 403);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 22);
            this.label3.TabIndex = 36;
            this.label3.Text = "Nhân Viên:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(647, 331);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 22);
            this.label2.TabIndex = 35;
            this.label2.Text = "Nhà cung cấp";
            // 
            // dtpTime
            // 
            this.dtpTime.CustomFormat = "dd/MM/yyyy";
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTime.Location = new System.Drawing.Point(780, 395);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.Size = new System.Drawing.Size(260, 30);
            this.dtpTime.TabIndex = 34;
            // 
            // txtMaHD
            // 
            this.txtMaHD.Location = new System.Drawing.Point(343, 323);
            this.txtMaHD.Name = "txtMaHD";
            this.txtMaHD.Size = new System.Drawing.Size(260, 30);
            this.txtMaHD.TabIndex = 32;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(209, 331);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 22);
            this.label1.TabIndex = 31;
            this.label1.Text = "Mã Hóa Đơn:";
            // 
            // dgvQLHD
            // 
            this.dgvQLHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQLHD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaHDN,
            this.NgayNhap,
            this.TenNCC,
            this.TenNV,
            this.TongTienNhap,
            this.PhuongThucTT});
            this.dgvQLHD.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvQLHD.Location = new System.Drawing.Point(0, 0);
            this.dgvQLHD.Name = "dgvQLHD";
            this.dgvQLHD.RowHeadersWidth = 51;
            this.dgvQLHD.RowTemplate.Height = 24;
            this.dgvQLHD.Size = new System.Drawing.Size(1278, 304);
            this.dgvQLHD.TabIndex = 30;
            this.dgvQLHD.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvQLHD_CellClick);
            // 
            // MaHDN
            // 
            this.MaHDN.DataPropertyName = "MaHDN";
            this.MaHDN.HeaderText = "Mã Hóa Đơn";
            this.MaHDN.MinimumWidth = 6;
            this.MaHDN.Name = "MaHDN";
            this.MaHDN.Width = 150;
            // 
            // NgayNhap
            // 
            this.NgayNhap.DataPropertyName = "NgayNhap";
            this.NgayNhap.HeaderText = "Ngày Lập";
            this.NgayNhap.MinimumWidth = 6;
            this.NgayNhap.Name = "NgayNhap";
            this.NgayNhap.Width = 150;
            // 
            // TenNCC
            // 
            this.TenNCC.DataPropertyName = "TenNCC";
            this.TenNCC.HeaderText = "Nhà cung cấp";
            this.TenNCC.MinimumWidth = 6;
            this.TenNCC.Name = "TenNCC";
            this.TenNCC.Width = 300;
            // 
            // TenNV
            // 
            this.TenNV.DataPropertyName = "TenNV";
            this.TenNV.HeaderText = "Nhân viên";
            this.TenNV.MinimumWidth = 6;
            this.TenNV.Name = "TenNV";
            this.TenNV.Width = 250;
            // 
            // TongTienNhap
            // 
            this.TongTienNhap.DataPropertyName = "TongTienNhap";
            this.TongTienNhap.HeaderText = "Tổng Tiền";
            this.TongTienNhap.MinimumWidth = 6;
            this.TongTienNhap.Name = "TongTienNhap";
            this.TongTienNhap.Width = 175;
            // 
            // PhuongThucTT
            // 
            this.PhuongThucTT.DataPropertyName = "PhuongThucTT";
            this.PhuongThucTT.HeaderText = "Phương thức TT";
            this.PhuongThucTT.MinimumWidth = 6;
            this.PhuongThucTT.Name = "PhuongThucTT";
            this.PhuongThucTT.Width = 200;
            // 
            // cboPTTT
            // 
            this.cboPTTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPTTT.FormattingEnabled = true;
            this.cboPTTT.Location = new System.Drawing.Point(293, 465);
            this.cboPTTT.Name = "cboPTTT";
            this.cboPTTT.Size = new System.Drawing.Size(259, 30);
            this.cboPTTT.TabIndex = 46;
            // 
            // txtNCC
            // 
            this.txtNCC.Location = new System.Drawing.Point(780, 323);
            this.txtNCC.Name = "txtNCC";
            this.txtNCC.Size = new System.Drawing.Size(260, 30);
            this.txtNCC.TabIndex = 47;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 546);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 22);
            this.label6.TabIndex = 48;
            this.label6.Text = "Tổng Tiền:";
            // 
            // txtTongTien
            // 
            this.txtTongTien.DecimalPlaces = 2;
            this.txtTongTien.Location = new System.Drawing.Point(146, 538);
            this.txtTongTien.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(240, 30);
            this.txtTongTien.TabIndex = 49;
            // 
            // QLHDN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(1278, 619);
            this.Controls.Add(this.txtTongTien);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtNCC);
            this.Controls.Add(this.cboPTTT);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btXOa);
            this.Controls.Add(this.btChiTiet);
            this.Controls.Add(this.btTim);
            this.Controls.Add(this.btThoat);
            this.Controls.Add(this.btThem);
            this.Controls.Add(this.txtNV);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpTime);
            this.Controls.Add(this.txtMaHD);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvQLHD);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QLHDN";
            this.Text = "QLHDN";
            this.Load += new System.EventHandler(this.QLHDN_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQLHD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTongTien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btXOa;
        private System.Windows.Forms.Button btChiTiet;
        private System.Windows.Forms.Button btTim;
        private System.Windows.Forms.Button btThoat;
        private System.Windows.Forms.Button btThem;
        private System.Windows.Forms.TextBox txtNV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.TextBox txtMaHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvQLHD;
        private System.Windows.Forms.ComboBox cboPTTT;
        private System.Windows.Forms.TextBox txtNCC;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown txtTongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHDN;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNCC;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongTienNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhuongThucTT;
    }
}