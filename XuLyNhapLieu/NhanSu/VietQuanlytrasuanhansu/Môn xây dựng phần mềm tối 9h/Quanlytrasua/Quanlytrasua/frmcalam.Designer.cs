namespace Quanlytrasua
{
    partial class frmcalam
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
            this.lblMaca = new System.Windows.Forms.Label();
            this.lblTenCa = new System.Windows.Forms.Label();
            this.Gbd = new System.Windows.Forms.Label();
            this.Gkt = new System.Windows.Forms.Label();
            this.txtMaCa = new System.Windows.Forms.TextBox();
            this.txtTenCa = new System.Windows.Forms.TextBox();
            this.dtpGioBatDau = new System.Windows.Forms.DateTimePicker();
            this.dtpGioKetThuc = new System.Windows.Forms.DateTimePicker();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvCaLam = new System.Windows.Forms.DataGridView();
            this.btnNhap = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaLam)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMaca
            // 
            this.lblMaca.AutoSize = true;
            this.lblMaca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaca.Location = new System.Drawing.Point(9, 9);
            this.lblMaca.Name = "lblMaca";
            this.lblMaca.Size = new System.Drawing.Size(82, 25);
            this.lblMaca.TabIndex = 0;
            this.lblMaca.Text = "Mã Ca :";
            // 
            // lblTenCa
            // 
            this.lblTenCa.AutoSize = true;
            this.lblTenCa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenCa.Location = new System.Drawing.Point(2, 74);
            this.lblTenCa.Name = "lblTenCa";
            this.lblTenCa.Size = new System.Drawing.Size(89, 25);
            this.lblTenCa.TabIndex = 1;
            this.lblTenCa.Text = "Tên Ca :";
            // 
            // Gbd
            // 
            this.Gbd.AutoSize = true;
            this.Gbd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gbd.Location = new System.Drawing.Point(2, 129);
            this.Gbd.Name = "Gbd";
            this.Gbd.Size = new System.Drawing.Size(123, 25);
            this.Gbd.TabIndex = 2;
            this.Gbd.Text = "Giờ bắt đầu :";
            // 
            // Gkt
            // 
            this.Gkt.AutoSize = true;
            this.Gkt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gkt.Location = new System.Drawing.Point(2, 184);
            this.Gkt.Name = "Gkt";
            this.Gkt.Size = new System.Drawing.Size(126, 25);
            this.Gkt.TabIndex = 3;
            this.Gkt.Text = "Giờ kết thúc :";
            // 
            // txtMaCa
            // 
            this.txtMaCa.Location = new System.Drawing.Point(97, 12);
            this.txtMaCa.Multiline = true;
            this.txtMaCa.Name = "txtMaCa";
            this.txtMaCa.Size = new System.Drawing.Size(164, 33);
            this.txtMaCa.TabIndex = 4;
            // 
            // txtTenCa
            // 
            this.txtTenCa.Location = new System.Drawing.Point(97, 65);
            this.txtTenCa.Multiline = true;
            this.txtTenCa.Name = "txtTenCa";
            this.txtTenCa.Size = new System.Drawing.Size(164, 34);
            this.txtTenCa.TabIndex = 5;
            // 
            // dtpGioBatDau
            // 
            this.dtpGioBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpGioBatDau.Location = new System.Drawing.Point(129, 132);
            this.dtpGioBatDau.Name = "dtpGioBatDau";
            this.dtpGioBatDau.ShowUpDown = true;
            this.dtpGioBatDau.Size = new System.Drawing.Size(132, 22);
            this.dtpGioBatDau.TabIndex = 6;
            // 
            // dtpGioKetThuc
            // 
            this.dtpGioKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpGioKetThuc.Location = new System.Drawing.Point(136, 184);
            this.dtpGioKetThuc.Name = "dtpGioKetThuc";
            this.dtpGioKetThuc.ShowUpDown = true;
            this.dtpGioKetThuc.Size = new System.Drawing.Size(133, 22);
            this.dtpGioKetThuc.TabIndex = 7;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(7, 243);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(119, 243);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(233, 243);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 10;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // dgvCaLam
            // 
            this.dgvCaLam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCaLam.Location = new System.Drawing.Point(17, 288);
            this.dgvCaLam.Name = "dgvCaLam";
            this.dgvCaLam.RowHeadersWidth = 51;
            this.dgvCaLam.RowTemplate.Height = 24;
            this.dgvCaLam.Size = new System.Drawing.Size(367, 181);
            this.dgvCaLam.TabIndex = 11;
            // 
            // btnNhap
            // 
            this.btnNhap.Location = new System.Drawing.Point(355, 249);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(75, 23);
            this.btnNhap.TabIndex = 12;
            this.btnNhap.Text = "Nhập";
            this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmcalam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(442, 481);
            this.Controls.Add(this.btnNhap);
            this.Controls.Add(this.dgvCaLam);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dtpGioKetThuc);
            this.Controls.Add(this.dtpGioBatDau);
            this.Controls.Add(this.txtTenCa);
            this.Controls.Add(this.txtMaCa);
            this.Controls.Add(this.Gkt);
            this.Controls.Add(this.Gbd);
            this.Controls.Add(this.lblTenCa);
            this.Controls.Add(this.lblMaca);
            this.Name = "frmcalam";
            this.Text = "Ca Làm";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaLam)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMaca;
        private System.Windows.Forms.Label lblTenCa;
        private System.Windows.Forms.Label Gbd;
        private System.Windows.Forms.Label Gkt;
        private System.Windows.Forms.TextBox txtMaCa;
        private System.Windows.Forms.TextBox txtTenCa;
        private System.Windows.Forms.DateTimePicker dtpGioBatDau;
        private System.Windows.Forms.DateTimePicker dtpGioKetThuc;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvCaLam;
        private System.Windows.Forms.Button btnNhap;
    }
}

