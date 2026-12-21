namespace Quanlytrasua
{
    partial class frmchamcong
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
            this.lblmachamcong = new System.Windows.Forms.Label();
            this.lblmaphancong = new System.Windows.Forms.Label();
            this.lblgiovao = new System.Windows.Forms.Label();
            this.lblgiora = new System.Windows.Forms.Label();
            this.txtMaChamCong = new System.Windows.Forms.TextBox();
            this.cboMaPhanCa = new System.Windows.Forms.ComboBox();
            this.dtpGioVao = new System.Windows.Forms.DateTimePicker();
            this.dtpGioRa = new System.Windows.Forms.DateTimePicker();
            this.dgvChamCong = new System.Windows.Forms.DataGridView();
            this.btnthem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNhap = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChamCong)).BeginInit();
            this.SuspendLayout();
            // 
            // lblmachamcong
            // 
            this.lblmachamcong.AutoSize = true;
            this.lblmachamcong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmachamcong.Location = new System.Drawing.Point(12, 19);
            this.lblmachamcong.Name = "lblmachamcong";
            this.lblmachamcong.Size = new System.Drawing.Size(162, 25);
            this.lblmachamcong.TabIndex = 0;
            this.lblmachamcong.Text = "Mã Chấm Công :";
            // 
            // lblmaphancong
            // 
            this.lblmaphancong.AutoSize = true;
            this.lblmaphancong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmaphancong.Location = new System.Drawing.Point(12, 77);
            this.lblmaphancong.Name = "lblmaphancong";
            this.lblmaphancong.Size = new System.Drawing.Size(155, 25);
            this.lblmaphancong.TabIndex = 1;
            this.lblmaphancong.Text = "Mã Phân Công :";
            // 
            // lblgiovao
            // 
            this.lblgiovao.AutoSize = true;
            this.lblgiovao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgiovao.Location = new System.Drawing.Point(30, 134);
            this.lblgiovao.Name = "lblgiovao";
            this.lblgiovao.Size = new System.Drawing.Size(90, 25);
            this.lblgiovao.TabIndex = 2;
            this.lblgiovao.Text = "Giờ vào :";
            // 
            // lblgiora
            // 
            this.lblgiora.AutoSize = true;
            this.lblgiora.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgiora.Location = new System.Drawing.Point(30, 175);
            this.lblgiora.Name = "lblgiora";
            this.lblgiora.Size = new System.Drawing.Size(75, 25);
            this.lblgiora.TabIndex = 3;
            this.lblgiora.Text = "Giờ ra :";
            // 
            // txtMaChamCong
            // 
            this.txtMaChamCong.Location = new System.Drawing.Point(180, 19);
            this.txtMaChamCong.Multiline = true;
            this.txtMaChamCong.Name = "txtMaChamCong";
            this.txtMaChamCong.Size = new System.Drawing.Size(131, 29);
            this.txtMaChamCong.TabIndex = 4;
            // 
            // cboMaPhanCa
            // 
            this.cboMaPhanCa.FormattingEnabled = true;
            this.cboMaPhanCa.Location = new System.Drawing.Point(180, 72);
            this.cboMaPhanCa.Name = "cboMaPhanCa";
            this.cboMaPhanCa.Size = new System.Drawing.Size(130, 24);
            this.cboMaPhanCa.TabIndex = 5;
            // 
            // dtpGioVao
            // 
            this.dtpGioVao.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpGioVao.Location = new System.Drawing.Point(185, 132);
            this.dtpGioVao.Name = "dtpGioVao";
            this.dtpGioVao.ShowUpDown = true;
            this.dtpGioVao.Size = new System.Drawing.Size(125, 22);
            this.dtpGioVao.TabIndex = 6;
            // 
            // dtpGioRa
            // 
            this.dtpGioRa.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpGioRa.Location = new System.Drawing.Point(188, 172);
            this.dtpGioRa.Name = "dtpGioRa";
            this.dtpGioRa.ShowUpDown = true;
            this.dtpGioRa.Size = new System.Drawing.Size(122, 22);
            this.dtpGioRa.TabIndex = 7;
            // 
            // dgvChamCong
            // 
            this.dgvChamCong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChamCong.Location = new System.Drawing.Point(12, 261);
            this.dgvChamCong.Name = "dgvChamCong";
            this.dgvChamCong.RowHeadersWidth = 51;
            this.dgvChamCong.RowTemplate.Height = 24;
            this.dgvChamCong.Size = new System.Drawing.Size(352, 182);
            this.dgvChamCong.TabIndex = 8;
            this.dgvChamCong.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChamCong_CellContentClick);
            // 
            // btnthem
            // 
            this.btnthem.Location = new System.Drawing.Point(45, 203);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(75, 23);
            this.btnthem.TabIndex = 9;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = true;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(172, 200);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 10;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(278, 200);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 11;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnNhap
            // 
            this.btnNhap.Location = new System.Drawing.Point(172, 232);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(75, 23);
            this.btnNhap.TabIndex = 12;
            this.btnNhap.Text = "Nhập";
            this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            // 
            // frmchamcong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 455);
            this.Controls.Add(this.btnNhap);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnthem);
            this.Controls.Add(this.dgvChamCong);
            this.Controls.Add(this.dtpGioRa);
            this.Controls.Add(this.dtpGioVao);
            this.Controls.Add(this.cboMaPhanCa);
            this.Controls.Add(this.txtMaChamCong);
            this.Controls.Add(this.lblgiora);
            this.Controls.Add(this.lblgiovao);
            this.Controls.Add(this.lblmaphancong);
            this.Controls.Add(this.lblmachamcong);
            this.Name = "frmchamcong";
            this.Text = "frmchamcong";
            ((System.ComponentModel.ISupportInitialize)(this.dgvChamCong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblmachamcong;
        private System.Windows.Forms.Label lblmaphancong;
        private System.Windows.Forms.Label lblgiovao;
        private System.Windows.Forms.Label lblgiora;
        private System.Windows.Forms.TextBox txtMaChamCong;
        private System.Windows.Forms.ComboBox cboMaPhanCa;
        private System.Windows.Forms.DateTimePicker dtpGioVao;
        private System.Windows.Forms.DateTimePicker dtpGioRa;
        private System.Windows.Forms.DataGridView dgvChamCong;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnNhap;
    }
}