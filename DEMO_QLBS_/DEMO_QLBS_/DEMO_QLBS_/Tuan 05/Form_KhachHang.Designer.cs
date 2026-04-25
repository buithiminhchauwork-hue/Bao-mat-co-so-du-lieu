namespace DEMO_QLBS_.Tuan_05
{
    partial class Form_KhachHang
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
            this.btnGiaiMaSDT = new System.Windows.Forms.Button();
            this.btnLuuKH = new System.Windows.Forms.Button();
            this.txtDiaChiKH = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.txtTenKH1 = new System.Windows.Forms.Label();
            this.txtMaKH = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvKhachHang = new System.Windows.Forms.DataGridView();
            this.mAKHDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tENKHDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dIACHIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nGAYSINHDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GHICHUBAOMAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kHACHHANGBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dS_KH = new DEMO_QLBS_.DS_KH();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.labelGhiChuBaoMat = new System.Windows.Forms.Label();
            this.txtGhiChuBaoMat = new System.Windows.Forms.TextBox();
            this.btnGiaiMaGhiChu = new System.Windows.Forms.Button();
            this.kHACHHANGTableAdapter = new DEMO_QLBS_.DS_KHTableAdapters.KHACHHANGTableAdapter();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kHACHHANGBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_KH)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGiaiMaSDT
            // 
            this.btnGiaiMaSDT.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnGiaiMaSDT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaiMaSDT.Location = new System.Drawing.Point(253, 407);
            this.btnGiaiMaSDT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnGiaiMaSDT.Name = "btnGiaiMaSDT";
            this.btnGiaiMaSDT.Size = new System.Drawing.Size(99, 27);
            this.btnGiaiMaSDT.TabIndex = 19;
            this.btnGiaiMaSDT.Text = "Giải mã (SDT)";
            this.btnGiaiMaSDT.UseVisualStyleBackColor = false;
            this.btnGiaiMaSDT.Click += new System.EventHandler(this.btnGiaiMaSDT_Click);
            // 
            // btnLuuKH
            // 
            this.btnLuuKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuKH.Location = new System.Drawing.Point(142, 407);
            this.btnLuuKH.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnLuuKH.Name = "btnLuuKH";
            this.btnLuuKH.Size = new System.Drawing.Size(88, 27);
            this.btnLuuKH.TabIndex = 18;
            this.btnLuuKH.Text = "Thêm/Lưu";
            this.btnLuuKH.UseVisualStyleBackColor = true;
            this.btnLuuKH.Click += new System.EventHandler(this.btnLuuKH_Click);
            // 
            // txtDiaChiKH
            // 
            this.txtDiaChiKH.Location = new System.Drawing.Point(253, 298);
            this.txtDiaChiKH.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtDiaChiKH.Name = "txtDiaChiKH";
            this.txtDiaChiKH.Size = new System.Drawing.Size(187, 21);
            this.txtDiaChiKH.TabIndex = 17;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(92, 301);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 17);
            this.label4.TabIndex = 16;
            this.label4.Text = "Địa chỉ";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(253, 237);
            this.txtSDT.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(187, 21);
            this.txtSDT.TabIndex = 15;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(92, 240);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 17);
            this.label3.TabIndex = 14;
            this.label3.Text = "Số điện thoại (SDT)";
            // 
            // txtTenKH
            // 
            this.txtTenKH.Location = new System.Drawing.Point(253, 179);
            this.txtTenKH.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.Size = new System.Drawing.Size(187, 21);
            this.txtTenKH.TabIndex = 13;
            // 
            // txtTenKH1
            // 
            this.txtTenKH1.AutoSize = true;
            this.txtTenKH1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenKH1.Location = new System.Drawing.Point(92, 182);
            this.txtTenKH1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtTenKH1.Name = "txtTenKH1";
            this.txtTenKH1.Size = new System.Drawing.Size(62, 17);
            this.txtTenKH1.TabIndex = 12;
            this.txtTenKH1.Text = "Tên KH";
            // 
            // txtMaKH
            // 
            this.txtMaKH.Location = new System.Drawing.Point(253, 128);
            this.txtMaKH.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtMaKH.Name = "txtMaKH";
            this.txtMaKH.Size = new System.Drawing.Size(187, 21);
            this.txtMaKH.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(92, 132);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Mã KH";
            // 
            // dgvKhachHang
            // 
            this.dgvKhachHang.AutoGenerateColumns = false;
            this.dgvKhachHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhachHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKhachHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mAKHDataGridViewTextBoxColumn,
            this.tENKHDataGridViewTextBoxColumn,
            this.SDT,
            this.dIACHIDataGridViewTextBoxColumn,
            this.nGAYSINHDataGridViewTextBoxColumn,
            this.GHICHUBAOMAT});
            this.dgvKhachHang.DataSource = this.kHACHHANGBindingSource;
            this.dgvKhachHang.Dock = System.Windows.Forms.DockStyle.Right;
            this.dgvKhachHang.Location = new System.Drawing.Point(478, 0);
            this.dgvKhachHang.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgvKhachHang.Name = "dgvKhachHang";
            this.dgvKhachHang.RowHeadersWidth = 51;
            this.dgvKhachHang.Size = new System.Drawing.Size(635, 695);
            this.dgvKhachHang.TabIndex = 20;
            this.dgvKhachHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKhachHang_CellClick);
            // 
            // mAKHDataGridViewTextBoxColumn
            // 
            this.mAKHDataGridViewTextBoxColumn.DataPropertyName = "MAKH";
            this.mAKHDataGridViewTextBoxColumn.HeaderText = "MAKH";
            this.mAKHDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.mAKHDataGridViewTextBoxColumn.Name = "mAKHDataGridViewTextBoxColumn";
            // 
            // tENKHDataGridViewTextBoxColumn
            // 
            this.tENKHDataGridViewTextBoxColumn.DataPropertyName = "TENKH";
            this.tENKHDataGridViewTextBoxColumn.HeaderText = "TENKH";
            this.tENKHDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tENKHDataGridViewTextBoxColumn.Name = "tENKHDataGridViewTextBoxColumn";
            // 
            // SDT
            // 
            this.SDT.DataPropertyName = "SDT";
            this.SDT.HeaderText = "SDT";
            this.SDT.MinimumWidth = 6;
            this.SDT.Name = "SDT";
            // 
            // dIACHIDataGridViewTextBoxColumn
            // 
            this.dIACHIDataGridViewTextBoxColumn.DataPropertyName = "DIACHI";
            this.dIACHIDataGridViewTextBoxColumn.HeaderText = "DIACHI";
            this.dIACHIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dIACHIDataGridViewTextBoxColumn.Name = "dIACHIDataGridViewTextBoxColumn";
            // 
            // nGAYSINHDataGridViewTextBoxColumn
            // 
            this.nGAYSINHDataGridViewTextBoxColumn.DataPropertyName = "NGAYSINH";
            this.nGAYSINHDataGridViewTextBoxColumn.HeaderText = "NGAYSINH";
            this.nGAYSINHDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nGAYSINHDataGridViewTextBoxColumn.Name = "nGAYSINHDataGridViewTextBoxColumn";
            // 
            // GHICHUBAOMAT
            // 
            this.GHICHUBAOMAT.DataPropertyName = "GHICHUBAOMAT";
            this.GHICHUBAOMAT.HeaderText = "GHICHUBAOMAT";
            this.GHICHUBAOMAT.MinimumWidth = 6;
            this.GHICHUBAOMAT.Name = "GHICHUBAOMAT";
            // 
            // kHACHHANGBindingSource
            // 
            this.kHACHHANGBindingSource.DataMember = "KHACHHANG";
            this.kHACHHANGBindingSource.DataSource = this.dS_KH;
            // 
            // dS_KH
            // 
            this.dS_KH.DataSetName = "DS_KH";
            this.dS_KH.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(92, 351);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 17);
            this.label2.TabIndex = 21;
            this.label2.Text = "Ngày Sinh";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Location = new System.Drawing.Point(253, 351);
            this.dtpNgaySinh.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(187, 21);
            this.dtpNgaySinh.TabIndex = 23;
            this.dtpNgaySinh.ValueChanged += new System.EventHandler(this.dtpNgaySinh_ValueChanged);
            // 
            // labelGhiChuBaoMat
            // 
            this.labelGhiChuBaoMat.AutoSize = true;
            this.labelGhiChuBaoMat.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGhiChuBaoMat.Location = new System.Drawing.Point(92, 465);
            this.labelGhiChuBaoMat.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelGhiChuBaoMat.Name = "labelGhiChuBaoMat";
            this.labelGhiChuBaoMat.Size = new System.Drawing.Size(113, 17);
            this.labelGhiChuBaoMat.TabIndex = 24;
            this.labelGhiChuBaoMat.Text = "Ghi chú bảo mật";
            // 
            // txtGhiChuBaoMat
            // 
            this.txtGhiChuBaoMat.Location = new System.Drawing.Point(89, 492);
            this.txtGhiChuBaoMat.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtGhiChuBaoMat.Name = "txtGhiChuBaoMat";
            this.txtGhiChuBaoMat.Size = new System.Drawing.Size(187, 21);
            this.txtGhiChuBaoMat.TabIndex = 25;
            // 
            // btnGiaiMaGhiChu
            // 
            this.btnGiaiMaGhiChu.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnGiaiMaGhiChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaiMaGhiChu.Location = new System.Drawing.Point(310, 482);
            this.btnGiaiMaGhiChu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGiaiMaGhiChu.Name = "btnGiaiMaGhiChu";
            this.btnGiaiMaGhiChu.Size = new System.Drawing.Size(131, 30);
            this.btnGiaiMaGhiChu.TabIndex = 26;
            this.btnGiaiMaGhiChu.Text = "Giải mã (Ghi Chú)";
            this.btnGiaiMaGhiChu.UseVisualStyleBackColor = false;
            this.btnGiaiMaGhiChu.Click += new System.EventHandler(this.btnGiaiMaGhiChu_Click);
            // 
            // kHACHHANGTableAdapter
            // 
            this.kHACHHANGTableAdapter.ClearBeforeFill = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(145, 57);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(216, 40);
            this.label5.TabIndex = 38;
            this.label5.Text = " Khách Hàng";
            // 
            // Form_KhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 695);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnGiaiMaGhiChu);
            this.Controls.Add(this.txtGhiChuBaoMat);
            this.Controls.Add(this.labelGhiChuBaoMat);
            this.Controls.Add(this.dtpNgaySinh);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvKhachHang);
            this.Controls.Add(this.btnGiaiMaSDT);
            this.Controls.Add(this.btnLuuKH);
            this.Controls.Add(this.txtDiaChiKH);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtSDT);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTenKH);
            this.Controls.Add(this.txtTenKH1);
            this.Controls.Add(this.txtMaKH);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Form_KhachHang";
            this.Text = "Form_KhachHang";
            this.Load += new System.EventHandler(this.Form_KhachHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kHACHHANGBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_KH)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGiaiMaSDT;
        private System.Windows.Forms.Button btnLuuKH;
        private System.Windows.Forms.TextBox txtDiaChiKH;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.Label txtTenKH1;
        private System.Windows.Forms.TextBox txtMaKH;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvKhachHang;
        private DS_KH dS_KH;
        private System.Windows.Forms.BindingSource kHACHHANGBindingSource;
        private DS_KHTableAdapters.KHACHHANGTableAdapter kHACHHANGTableAdapter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label labelGhiChuBaoMat;
        private System.Windows.Forms.TextBox txtGhiChuBaoMat;
        private System.Windows.Forms.Button btnGiaiMaGhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn mAKHDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tENKHDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn dIACHIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nGAYSINHDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GHICHUBAOMAT;
        private System.Windows.Forms.Label label5;
    }
}