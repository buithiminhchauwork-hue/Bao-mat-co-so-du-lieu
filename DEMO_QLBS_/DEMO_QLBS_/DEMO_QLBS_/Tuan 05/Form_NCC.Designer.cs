namespace DEMO_QLBS_.Tuan_05
{
    partial class Form_NCC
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
            this.txtMaNCC = new System.Windows.Forms.TextBox();
            this.txtTenNCC = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDiaChiNCC = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtThongTinLienHe = new System.Windows.Forms.TextBox();
            this.btnLuuNCC = new System.Windows.Forms.Button();
            this.btnGiaiMaTT = new System.Windows.Forms.Button();
            this.dgvNCC = new System.Windows.Forms.DataGridView();
            this.mANCCDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tENNCCDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dIACHINCCDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tHONGTINLIENHEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.THONGTINHOPDONG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DANHGIA_ENC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AESKEY_NCC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nHACUNGCAPBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dS_NCC = new DEMO_QLBS_.DS_NCC();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtThongTinHopDong = new System.Windows.Forms.TextBox();
            this.btnGiaiMaHopDong = new System.Windows.Forms.Button();
            this.nHACUNGCAPTableAdapter = new DEMO_QLBS_.DS_NCCTableAdapters.NHACUNGCAPTableAdapter();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtDanhGiaNCC = new System.Windows.Forms.Label();
            this.txtAESKeyNCC = new System.Windows.Forms.RichTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnDG = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNCC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nHACUNGCAPBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_NCC)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(89, 137);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã NCC";
            // 
            // txtMaNCC
            // 
            this.txtMaNCC.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNCC.Location = new System.Drawing.Point(246, 128);
            this.txtMaNCC.Name = "txtMaNCC";
            this.txtMaNCC.Size = new System.Drawing.Size(174, 25);
            this.txtMaNCC.TabIndex = 1;
            // 
            // txtTenNCC
            // 
            this.txtTenNCC.AutoSize = true;
            this.txtTenNCC.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenNCC.Location = new System.Drawing.Point(89, 183);
            this.txtTenNCC.Name = "txtTenNCC";
            this.txtTenNCC.Size = new System.Drawing.Size(71, 17);
            this.txtTenNCC.TabIndex = 2;
            this.txtTenNCC.Text = "Tên NCC";
            // 
            // txtTenKH
            // 
            this.txtTenKH.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenKH.Location = new System.Drawing.Point(246, 174);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.Size = new System.Drawing.Size(174, 25);
            this.txtTenKH.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(89, 223);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Địa chỉ NCC";
            // 
            // txtDiaChiNCC
            // 
            this.txtDiaChiNCC.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiaChiNCC.Location = new System.Drawing.Point(246, 220);
            this.txtDiaChiNCC.Name = "txtDiaChiNCC";
            this.txtDiaChiNCC.Size = new System.Drawing.Size(174, 25);
            this.txtDiaChiNCC.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(89, 271);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Thông tin Liên hệ";
            // 
            // txtThongTinLienHe
            // 
            this.txtThongTinLienHe.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThongTinLienHe.Location = new System.Drawing.Point(246, 268);
            this.txtThongTinLienHe.Name = "txtThongTinLienHe";
            this.txtThongTinLienHe.Size = new System.Drawing.Size(174, 25);
            this.txtThongTinLienHe.TabIndex = 7;
            // 
            // btnLuuNCC
            // 
            this.btnLuuNCC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuNCC.Location = new System.Drawing.Point(86, 491);
            this.btnLuuNCC.Name = "btnLuuNCC";
            this.btnLuuNCC.Size = new System.Drawing.Size(75, 25);
            this.btnLuuNCC.TabIndex = 8;
            this.btnLuuNCC.Text = "Thêm/Lưu";
            this.btnLuuNCC.UseVisualStyleBackColor = true;
            this.btnLuuNCC.Click += new System.EventHandler(this.btnLuuNCC_Click);
            // 
            // btnGiaiMaTT
            // 
            this.btnGiaiMaTT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaiMaTT.Location = new System.Drawing.Point(167, 491);
            this.btnGiaiMaTT.Name = "btnGiaiMaTT";
            this.btnGiaiMaTT.Size = new System.Drawing.Size(85, 25);
            this.btnGiaiMaTT.TabIndex = 9;
            this.btnGiaiMaTT.Text = "Giải mã (TT)";
            this.btnGiaiMaTT.UseVisualStyleBackColor = true;
            this.btnGiaiMaTT.Click += new System.EventHandler(this.btnGiaiMaTT_Click);
            // 
            // dgvNCC
            // 
            this.dgvNCC.AutoGenerateColumns = false;
            this.dgvNCC.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNCC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNCC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mANCCDataGridViewTextBoxColumn,
            this.tENNCCDataGridViewTextBoxColumn,
            this.dIACHINCCDataGridViewTextBoxColumn,
            this.tHONGTINLIENHEDataGridViewTextBoxColumn,
            this.THONGTINHOPDONG,
            this.DANHGIA_ENC,
            this.AESKEY_NCC});
            this.dgvNCC.DataSource = this.nHACUNGCAPBindingSource;
            this.dgvNCC.Dock = System.Windows.Forms.DockStyle.Right;
            this.dgvNCC.Location = new System.Drawing.Point(562, 0);
            this.dgvNCC.Name = "dgvNCC";
            this.dgvNCC.RowHeadersWidth = 51;
            this.dgvNCC.Size = new System.Drawing.Size(551, 695);
            this.dgvNCC.TabIndex = 10;
            this.dgvNCC.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNCC_CellClick);
            // 
            // mANCCDataGridViewTextBoxColumn
            // 
            this.mANCCDataGridViewTextBoxColumn.DataPropertyName = "MANCC";
            this.mANCCDataGridViewTextBoxColumn.HeaderText = "MANCC";
            this.mANCCDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.mANCCDataGridViewTextBoxColumn.Name = "mANCCDataGridViewTextBoxColumn";
            // 
            // tENNCCDataGridViewTextBoxColumn
            // 
            this.tENNCCDataGridViewTextBoxColumn.DataPropertyName = "TENNCC";
            this.tENNCCDataGridViewTextBoxColumn.HeaderText = "TENNCC";
            this.tENNCCDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tENNCCDataGridViewTextBoxColumn.Name = "tENNCCDataGridViewTextBoxColumn";
            // 
            // dIACHINCCDataGridViewTextBoxColumn
            // 
            this.dIACHINCCDataGridViewTextBoxColumn.DataPropertyName = "DIACHINCC";
            this.dIACHINCCDataGridViewTextBoxColumn.HeaderText = "DIACHINCC";
            this.dIACHINCCDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dIACHINCCDataGridViewTextBoxColumn.Name = "dIACHINCCDataGridViewTextBoxColumn";
            // 
            // tHONGTINLIENHEDataGridViewTextBoxColumn
            // 
            this.tHONGTINLIENHEDataGridViewTextBoxColumn.DataPropertyName = "THONGTINLIENHE";
            this.tHONGTINLIENHEDataGridViewTextBoxColumn.HeaderText = "THONGTINLIENHE";
            this.tHONGTINLIENHEDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tHONGTINLIENHEDataGridViewTextBoxColumn.Name = "tHONGTINLIENHEDataGridViewTextBoxColumn";
            // 
            // THONGTINHOPDONG
            // 
            this.THONGTINHOPDONG.DataPropertyName = "THONGTINHOPDONG";
            this.THONGTINHOPDONG.HeaderText = "THONGTINHOPDONG";
            this.THONGTINHOPDONG.Name = "THONGTINHOPDONG";
            // 
            // DANHGIA_ENC
            // 
            this.DANHGIA_ENC.DataPropertyName = "DANHGIA_ENC";
            this.DANHGIA_ENC.HeaderText = "DANHGIA_ENC";
            this.DANHGIA_ENC.Name = "DANHGIA_ENC";
            // 
            // AESKEY_NCC
            // 
            this.AESKEY_NCC.DataPropertyName = "AESKEY_NCC";
            this.AESKEY_NCC.HeaderText = "AESKEY_NCC";
            this.AESKEY_NCC.Name = "AESKEY_NCC";
            // 
            // nHACUNGCAPBindingSource
            // 
            this.nHACUNGCAPBindingSource.DataMember = "NHACUNGCAP";
            this.nHACUNGCAPBindingSource.DataSource = this.dS_NCC;
            // 
            // dS_NCC
            // 
            this.dS_NCC.DataSetName = "DS_NCC";
            this.dS_NCC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(159, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 36);
            this.label2.TabIndex = 11;
            this.label2.Text = "Thêm NCC";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(90, 310);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 17);
            this.label5.TabIndex = 12;
            this.label5.Text = "Thông tin hợp đồng";
            // 
            // txtThongTinHopDong
            // 
            this.txtThongTinHopDong.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThongTinHopDong.Location = new System.Drawing.Point(246, 310);
            this.txtThongTinHopDong.Name = "txtThongTinHopDong";
            this.txtThongTinHopDong.Size = new System.Drawing.Size(174, 25);
            this.txtThongTinHopDong.TabIndex = 13;
            // 
            // btnGiaiMaHopDong
            // 
            this.btnGiaiMaHopDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaiMaHopDong.Location = new System.Drawing.Point(258, 491);
            this.btnGiaiMaHopDong.Name = "btnGiaiMaHopDong";
            this.btnGiaiMaHopDong.Size = new System.Drawing.Size(85, 25);
            this.btnGiaiMaHopDong.TabIndex = 14;
            this.btnGiaiMaHopDong.Text = "Giải mã (HD)";
            this.btnGiaiMaHopDong.UseVisualStyleBackColor = true;
            this.btnGiaiMaHopDong.Click += new System.EventHandler(this.btnGiaiMaHopDong_Click);
            // 
            // nHACUNGCAPTableAdapter
            // 
            this.nHACUNGCAPTableAdapter.ClearBeforeFill = true;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(246, 355);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(174, 25);
            this.textBox1.TabIndex = 16;
            // 
            // txtDanhGiaNCC
            // 
            this.txtDanhGiaNCC.AutoSize = true;
            this.txtDanhGiaNCC.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDanhGiaNCC.Location = new System.Drawing.Point(90, 355);
            this.txtDanhGiaNCC.Name = "txtDanhGiaNCC";
            this.txtDanhGiaNCC.Size = new System.Drawing.Size(102, 17);
            this.txtDanhGiaNCC.TabIndex = 15;
            this.txtDanhGiaNCC.Text = "Đánh giá NCC";
            // 
            // txtAESKeyNCC
            // 
            this.txtAESKeyNCC.Location = new System.Drawing.Point(89, 407);
            this.txtAESKeyNCC.Name = "txtAESKeyNCC";
            this.txtAESKeyNCC.Size = new System.Drawing.Size(331, 62);
            this.txtAESKeyNCC.TabIndex = 22;
            this.txtAESKeyNCC.Text = "";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(86, 384);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(178, 17);
            this.label6.TabIndex = 21;
            this.label6.Text = "Khóa AES đã mã hóa RSA";
            // 
            // btnDG
            // 
            this.btnDG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDG.Location = new System.Drawing.Point(349, 491);
            this.btnDG.Name = "btnDG";
            this.btnDG.Size = new System.Drawing.Size(85, 25);
            this.btnDG.TabIndex = 23;
            this.btnDG.Text = "Giải mã (DG)";
            this.btnDG.UseVisualStyleBackColor = true;
            this.btnDG.Click += new System.EventHandler(this.btnDG_Click);
            // 
            // Form_NCC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 695);
            this.Controls.Add(this.btnDG);
            this.Controls.Add(this.txtAESKeyNCC);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.txtDanhGiaNCC);
            this.Controls.Add(this.btnGiaiMaHopDong);
            this.Controls.Add(this.txtThongTinHopDong);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvNCC);
            this.Controls.Add(this.btnGiaiMaTT);
            this.Controls.Add(this.btnLuuNCC);
            this.Controls.Add(this.txtThongTinLienHe);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtDiaChiNCC);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTenKH);
            this.Controls.Add(this.txtTenNCC);
            this.Controls.Add(this.txtMaNCC);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form_NCC";
            this.Text = "Form_NCC";
            this.Click += new System.EventHandler(this.btnGiaiMaTT_Click);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNCC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nHACUNGCAPBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_NCC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.Label txtTenNCC;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDiaChiNCC;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtThongTinLienHe;
        private System.Windows.Forms.Button btnLuuNCC;
        private System.Windows.Forms.Button btnGiaiMaTT;
        private System.Windows.Forms.DataGridView dgvNCC;
        private DS_NCC dS_NCC;
        private System.Windows.Forms.BindingSource nHACUNGCAPBindingSource;
        private DS_NCCTableAdapters.NHACUNGCAPTableAdapter nHACUNGCAPTableAdapter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtThongTinHopDong;
        private System.Windows.Forms.Button btnGiaiMaHopDong;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label txtDanhGiaNCC;
        private System.Windows.Forms.RichTextBox txtAESKeyNCC;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn mANCCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tENNCCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dIACHINCCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tHONGTINLIENHEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn THONGTINHOPDONG;
        private System.Windows.Forms.DataGridViewTextBoxColumn DANHGIA_ENC;
        private System.Windows.Forms.DataGridViewTextBoxColumn AESKEY_NCC;
    }
}