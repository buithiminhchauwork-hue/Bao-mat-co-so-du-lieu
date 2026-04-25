namespace DEMO_QLBS_.Tuan_04
{
    partial class Form_Main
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
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogOut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.trangChủToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýHệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNCC = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNguoiDung = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.sessionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.càiĐặtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stsUserInfo = new System.Windows.Forms.StatusStrip();
            this.stlUserRole = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.menuStripMain.SuspendLayout();
            this.stsUserInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripMain
            // 
            this.menuStripMain.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.menuStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.trangChủToolStripMenuItem,
            this.quảnLýHệThốngToolStripMenuItem,
            this.càiĐặtToolStripMenuItem});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStripMain.Size = new System.Drawing.Size(1113, 30);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogOut,
            this.mnuThoat});
            this.hệThốngToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(103, 26);
            this.hệThốngToolStripMenuItem.Text = "Hệ Thống";
            // 
            // mnuLogOut
            // 
            this.mnuLogOut.Name = "mnuLogOut";
            this.mnuLogOut.Size = new System.Drawing.Size(164, 26);
            this.mnuLogOut.Text = "Đăng xuất";
            this.mnuLogOut.Click += new System.EventHandler(this.mnuLogOut_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(164, 26);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // trangChủToolStripMenuItem
            // 
            this.trangChủToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trangChủToolStripMenuItem.Name = "trangChủToolStripMenuItem";
            this.trangChủToolStripMenuItem.Size = new System.Drawing.Size(106, 26);
            this.trangChủToolStripMenuItem.Text = "Trang chủ";
            this.trangChủToolStripMenuItem.Click += new System.EventHandler(this.mnuTrangChu_Click);
            // 
            // quảnLýHệThốngToolStripMenuItem
            // 
            this.quảnLýHệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQLSach,
            this.mnuQLKhachHang,
            this.mnuQLHoaDon,
            this.mnuQLNCC,
            this.mnuQLNguoiDung,
            this.toolStripMenuItem1,
            this.sessionToolStripMenuItem});
            this.quảnLýHệThốngToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quảnLýHệThốngToolStripMenuItem.Name = "quảnLýHệThốngToolStripMenuItem";
            this.quảnLýHệThốngToolStripMenuItem.Size = new System.Drawing.Size(168, 26);
            this.quảnLýHệThốngToolStripMenuItem.Text = "Quản lý hệ Thống";
            // 
            // mnuQLSach
            // 
            this.mnuQLSach.Name = "mnuQLSach";
            this.mnuQLSach.Size = new System.Drawing.Size(202, 26);
            this.mnuQLSach.Text = "Sách";
            this.mnuQLSach.Click += new System.EventHandler(this.mnuQLSach_Click);
            // 
            // mnuQLKhachHang
            // 
            this.mnuQLKhachHang.Name = "mnuQLKhachHang";
            this.mnuQLKhachHang.Size = new System.Drawing.Size(202, 26);
            this.mnuQLKhachHang.Text = "Khách Hàng";
            this.mnuQLKhachHang.Click += new System.EventHandler(this.mnuQLKhachHang_Click);
            // 
            // mnuQLHoaDon
            // 
            this.mnuQLHoaDon.Name = "mnuQLHoaDon";
            this.mnuQLHoaDon.Size = new System.Drawing.Size(202, 26);
            this.mnuQLHoaDon.Text = "Hóa đơn";
            this.mnuQLHoaDon.Click += new System.EventHandler(this.mnuQLHoaDon_Click);
            // 
            // mnuQLNCC
            // 
            this.mnuQLNCC.Name = "mnuQLNCC";
            this.mnuQLNCC.Size = new System.Drawing.Size(202, 26);
            this.mnuQLNCC.Text = "Nhà Cung Cấp";
            this.mnuQLNCC.Click += new System.EventHandler(this.mnuQLNCC_Click);
            // 
            // mnuQLNguoiDung
            // 
            this.mnuQLNguoiDung.Name = "mnuQLNguoiDung";
            this.mnuQLNguoiDung.Size = new System.Drawing.Size(202, 26);
            this.mnuQLNguoiDung.Text = "Người dùng";
            this.mnuQLNguoiDung.Click += new System.EventHandler(this.mnuQLNguoiDung_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(202, 26);
            this.toolStripMenuItem1.Text = "Session";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.mnuSessionInfo_Click);
            // 
            // sessionToolStripMenuItem
            // 
            this.sessionToolStripMenuItem.Name = "sessionToolStripMenuItem";
            this.sessionToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
            this.sessionToolStripMenuItem.Text = "Audit Log";
            this.sessionToolStripMenuItem.Click += new System.EventHandler(this.mnuAuditLog_Click);
            // 
            // càiĐặtToolStripMenuItem
            // 
            this.càiĐặtToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.càiĐặtToolStripMenuItem.Name = "càiĐặtToolStripMenuItem";
            this.càiĐặtToolStripMenuItem.Size = new System.Drawing.Size(82, 26);
            this.càiĐặtToolStripMenuItem.Text = "Cài đặt";
            // 
            // stsUserInfo
            // 
            this.stsUserInfo.BackColor = System.Drawing.Color.CornflowerBlue;
            this.stsUserInfo.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.stsUserInfo.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlUserRole});
            this.stsUserInfo.Location = new System.Drawing.Point(0, 662);
            this.stsUserInfo.Name = "stsUserInfo";
            this.stsUserInfo.Size = new System.Drawing.Size(1113, 33);
            this.stsUserInfo.TabIndex = 2;
            this.stsUserInfo.Text = "statusStrip1";
            // 
            // stlUserRole
            // 
            this.stlUserRole.Name = "stlUserRole";
            this.stlUserRole.Size = new System.Drawing.Size(199, 28);
            this.stlUserRole.Text = "toolStripStatusLabel1";
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackgroundImage = global::DEMO_QLBS_.Properties.Resources.vangod_;
            this.pnlMainContent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 30);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(1113, 632);
            this.pnlMainContent.TabIndex = 3;
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 695);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.stsUserInfo);
            this.Controls.Add(this.menuStripMain);
            this.MainMenuStrip = this.menuStripMain;
            this.MaximizeBox = false;
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống QL Bán Sách";
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.stsUserInfo.ResumeLayout(false);
            this.stsUserInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.StatusStrip stsUserInfo;
        private System.Windows.Forms.ToolStripStatusLabel stlUserRole;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuLogOut;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem quảnLýHệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuQLSach;
        private System.Windows.Forms.ToolStripMenuItem mnuQLKhachHang;
        private System.Windows.Forms.ToolStripMenuItem mnuQLHoaDon;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNCC;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNguoiDung;
        private System.Windows.Forms.ToolStripMenuItem càiĐặtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trangChủToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sessionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
    }
}