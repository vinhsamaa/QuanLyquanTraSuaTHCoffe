namespace Quanlytrasua
{
    partial class frmphanca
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
            this.lblphanca = new System.Windows.Forms.Label();
            this.lblnhanvien = new System.Windows.Forms.Label();
            this.lblmaca = new System.Windows.Forms.Label();
            this.lblngaylam = new System.Windows.Forms.Label();
            this.txtMaPhanCa = new System.Windows.Forms.TextBox();
            this.cboMaNhanVien = new System.Windows.Forms.ComboBox();
            this.cboMaCa = new System.Windows.Forms.ComboBox();
            this.dtpNgayLam = new System.Windows.Forms.DateTimePicker();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvPhanCa = new System.Windows.Forms.DataGridView();
            this.btnNhap = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhanCa)).BeginInit();
            this.SuspendLayout();
            // 
            // lblphanca
            // 
            this.lblphanca.AutoSize = true;
            this.lblphanca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblphanca.Location = new System.Drawing.Point(2, 17);
            this.lblphanca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblphanca.Name = "lblphanca";
            this.lblphanca.Size = new System.Drawing.Size(104, 20);
            this.lblphanca.TabIndex = 0;
            this.lblphanca.Text = "Mã Phân Ca :";
            // 
            // lblnhanvien
            // 
            this.lblnhanvien.AutoSize = true;
            this.lblnhanvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnhanvien.Location = new System.Drawing.Point(2, 58);
            this.lblnhanvien.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblnhanvien.Name = "lblnhanvien";
            this.lblnhanvien.Size = new System.Drawing.Size(117, 20);
            this.lblnhanvien.TabIndex = 1;
            this.lblnhanvien.Text = "Mã Nhân Viên :";
            // 
            // lblmaca
            // 
            this.lblmaca.AutoSize = true;
            this.lblmaca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmaca.Location = new System.Drawing.Point(9, 103);
            this.lblmaca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblmaca.Name = "lblmaca";
            this.lblmaca.Size = new System.Drawing.Size(63, 20);
            this.lblmaca.TabIndex = 2;
            this.lblmaca.Text = "Mã Ca :";
            // 
            // lblngaylam
            // 
            this.lblngaylam.AutoSize = true;
            this.lblngaylam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblngaylam.Location = new System.Drawing.Point(2, 146);
            this.lblngaylam.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblngaylam.Name = "lblngaylam";
            this.lblngaylam.Size = new System.Drawing.Size(88, 20);
            this.lblngaylam.TabIndex = 3;
            this.lblngaylam.Text = "Ngày Làm :";
            // 
            // txtMaPhanCa
            // 
            this.txtMaPhanCa.Location = new System.Drawing.Point(106, 17);
            this.txtMaPhanCa.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMaPhanCa.Multiline = true;
            this.txtMaPhanCa.Name = "txtMaPhanCa";
            this.txtMaPhanCa.Size = new System.Drawing.Size(111, 21);
            this.txtMaPhanCa.TabIndex = 4;
            // 
            // cboMaNhanVien
            // 
            this.cboMaNhanVien.FormattingEnabled = true;
            this.cboMaNhanVien.Location = new System.Drawing.Point(118, 58);
            this.cboMaNhanVien.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMaNhanVien.Name = "cboMaNhanVien";
            this.cboMaNhanVien.Size = new System.Drawing.Size(94, 21);
            this.cboMaNhanVien.TabIndex = 5;
            // 
            // cboMaCa
            // 
            this.cboMaCa.FormattingEnabled = true;
            this.cboMaCa.Location = new System.Drawing.Point(118, 104);
            this.cboMaCa.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMaCa.Name = "cboMaCa";
            this.cboMaCa.Size = new System.Drawing.Size(92, 21);
            this.cboMaCa.TabIndex = 6;
            // 
            // dtpNgayLam
            // 
            this.dtpNgayLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayLam.Location = new System.Drawing.Point(111, 148);
            this.dtpNgayLam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpNgayLam.Name = "dtpNgayLam";
            this.dtpNgayLam.Size = new System.Drawing.Size(100, 20);
            this.dtpNgayLam.TabIndex = 7;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(6, 183);
            this.btnThem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(56, 19);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(106, 183);
            this.btnSua.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(56, 19);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(188, 183);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(56, 19);
            this.btnXoa.TabIndex = 10;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // dgvPhanCa
            // 
            this.dgvPhanCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhanCa.Location = new System.Drawing.Point(12, 222);
            this.dgvPhanCa.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvPhanCa.Name = "dgvPhanCa";
            this.dgvPhanCa.RowHeadersWidth = 51;
            this.dgvPhanCa.RowTemplate.Height = 24;
            this.dgvPhanCa.Size = new System.Drawing.Size(268, 136);
            this.dgvPhanCa.TabIndex = 11;
            // 
            // btnNhap
            // 
            this.btnNhap.Location = new System.Drawing.Point(266, 183);
            this.btnNhap.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(56, 19);
            this.btnNhap.TabIndex = 12;
            this.btnNhap.Text = "Nhập";
            this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            // 
            // frmphanca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(331, 371);
            this.Controls.Add(this.btnNhap);
            this.Controls.Add(this.dgvPhanCa);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dtpNgayLam);
            this.Controls.Add(this.cboMaCa);
            this.Controls.Add(this.cboMaNhanVien);
            this.Controls.Add(this.txtMaPhanCa);
            this.Controls.Add(this.lblngaylam);
            this.Controls.Add(this.lblmaca);
            this.Controls.Add(this.lblnhanvien);
            this.Controls.Add(this.lblphanca);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmphanca";
            this.Text = "frmphanca";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhanCa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblphanca;
        private System.Windows.Forms.Label lblnhanvien;
        private System.Windows.Forms.Label lblmaca;
        private System.Windows.Forms.Label lblngaylam;
        private System.Windows.Forms.TextBox txtMaPhanCa;
        private System.Windows.Forms.ComboBox cboMaNhanVien;
        private System.Windows.Forms.ComboBox cboMaCa;
        private System.Windows.Forms.DateTimePicker dtpNgayLam;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvPhanCa;
        private System.Windows.Forms.Button btnNhap;
    }
}