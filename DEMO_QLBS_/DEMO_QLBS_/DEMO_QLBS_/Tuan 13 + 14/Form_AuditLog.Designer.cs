namespace DEMO_QLBS_.Tuan_13___14
{
    partial class Form_AuditLog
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
            this.dgvAuditLog = new System.Windows.Forms.DataGridView();
            this.cmbLogType = new System.Windows.Forms.ComboBox();
            this.btnLoadPasswordLog = new System.Windows.Forms.Button();
            this.btnLoadStandardLog = new System.Windows.Forms.Button();
            this.btnLoadFgaLog = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLog)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAuditLog
            // 
            this.dgvAuditLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuditLog.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvAuditLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvAuditLog.Location = new System.Drawing.Point(0, 204);
            this.dgvAuditLog.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAuditLog.Name = "dgvAuditLog";
            this.dgvAuditLog.RowHeadersWidth = 51;
            this.dgvAuditLog.RowTemplate.Height = 24;
            this.dgvAuditLog.Size = new System.Drawing.Size(1113, 491);
            this.dgvAuditLog.TabIndex = 0;
            // 
            // cmbLogType
            // 
            this.cmbLogType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLogType.FormattingEnabled = true;
            this.cmbLogType.Location = new System.Drawing.Point(20, 98);
            this.cmbLogType.Margin = new System.Windows.Forms.Padding(2);
            this.cmbLogType.Name = "cmbLogType";
            this.cmbLogType.Size = new System.Drawing.Size(632, 22);
            this.cmbLogType.TabIndex = 1;
            // 
            // btnLoadPasswordLog
            // 
            this.btnLoadPasswordLog.BackColor = System.Drawing.Color.MediumAquamarine;
            this.btnLoadPasswordLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadPasswordLog.Location = new System.Drawing.Point(687, 89);
            this.btnLoadPasswordLog.Margin = new System.Windows.Forms.Padding(2);
            this.btnLoadPasswordLog.Name = "btnLoadPasswordLog";
            this.btnLoadPasswordLog.Size = new System.Drawing.Size(113, 38);
            this.btnLoadPasswordLog.TabIndex = 2;
            this.btnLoadPasswordLog.Text = "Xem Log Mật khẩu";
            this.btnLoadPasswordLog.UseVisualStyleBackColor = false;
            // 
            // btnLoadStandardLog
            // 
            this.btnLoadStandardLog.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLoadStandardLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadStandardLog.Location = new System.Drawing.Point(833, 89);
            this.btnLoadStandardLog.Margin = new System.Windows.Forms.Padding(2);
            this.btnLoadStandardLog.Name = "btnLoadStandardLog";
            this.btnLoadStandardLog.Size = new System.Drawing.Size(107, 38);
            this.btnLoadStandardLog.TabIndex = 3;
            this.btnLoadStandardLog.Text = "Xem Log Hệ thống";
            this.btnLoadStandardLog.UseVisualStyleBackColor = false;
            // 
            // btnLoadFgaLog
            // 
            this.btnLoadFgaLog.BackColor = System.Drawing.Color.LightCoral;
            this.btnLoadFgaLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadFgaLog.Location = new System.Drawing.Point(973, 89);
            this.btnLoadFgaLog.Margin = new System.Windows.Forms.Padding(2);
            this.btnLoadFgaLog.Name = "btnLoadFgaLog";
            this.btnLoadFgaLog.Size = new System.Drawing.Size(107, 38);
            this.btnLoadFgaLog.TabIndex = 4;
            this.btnLoadFgaLog.Text = "Xem Log FGA";
            this.btnLoadFgaLog.UseVisualStyleBackColor = false;
            this.btnLoadFgaLog.Click += new System.EventHandler(this.btnLoadFgaLog_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(526, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "AUDIT_LOG";
            // 
            // Form_AuditLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 695);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLoadFgaLog);
            this.Controls.Add(this.btnLoadStandardLog);
            this.Controls.Add(this.btnLoadPasswordLog);
            this.Controls.Add(this.cmbLogType);
            this.Controls.Add(this.dgvAuditLog);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form_AuditLog";
            this.Text = "Form_AuditLog";
            this.Load += new System.EventHandler(this.Form_AuditLog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAuditLog;
        private System.Windows.Forms.ComboBox cmbLogType;
        private System.Windows.Forms.Button btnLoadPasswordLog;
        private System.Windows.Forms.Button btnLoadStandardLog;
        private System.Windows.Forms.Button btnLoadFgaLog;
        private System.Windows.Forms.Label label1;
    }
}