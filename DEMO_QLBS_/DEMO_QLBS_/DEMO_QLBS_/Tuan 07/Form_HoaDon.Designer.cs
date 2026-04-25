namespace DEMO_QLBS_.Tuan_07
{
    partial class Form_HoaDon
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
            this.MaHD = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.MaKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaND = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayLap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaHDNew = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaKH = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMaND = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.btnThemHoaDon = new System.Windows.Forms.Button();
            this.gbHoaDon = new System.Windows.Forms.GroupBox();
            this.gbLoiNhuan = new System.Windows.Forms.GroupBox();
            this.btnGiaiMa = new System.Windows.Forms.Button();
            this.btnMaHoa = new System.Windows.Forms.Button();
            this.txtLoiNhuan = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControlChucNang = new System.Windows.Forms.TabControl();
            this.tpThongTinHD = new System.Windows.Forms.TabPage();
            this.tpMaHoa = new System.Windows.Forms.TabPage();
            this.tpLuu = new System.Windows.Forms.TabPage();
            this.gbKetQua = new System.Windows.Forms.GroupBox();
            this.btnLuuLoiNhuan = new System.Windows.Forms.Button();
            this.txtAESKeyHD = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.gbDGV = new System.Windows.Forms.GroupBox();
            this.LoiNhuan_Enc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AESKey_HD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hOADONBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dS_HD = new DEMO_QLBS_.DS_HD();
            this.hOADONTableAdapter = new DEMO_QLBS_.DS_HDTableAdapters.HOADONTableAdapter();
            this.tableAdapterManager = new DEMO_QLBS_.DS_HDTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.gbHoaDon.SuspendLayout();
            this.gbLoiNhuan.SuspendLayout();
            this.tabControlChucNang.SuspendLayout();
            this.tpThongTinHD.SuspendLayout();
            this.tpMaHoa.SuspendLayout();
            this.tpLuu.SuspendLayout();
            this.gbKetQua.SuspendLayout();
            this.gbDGV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hOADONBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_HD)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTitle.Location = new System.Drawing.Point(127, 34);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(227, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Thêm Hóa Đơn";
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.AutoGenerateColumns = false;
            this.dgvHoaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoaDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaHD,
            this.MaKH,
            this.MaND,
            this.NgayLap,
            this.TongTien,
            this.LoiNhuan_Enc,
            this.AESKey_HD});
            this.dgvHoaDon.DataSource = this.hOADONBindingSource;
            this.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoaDon.Location = new System.Drawing.Point(2, 16);
            this.dgvHoaDon.Margin = new System.Windows.Forms.Padding(2);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.RowHeadersWidth = 51;
            this.dgvHoaDon.RowTemplate.Height = 24;
            this.dgvHoaDon.Size = new System.Drawing.Size(576, 450);
            this.dgvHoaDon.TabIndex = 13;
            // 
            // MaHD
            // 
            this.MaHD.DataPropertyName = "MaHD"; // Quan trọng: Phải khớp với tên cột trong SQL
            this.MaHD.HeaderText = "Mã Hóa Đơn";
            this.MaHD.MinimumWidth = 6;
            this.MaHD.Name = "MaHD";             // Quan trọng: Phải khớp với tên dùng trong row.Cells["MaHD"]
            this.MaHD.Width = 125;
            // 
            // MaKH
            // 
            this.MaKH.DataPropertyName = "MaKH";
            this.MaKH.HeaderText = "MaKH";
            this.MaKH.MinimumWidth = 6;
            this.MaKH.Name = "MaKH";
            // 
            // MaND
            // 
            this.MaND.DataPropertyName = "MaND";
            this.MaND.HeaderText = "MaND";
            this.MaND.MinimumWidth = 6;
            this.MaND.Name = "MaND";
            // 
            // NgayLap
            // 
            this.NgayLap.DataPropertyName = "NgayLap";
            this.NgayLap.HeaderText = "NgayLap";
            this.NgayLap.MinimumWidth = 6;
            this.NgayLap.Name = "NgayLap";
            // 
            // TongTien
            // 
            this.TongTien.DataPropertyName = "TongTien";
            this.TongTien.HeaderText = "TongTien";
            this.TongTien.MinimumWidth = 6;
            this.TongTien.Name = "TongTien";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(15, 41);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 22);
            this.label2.TabIndex = 18;
            this.label2.Text = "Mã HD:";
            // 
            // txtMaHDNew
            // 
            this.txtMaHDNew.Location = new System.Drawing.Point(112, 44);
            this.txtMaHDNew.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaHDNew.Name = "txtMaHDNew";
            this.txtMaHDNew.Size = new System.Drawing.Size(248, 20);
            this.txtMaHDNew.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(12, 88);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 22);
            this.label1.TabIndex = 20;
            this.label1.Text = "Mã KH:";
            // 
            // txtMaKH
            // 
            this.txtMaKH.Location = new System.Drawing.Point(112, 92);
            this.txtMaKH.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaKH.Name = "txtMaKH";
            this.txtMaKH.Size = new System.Drawing.Size(248, 20);
            this.txtMaKH.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(14, 138);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 22);
            this.label3.TabIndex = 22;
            this.label3.Text = "Mã ND:";
            // 
            // txtMaND
            // 
            this.txtMaND.Location = new System.Drawing.Point(112, 141);
            this.txtMaND.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaND.Name = "txtMaND";
            this.txtMaND.Size = new System.Drawing.Size(248, 20);
            this.txtMaND.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(-2, 190);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 22);
            this.label4.TabIndex = 24;
            this.label4.Text = "Ngày Lập:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label5.Location = new System.Drawing.Point(-4, 236);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 22);
            this.label5.TabIndex = 25;
            this.label5.Text = "Tổng Tiền: ";
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.Location = new System.Drawing.Point(112, 190);
            this.dtpNgayLap.Margin = new System.Windows.Forms.Padding(2);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(131, 20);
            this.dtpNgayLap.TabIndex = 26;
            // 
            // txtTongTien
            // 
            this.txtTongTien.Location = new System.Drawing.Point(112, 240);
            this.txtTongTien.Margin = new System.Windows.Forms.Padding(2);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(248, 20);
            this.txtTongTien.TabIndex = 27;
            // 
            // btnThemHoaDon
            // 
            this.btnThemHoaDon.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnThemHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemHoaDon.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThemHoaDon.Location = new System.Drawing.Point(149, 297);
            this.btnThemHoaDon.Margin = new System.Windows.Forms.Padding(2);
            this.btnThemHoaDon.Name = "btnThemHoaDon";
            this.btnThemHoaDon.Size = new System.Drawing.Size(138, 53);
            this.btnThemHoaDon.TabIndex = 28;
            this.btnThemHoaDon.Text = "Thêm Hóa Đơn";
            this.btnThemHoaDon.UseVisualStyleBackColor = false;
            this.btnThemHoaDon.Click += new System.EventHandler(this.btnThemHoaDon_Click);
            // 
            // gbHoaDon
            // 
            this.gbHoaDon.Controls.Add(this.label2);
            this.gbHoaDon.Controls.Add(this.btnThemHoaDon);
            this.gbHoaDon.Controls.Add(this.txtMaHDNew);
            this.gbHoaDon.Controls.Add(this.txtTongTien);
            this.gbHoaDon.Controls.Add(this.label1);
            this.gbHoaDon.Controls.Add(this.label5);
            this.gbHoaDon.Controls.Add(this.dtpNgayLap);
            this.gbHoaDon.Controls.Add(this.txtMaKH);
            this.gbHoaDon.Controls.Add(this.label3);
            this.gbHoaDon.Controls.Add(this.label4);
            this.gbHoaDon.Controls.Add(this.txtMaND);
            this.gbHoaDon.Location = new System.Drawing.Point(14, 18);
            this.gbHoaDon.Margin = new System.Windows.Forms.Padding(2);
            this.gbHoaDon.Name = "gbHoaDon";
            this.gbHoaDon.Padding = new System.Windows.Forms.Padding(2);
            this.gbHoaDon.Size = new System.Drawing.Size(432, 355);
            this.gbHoaDon.TabIndex = 29;
            this.gbHoaDon.TabStop = false;
            this.gbHoaDon.Text = "Thông tin Hóa đơn";
            // 
            // gbLoiNhuan
            // 
            this.gbLoiNhuan.Controls.Add(this.btnGiaiMa);
            this.gbLoiNhuan.Controls.Add(this.btnMaHoa);
            this.gbLoiNhuan.Controls.Add(this.txtLoiNhuan);
            this.gbLoiNhuan.Controls.Add(this.label6);
            this.gbLoiNhuan.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.gbLoiNhuan.Location = new System.Drawing.Point(22, 31);
            this.gbLoiNhuan.Margin = new System.Windows.Forms.Padding(2);
            this.gbLoiNhuan.Name = "gbLoiNhuan";
            this.gbLoiNhuan.Padding = new System.Windows.Forms.Padding(2);
            this.gbLoiNhuan.Size = new System.Drawing.Size(438, 210);
            this.gbLoiNhuan.TabIndex = 30;
            this.gbLoiNhuan.TabStop = false;
            this.gbLoiNhuan.Text = "Quản lý Lợi nhuận";
            // 
            // btnGiaiMa
            // 
            this.btnGiaiMa.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnGiaiMa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaiMa.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnGiaiMa.Location = new System.Drawing.Point(249, 124);
            this.btnGiaiMa.Margin = new System.Windows.Forms.Padding(2);
            this.btnGiaiMa.Name = "btnGiaiMa";
            this.btnGiaiMa.Size = new System.Drawing.Size(73, 33);
            this.btnGiaiMa.TabIndex = 3;
            this.btnGiaiMa.Text = "Giải mã";
            this.btnGiaiMa.UseVisualStyleBackColor = false;
            this.btnGiaiMa.Click += new System.EventHandler(this.btnGiaiMa_Click);
            // 
            // btnMaHoa
            // 
            this.btnMaHoa.BackColor = System.Drawing.Color.IndianRed;
            this.btnMaHoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaHoa.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnMaHoa.Location = new System.Drawing.Point(95, 124);
            this.btnMaHoa.Margin = new System.Windows.Forms.Padding(2);
            this.btnMaHoa.Name = "btnMaHoa";
            this.btnMaHoa.Size = new System.Drawing.Size(73, 33);
            this.btnMaHoa.TabIndex = 2;
            this.btnMaHoa.Text = "Mã hóa";
            this.btnMaHoa.UseVisualStyleBackColor = false;
            this.btnMaHoa.Click += new System.EventHandler(this.btnMaHoa_Click);
            // 
            // txtLoiNhuan
            // 
            this.txtLoiNhuan.Location = new System.Drawing.Point(158, 44);
            this.txtLoiNhuan.Margin = new System.Windows.Forms.Padding(2);
            this.txtLoiNhuan.Name = "txtLoiNhuan";
            this.txtLoiNhuan.Size = new System.Drawing.Size(276, 20);
            this.txtLoiNhuan.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(4, 42);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 22);
            this.label6.TabIndex = 0;
            this.label6.Text = "Lợi nhuận (Gốc):";
            // 
            // tabControlChucNang
            // 
            this.tabControlChucNang.Controls.Add(this.tpThongTinHD);
            this.tabControlChucNang.Controls.Add(this.tpMaHoa);
            this.tabControlChucNang.Controls.Add(this.tpLuu);
            this.tabControlChucNang.Location = new System.Drawing.Point(35, 76);
            this.tabControlChucNang.Margin = new System.Windows.Forms.Padding(2);
            this.tabControlChucNang.Multiline = true;
            this.tabControlChucNang.Name = "tabControlChucNang";
            this.tabControlChucNang.SelectedIndex = 0;
            this.tabControlChucNang.Size = new System.Drawing.Size(478, 431);
            this.tabControlChucNang.TabIndex = 31;
            // 
            // tpThongTinHD
            // 
            this.tpThongTinHD.Controls.Add(this.gbHoaDon);
            this.tpThongTinHD.Location = new System.Drawing.Point(4, 23);
            this.tpThongTinHD.Margin = new System.Windows.Forms.Padding(2);
            this.tpThongTinHD.Name = "tpThongTinHD";
            this.tpThongTinHD.Padding = new System.Windows.Forms.Padding(2);
            this.tpThongTinHD.Size = new System.Drawing.Size(470, 404);
            this.tpThongTinHD.TabIndex = 0;
            this.tpThongTinHD.Text = "1. Thêm/Chọn Hóa đơn";
            this.tpThongTinHD.UseVisualStyleBackColor = true;
            // 
            // tpMaHoa
            // 
            this.tpMaHoa.Controls.Add(this.gbLoiNhuan);
            this.tpMaHoa.Location = new System.Drawing.Point(4, 23);
            this.tpMaHoa.Margin = new System.Windows.Forms.Padding(2);
            this.tpMaHoa.Name = "tpMaHoa";
            this.tpMaHoa.Padding = new System.Windows.Forms.Padding(2);
            this.tpMaHoa.Size = new System.Drawing.Size(470, 404);
            this.tpMaHoa.TabIndex = 1;
            this.tpMaHoa.Text = "2. Mã hóa Lợi nhuận";
            this.tpMaHoa.UseVisualStyleBackColor = true;
            // 
            // tpLuu
            // 
            this.tpLuu.Controls.Add(this.gbKetQua);
            this.tpLuu.Location = new System.Drawing.Point(4, 23);
            this.tpLuu.Margin = new System.Windows.Forms.Padding(2);
            this.tpLuu.Name = "tpLuu";
            this.tpLuu.Padding = new System.Windows.Forms.Padding(2);
            this.tpLuu.Size = new System.Drawing.Size(470, 404);
            this.tpLuu.TabIndex = 2;
            this.tpLuu.Text = "3. Kết quả & Lưu";
            this.tpLuu.UseVisualStyleBackColor = true;
            // 
            // gbKetQua
            // 
            this.gbKetQua.Controls.Add(this.btnLuuLoiNhuan);
            this.gbKetQua.Controls.Add(this.txtAESKeyHD);
            this.gbKetQua.Controls.Add(this.label8);
            this.gbKetQua.Controls.Add(this.rtbOutput);
            this.gbKetQua.Controls.Add(this.label7);
            this.gbKetQua.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.gbKetQua.Location = new System.Drawing.Point(20, 5);
            this.gbKetQua.Margin = new System.Windows.Forms.Padding(2);
            this.gbKetQua.Name = "gbKetQua";
            this.gbKetQua.Padding = new System.Windows.Forms.Padding(2);
            this.gbKetQua.Size = new System.Drawing.Size(410, 317);
            this.gbKetQua.TabIndex = 0;
            this.gbKetQua.TabStop = false;
            this.gbKetQua.Text = "Kết quả Mã hóa & Lưu";
            // 
            // btnLuuLoiNhuan
            // 
            this.btnLuuLoiNhuan.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnLuuLoiNhuan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuLoiNhuan.Location = new System.Drawing.Point(136, 250);
            this.btnLuuLoiNhuan.Margin = new System.Windows.Forms.Padding(2);
            this.btnLuuLoiNhuan.Name = "btnLuuLoiNhuan";
            this.btnLuuLoiNhuan.Size = new System.Drawing.Size(101, 31);
            this.btnLuuLoiNhuan.TabIndex = 4;
            this.btnLuuLoiNhuan.Text = "Lưu Lợi nhuận";
            this.btnLuuLoiNhuan.UseVisualStyleBackColor = false;
            this.btnLuuLoiNhuan.Click += new System.EventHandler(this.btnLuuLoiNhuan_Click);
            // 
            // txtAESKeyHD
            // 
            this.txtAESKeyHD.Location = new System.Drawing.Point(10, 194);
            this.txtAESKeyHD.Margin = new System.Windows.Forms.Padding(2);
            this.txtAESKeyHD.Name = "txtAESKeyHD";
            this.txtAESKeyHD.Size = new System.Drawing.Size(378, 20);
            this.txtAESKeyHD.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label8.Location = new System.Drawing.Point(7, 156);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(187, 22);
            this.label8.TabIndex = 2;
            this.label8.Text = "Khóa AES Enc (RSA)";
            // 
            // rtbOutput
            // 
            this.rtbOutput.Location = new System.Drawing.Point(8, 72);
            this.rtbOutput.Margin = new System.Windows.Forms.Padding(2);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.Size = new System.Drawing.Size(380, 59);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label7.Location = new System.Drawing.Point(7, 40);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(184, 22);
            this.label7.TabIndex = 0;
            this.label7.Text = "Lợi nhuận Enc (AES)";
            // 
            // gbDGV
            // 
            this.gbDGV.Controls.Add(this.dgvHoaDon);
            this.gbDGV.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDGV.Location = new System.Drawing.Point(522, 34);
            this.gbDGV.Margin = new System.Windows.Forms.Padding(2);
            this.gbDGV.Name = "gbDGV";
            this.gbDGV.Padding = new System.Windows.Forms.Padding(2);
            this.gbDGV.Size = new System.Drawing.Size(580, 468);
            this.gbDGV.TabIndex = 32;
            this.gbDGV.TabStop = false;
            this.gbDGV.Text = "Danh sách Hóa đơn";
            // 
            // LoiNhuan_Enc
            // 
            this.LoiNhuan_Enc.DataPropertyName = "LOINHUAN_ENC";
            this.LoiNhuan_Enc.HeaderText = "LOINHUAN_ENC";
            this.LoiNhuan_Enc.MinimumWidth = 6;
            this.LoiNhuan_Enc.Name = "LoiNhuan_Enc";
            // 
            // AESKey_HD
            // 
            this.AESKey_HD.DataPropertyName = "AESKEY_HD";
            this.AESKey_HD.HeaderText = "AESKEY_HD";
            this.AESKey_HD.MinimumWidth = 6;
            this.AESKey_HD.Name = "AESKey_HD";
            // 
            // hOADONBindingSource
            // 
            this.hOADONBindingSource.DataMember = "HOADON";
            this.hOADONBindingSource.DataSource = this.dS_HD;
            // 
            // dS_HD
            // 
            this.dS_HD.DataSetName = "DS_HD";
            this.dS_HD.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hOADONTableAdapter
            // 
            this.hOADONTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.HOADONTableAdapter = this.hOADONTableAdapter;
            this.tableAdapterManager.UpdateOrder = DEMO_QLBS_.DS_HDTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // Form_HoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 695);
            this.Controls.Add(this.gbDGV);
            this.Controls.Add(this.tabControlChucNang);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form_HoaDon";
            this.Text = "Form_HoaDon";
            this.Load += new System.EventHandler(this.Form_HoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.gbHoaDon.ResumeLayout(false);
            this.gbHoaDon.PerformLayout();
            this.gbLoiNhuan.ResumeLayout(false);
            this.gbLoiNhuan.PerformLayout();
            this.tabControlChucNang.ResumeLayout(false);
            this.tpThongTinHD.ResumeLayout(false);
            this.tpMaHoa.ResumeLayout(false);
            this.tpLuu.ResumeLayout(false);
            this.gbKetQua.ResumeLayout(false);
            this.gbKetQua.PerformLayout();
            this.gbDGV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.hOADONBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dS_HD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private DS_HD dS_HD;
        private System.Windows.Forms.BindingSource hOADONBindingSource;
        private DS_HDTableAdapters.HOADONTableAdapter hOADONTableAdapter;
        private DS_HDTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridViewTextBoxColumn mAKHDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mANDDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaHDNew;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaKH;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMaND;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Button btnThemHoaDon;
        private System.Windows.Forms.GroupBox gbHoaDon;
        private System.Windows.Forms.GroupBox gbLoiNhuan;
        private System.Windows.Forms.TabControl tabControlChucNang;
        private System.Windows.Forms.TabPage tpThongTinHD;
        private System.Windows.Forms.TabPage tpMaHoa;
        private System.Windows.Forms.TabPage tpLuu;
        private System.Windows.Forms.GroupBox gbKetQua;
        private System.Windows.Forms.Button btnGiaiMa;
        private System.Windows.Forms.Button btnMaHoa;
        private System.Windows.Forms.TextBox txtLoiNhuan;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnLuuLoiNhuan;
        private System.Windows.Forms.TextBox txtAESKeyHD;
        private System.Windows.Forms.GroupBox gbDGV;
        private System.Windows.Forms.DataGridViewTextBoxColumn mAHDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaND;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayLap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn lOINHUANENCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aESKEYHDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaND;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayLap;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoiNhuan_Enc;
        private System.Windows.Forms.DataGridViewTextBoxColumn AESKey_HD;
        // Khai báo biến ở cuối file Designer
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHD;
    }
}