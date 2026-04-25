using System.Windows.Forms;

namespace DEMO_QLBS_.Tuan_05
{
    partial class Form_Sach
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

            this.btnGiaiMaGiaVon = new System.Windows.Forms.Button();
            this.btnLuuSach = new System.Windows.Forms.Button();
            this.txtGiaVon = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGiaBan = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTacGia = new System.Windows.Forms.TextBox();
            this.txtTenKH1 = new System.Windows.Forms.Label();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaSach = new System.Windows.Forms.TextBox();
            this.lblMaSach = new System.Windows.Forms.Label();
            this.dgvSach = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSoLuongTon = new System.Windows.Forms.TextBox();
            this.btnXemChuKy = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtChuKyDayDu = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnXoaSach = new System.Windows.Forms.Button();
            this.btnCapNhatGiaVon = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGiaiMaGiaVon
            // 
            this.btnGiaiMaGiaVon.BackColor = System.Drawing.Color.Goldenrod;
            this.btnGiaiMaGiaVon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaiMaGiaVon.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiaiMaGiaVon.ForeColor = System.Drawing.Color.DarkRed;
            this.btnGiaiMaGiaVon.Location = new System.Drawing.Point(312, 402);
            this.btnGiaiMaGiaVon.Name = "btnGiaiMaGiaVon";
            this.btnGiaiMaGiaVon.Size = new System.Drawing.Size(85, 25);
            this.btnGiaiMaGiaVon.TabIndex = 29;
            this.btnGiaiMaGiaVon.Text = "Giải mã (GV)";
            this.btnGiaiMaGiaVon.UseVisualStyleBackColor = false;
            this.btnGiaiMaGiaVon.Click += new System.EventHandler(this.btnGiaiMaGiaVon_Click);
            // 
            // btnLuuSach
            // 
            this.btnLuuSach.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLuuSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuSach.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuSach.ForeColor = System.Drawing.Color.DarkRed;
            this.btnLuuSach.Location = new System.Drawing.Point(22, 402);
            this.btnLuuSach.Name = "btnLuuSach";
            this.btnLuuSach.Size = new System.Drawing.Size(75, 25);
            this.btnLuuSach.TabIndex = 28;
            this.btnLuuSach.Text = "Thêm/Lưu";
            this.btnLuuSach.UseVisualStyleBackColor = false;
            this.btnLuuSach.Click += new System.EventHandler(this.btnLuuSach_Click);
            // 
            // txtGiaVon
            // 
            this.txtGiaVon.Location = new System.Drawing.Point(179, 350);
            this.txtGiaVon.Name = "txtGiaVon";
            this.txtGiaVon.Size = new System.Drawing.Size(190, 20);
            this.txtGiaVon.TabIndex = 27;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(56, 350);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 17);
            this.label4.TabIndex = 26;
            this.label4.Text = "Giá Vốn";
            // 
            // txtGiaBan
            // 
            this.txtGiaBan.Location = new System.Drawing.Point(179, 249);
            this.txtGiaBan.Name = "txtGiaBan";
            this.txtGiaBan.Size = new System.Drawing.Size(190, 20);
            this.txtGiaBan.TabIndex = 25;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(54, 249);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 17);
            this.label3.TabIndex = 24;
            this.label3.Text = "Giá Bán";
            // 
            // txtTacGia
            // 
            this.txtTacGia.Location = new System.Drawing.Point(179, 204);
            this.txtTacGia.Name = "txtTacGia";
            this.txtTacGia.Size = new System.Drawing.Size(190, 20);
            this.txtTacGia.TabIndex = 23;
            // 
            // txtTenKH1
            // 
            this.txtTenKH1.AutoSize = true;
            this.txtTenKH1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenKH1.Location = new System.Drawing.Point(56, 207);
            this.txtTenKH1.Name = "txtTenKH1";
            this.txtTenKH1.Size = new System.Drawing.Size(55, 17);
            this.txtTenKH1.TabIndex = 22;
            this.txtTenKH1.Text = "Tác giả";
            // 
            // txtTenSach
            // 
            this.txtTenSach.Location = new System.Drawing.Point(179, 156);
            this.txtTenSach.Name = "txtTenSach";
            this.txtTenSach.Size = new System.Drawing.Size(190, 20);
            this.txtTenSach.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(56, 159);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 17);
            this.label1.TabIndex = 20;
            this.label1.Text = "Tên Sách";
            // 
            // txtMaSach
            // 
            this.txtMaSach.Location = new System.Drawing.Point(179, 113);
            this.txtMaSach.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaSach.Name = "txtMaSach";
            this.txtMaSach.Size = new System.Drawing.Size(190, 20);
            this.txtMaSach.TabIndex = 31;
            // 
            // lblMaSach
            // 
            this.lblMaSach.AutoSize = true;
            this.lblMaSach.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaSach.Location = new System.Drawing.Point(56, 112);
            this.lblMaSach.Name = "lblMaSach";
            this.lblMaSach.Size = new System.Drawing.Size(64, 17);
            this.lblMaSach.TabIndex = 30;
            this.lblMaSach.Text = "Mã Sách";
            // 
            // dgvSach
            // 
            this.dgvSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSach.Dock = System.Windows.Forms.DockStyle.Right;
            this.dgvSach.Location = new System.Drawing.Point(437, 0);
            this.dgvSach.Name = "dgvSach";
            this.dgvSach.RowHeadersWidth = 51;
            this.dgvSach.Size = new System.Drawing.Size(676, 748);
            this.dgvSach.TabIndex = 32;
            this.dgvSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSach_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(53, 303);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 17);
            this.label2.TabIndex = 33;
            this.label2.Text = "Số Lượng Tồn";
            // 
            // txtSoLuongTon
            // 
            this.txtSoLuongTon.Location = new System.Drawing.Point(179, 303);
            this.txtSoLuongTon.Margin = new System.Windows.Forms.Padding(2);
            this.txtSoLuongTon.MaxLength = 10;
            this.txtSoLuongTon.Name = "txtSoLuongTon";
            this.txtSoLuongTon.Size = new System.Drawing.Size(190, 20);
            this.txtSoLuongTon.TabIndex = 34;
            // 
            // btnXemChuKy
            // 
            this.btnXemChuKy.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnXemChuKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemChuKy.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemChuKy.Location = new System.Drawing.Point(270, 491);
            this.btnXemChuKy.Margin = new System.Windows.Forms.Padding(2);
            this.btnXemChuKy.Name = "btnXemChuKy";
            this.btnXemChuKy.Size = new System.Drawing.Size(99, 26);
            this.btnXemChuKy.TabIndex = 36;
            this.btnXemChuKy.Text = "Xem Chữ ký";
            this.btnXemChuKy.UseVisualStyleBackColor = false;
            this.btnXemChuKy.Click += new System.EventHandler(this.btnXemChuKy_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(153, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 40);
            this.label5.TabIndex = 37;
            this.label5.Text = "Sách";
            // 
            // txtChuKyDayDu
            // 
            this.txtChuKyDayDu.Location = new System.Drawing.Point(53, 528);
            this.txtChuKyDayDu.Margin = new System.Windows.Forms.Padding(2);
            this.txtChuKyDayDu.Multiline = true;
            this.txtChuKyDayDu.Name = "txtChuKyDayDu";
            this.txtChuKyDayDu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtChuKyDayDu.Size = new System.Drawing.Size(316, 49);
            this.txtChuKyDayDu.TabIndex = 38;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(56, 495);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 17);
            this.label6.TabIndex = 39;
            this.label6.Text = "Hiển Thị Ck";
            // 
            // btnXoaSach
            // 
            this.btnXoaSach.BackColor = System.Drawing.Color.Crimson;
            this.btnXoaSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaSach.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaSach.ForeColor = System.Drawing.Color.Snow;
            this.btnXoaSach.Location = new System.Drawing.Point(131, 402);
            this.btnXoaSach.Name = "btnXoaSach";
            this.btnXoaSach.Size = new System.Drawing.Size(75, 25);
            this.btnXoaSach.TabIndex = 40;
            this.btnXoaSach.Text = "Xóa ";
            this.btnXoaSach.UseVisualStyleBackColor = false;
            this.btnXoaSach.Click += new System.EventHandler(this.btnXoaSach_Click);
            // 
            // btnCapNhatGiaVon
            // 
            this.btnCapNhatGiaVon.BackColor = System.Drawing.Color.MediumAquamarine;
            this.btnCapNhatGiaVon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatGiaVon.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhatGiaVon.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCapNhatGiaVon.Location = new System.Drawing.Point(231, 402);
            this.btnCapNhatGiaVon.Name = "btnCapNhatGiaVon";
            this.btnCapNhatGiaVon.Size = new System.Drawing.Size(75, 25);
            this.btnCapNhatGiaVon.TabIndex = 41;
            this.btnCapNhatGiaVon.Text = "Cập nhật (GV)";
            this.btnCapNhatGiaVon.UseVisualStyleBackColor = false;
            this.btnCapNhatGiaVon.Click += new System.EventHandler(this.btnCapNhatGiaVon_Click);
            // 
            // Form_Sach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 748);
            this.Controls.Add(this.btnCapNhatGiaVon);
            this.Controls.Add(this.btnXoaSach);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtChuKyDayDu);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnXemChuKy);
            this.Controls.Add(this.txtSoLuongTon);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvSach);
            this.Controls.Add(this.txtMaSach);
            this.Controls.Add(this.lblMaSach);
            this.Controls.Add(this.btnGiaiMaGiaVon);
            this.Controls.Add(this.btnLuuSach);
            this.Controls.Add(this.txtGiaVon);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtGiaBan);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTacGia);
            this.Controls.Add(this.txtTenKH1);
            this.Controls.Add(this.txtTenSach);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form_Sach";
            this.Text = "Form_Sach";
            this.Load += new System.EventHandler(this.Form_Sach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGiaiMaGiaVon;
        private System.Windows.Forms.Button btnLuuSach;
        private System.Windows.Forms.TextBox txtGiaVon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTacGia;
        private System.Windows.Forms.Label txtTenKH1;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaSach;
        private System.Windows.Forms.Label lblMaSach;
        private System.Windows.Forms.DataGridView dgvSach;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSoLuongTon;
        private System.Windows.Forms.Button btnXemChuKy;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtChuKyDayDu;
        private System.Windows.Forms.Label label6;
        private Button btnXoaSach;
        private Button btnCapNhatGiaVon;
    }
}