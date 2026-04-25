namespace DEMO_QLBS_.Tuan_07
{
    partial class Form_NguoiDung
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMaND = new System.Windows.Forms.TextBox();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.txtMucLuong = new System.Windows.Forms.TextBox();
            this.txtAESKeyEncrypted = new System.Windows.Forms.RichTextBox();
            this.btnLuuThongTin = new System.Windows.Forms.Button();
            this.btnGiaiMaLai = new System.Windows.Forms.Button();
            this.dgvNguoiDung = new System.Windows.Forms.DataGridView();
            this.mANDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tENDANGNHAPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mATKHAUDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hOTENDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vAITRODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mUCLUONGENCDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aESKEYLUONGDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nGUOIDUNGBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dS_ND = new DEMO_QLBS_.DS_ND();
            this.nGUOIDUNGTableAdapter = new DEMO_QLBS_.DS_NDTableAdapters.NGUOIDUNGTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguoiDung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nGUOIDUNGBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_ND)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(145, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(271, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thêm Người Dùng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(69, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã người dùng";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(69, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tên đăng nhập";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(69, 213);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mật khẩu";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(69, 330);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 22);
            this.label5.TabIndex = 5;
            this.label5.Text = "Vai trò";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(69, 272);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 22);
            this.label6.TabIndex = 4;
            this.label6.Text = "Họ tên";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(69, 453);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 22);
            this.label7.TabIndex = 7;
            this.label7.Text = "Hiển thị";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(69, 395);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 22);
            this.label8.TabIndex = 6;
            this.label8.Text = "Mức lương";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("SimSun", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(149, 460);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(163, 11);
            this.label9.TabIndex = 8;
            this.label9.Text = "Khóa AES đã mã hóa bằng RSA";
            // 
            // txtMaND
            // 
            this.txtMaND.Location = new System.Drawing.Point(252, 104);
            this.txtMaND.Name = "txtMaND";
            this.txtMaND.Size = new System.Drawing.Size(223, 20);
            this.txtMaND.TabIndex = 9;
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.Location = new System.Drawing.Point(252, 164);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(223, 20);
            this.txtTenDangNhap.TabIndex = 10;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(252, 276);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(223, 20);
            this.txtHoTen.TabIndex = 12;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(252, 216);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(223, 20);
            this.txtMatKhau.TabIndex = 11;
            // 
            // cboVaiTro
            // 
            this.cboVaiTro.FormattingEnabled = true;
            this.cboVaiTro.Location = new System.Drawing.Point(252, 330);
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.Size = new System.Drawing.Size(223, 22);
            this.cboVaiTro.TabIndex = 13;
            // 
            // txtMucLuong
            // 
            this.txtMucLuong.Location = new System.Drawing.Point(252, 397);
            this.txtMucLuong.Name = "txtMucLuong";
            this.txtMucLuong.Size = new System.Drawing.Size(223, 20);
            this.txtMucLuong.TabIndex = 14;
            // 
            // txtAESKeyEncrypted
            // 
            this.txtAESKeyEncrypted.Location = new System.Drawing.Point(73, 480);
            this.txtAESKeyEncrypted.Name = "txtAESKeyEncrypted";
            this.txtAESKeyEncrypted.Size = new System.Drawing.Size(402, 103);
            this.txtAESKeyEncrypted.TabIndex = 15;
            this.txtAESKeyEncrypted.Text = "";
            // 
            // btnLuuThongTin
            // 
            this.btnLuuThongTin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuThongTin.Location = new System.Drawing.Point(111, 591);
            this.btnLuuThongTin.Name = "btnLuuThongTin";
            this.btnLuuThongTin.Size = new System.Drawing.Size(75, 25);
            this.btnLuuThongTin.TabIndex = 16;
            this.btnLuuThongTin.Text = "Lưu";
            this.btnLuuThongTin.UseVisualStyleBackColor = true;
            this.btnLuuThongTin.Click += new System.EventHandler(this.btnLuuThongTin_Click);
            // 
            // btnGiaiMaLai
            // 
            this.btnGiaiMaLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaiMaLai.Location = new System.Drawing.Point(347, 591);
            this.btnGiaiMaLai.Name = "btnGiaiMaLai";
            this.btnGiaiMaLai.Size = new System.Drawing.Size(75, 25);
            this.btnGiaiMaLai.TabIndex = 18;
            this.btnGiaiMaLai.Text = "Giải mã ";
            this.btnGiaiMaLai.UseVisualStyleBackColor = true;
            this.btnGiaiMaLai.Click += new System.EventHandler(this.btnGiaiMaLai_Click);
            // 
            // dgvNguoiDung
            // 
            this.dgvNguoiDung.AutoGenerateColumns = false;
            this.dgvNguoiDung.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNguoiDung.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNguoiDung.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mANDDataGridViewTextBoxColumn,
            this.tENDANGNHAPDataGridViewTextBoxColumn,
            this.mATKHAUDataGridViewTextBoxColumn,
            this.hOTENDataGridViewTextBoxColumn,
            this.vAITRODataGridViewTextBoxColumn,
            this.mUCLUONGENCDataGridViewTextBoxColumn,
            this.aESKEYLUONGDataGridViewTextBoxColumn});
            this.dgvNguoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvNguoiDung.DataSource = this.nGUOIDUNGBindingSource;
            this.dgvNguoiDung.Dock = System.Windows.Forms.DockStyle.Right;
            this.dgvNguoiDung.Location = new System.Drawing.Point(581, 0);
            this.dgvNguoiDung.Name = "dgvNguoiDung";
            this.dgvNguoiDung.Size = new System.Drawing.Size(532, 695);
            this.dgvNguoiDung.TabIndex = 19;
            this.dgvNguoiDung.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNguoiDung_CellClick);
            // 
            // mANDDataGridViewTextBoxColumn
            // 
            this.mANDDataGridViewTextBoxColumn.DataPropertyName = "MAND";
            this.mANDDataGridViewTextBoxColumn.HeaderText = "MAND";
            this.mANDDataGridViewTextBoxColumn.Name = "mANDDataGridViewTextBoxColumn";
            // 
            // tENDANGNHAPDataGridViewTextBoxColumn
            // 
            this.tENDANGNHAPDataGridViewTextBoxColumn.DataPropertyName = "TENDANGNHAP";
            this.tENDANGNHAPDataGridViewTextBoxColumn.HeaderText = "TENDANGNHAP";
            this.tENDANGNHAPDataGridViewTextBoxColumn.Name = "tENDANGNHAPDataGridViewTextBoxColumn";
            // 
            // mATKHAUDataGridViewTextBoxColumn
            // 
            this.mATKHAUDataGridViewTextBoxColumn.DataPropertyName = "MATKHAU";
            this.mATKHAUDataGridViewTextBoxColumn.HeaderText = "MATKHAU";
            this.mATKHAUDataGridViewTextBoxColumn.Name = "mATKHAUDataGridViewTextBoxColumn";
            // 
            // hOTENDataGridViewTextBoxColumn
            // 
            this.hOTENDataGridViewTextBoxColumn.DataPropertyName = "HOTEN";
            this.hOTENDataGridViewTextBoxColumn.HeaderText = "HOTEN";
            this.hOTENDataGridViewTextBoxColumn.Name = "hOTENDataGridViewTextBoxColumn";
            // 
            // vAITRODataGridViewTextBoxColumn
            // 
            this.vAITRODataGridViewTextBoxColumn.DataPropertyName = "VAITRO";
            this.vAITRODataGridViewTextBoxColumn.HeaderText = "VAITRO";
            this.vAITRODataGridViewTextBoxColumn.Name = "vAITRODataGridViewTextBoxColumn";
            // 
            // mUCLUONGENCDataGridViewTextBoxColumn
            // 
            this.mUCLUONGENCDataGridViewTextBoxColumn.DataPropertyName = "MUCLUONG_ENC";
            this.mUCLUONGENCDataGridViewTextBoxColumn.HeaderText = "MUCLUONG_ENC";
            this.mUCLUONGENCDataGridViewTextBoxColumn.Name = "mUCLUONGENCDataGridViewTextBoxColumn";
            // 
            // aESKEYLUONGDataGridViewTextBoxColumn
            // 
            this.aESKEYLUONGDataGridViewTextBoxColumn.DataPropertyName = "AESKEY_LUONG";
            this.aESKEYLUONGDataGridViewTextBoxColumn.HeaderText = "AESKEY_LUONG";
            this.aESKEYLUONGDataGridViewTextBoxColumn.Name = "aESKEYLUONGDataGridViewTextBoxColumn";
            // 
            // nGUOIDUNGBindingSource
            // 
            this.nGUOIDUNGBindingSource.DataMember = "NGUOIDUNG";
            this.nGUOIDUNGBindingSource.DataSource = this.dS_ND;
            // 
            // dS_ND
            // 
            this.dS_ND.DataSetName = "DS_ND";
            this.dS_ND.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // nGUOIDUNGTableAdapter
            // 
            this.nGUOIDUNGTableAdapter.ClearBeforeFill = true;
            // 
            // Form_NguoiDung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 695);
            this.Controls.Add(this.dgvNguoiDung);
            this.Controls.Add(this.btnGiaiMaLai);
            this.Controls.Add(this.btnLuuThongTin);
            this.Controls.Add(this.txtAESKeyEncrypted);
            this.Controls.Add(this.txtMucLuong);
            this.Controls.Add(this.cboVaiTro);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.txtMaND);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form_NguoiDung";
            this.Text = "Form_NguoiDung";
            this.Load += new System.EventHandler(this.Form_NguoiDung_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguoiDung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nGUOIDUNGBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_ND)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMaND;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.TextBox txtMucLuong;
        private System.Windows.Forms.RichTextBox txtAESKeyEncrypted;
        private System.Windows.Forms.Button btnLuuThongTin;
        private System.Windows.Forms.Button btnGiaiMaLai;
        private System.Windows.Forms.DataGridView dgvNguoiDung;
        private DS_ND dS_ND;
        private System.Windows.Forms.BindingSource nGUOIDUNGBindingSource;
        private DS_NDTableAdapters.NGUOIDUNGTableAdapter nGUOIDUNGTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn mANDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tENDANGNHAPDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mATKHAUDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hOTENDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn vAITRODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mUCLUONGENCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aESKEYLUONGDataGridViewTextBoxColumn;
    }
}