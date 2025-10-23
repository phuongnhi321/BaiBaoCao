namespace QuanLyBanHang
{
    partial class frmDonHang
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.grbTTCTDH = new System.Windows.Forms.GroupBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.btnCT = new System.Windows.Forms.Button();
            this.btnTao = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.txtnv = new System.Windows.Forms.TextBox();
            this.txtkh = new System.Windows.Forms.TextBox();
            this.txtdh = new System.Windows.Forms.TextBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblNgayLap = new System.Windows.Forms.Label();
            this.lblMaDH = new System.Windows.Forms.Label();
            this.lblDonHang = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.lblDSDon = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.grbTTCTDH.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // grbTTCTDH
            // 
            this.grbTTCTDH.Controls.Add(this.dateTimePicker1);
            this.grbTTCTDH.Controls.Add(this.btnCT);
            this.grbTTCTDH.Controls.Add(this.btnTao);
            this.grbTTCTDH.Controls.Add(this.btnXoa);
            this.grbTTCTDH.Controls.Add(this.btnSua);
            this.grbTTCTDH.Controls.Add(this.btnThem);
            this.grbTTCTDH.Controls.Add(this.txtnv);
            this.grbTTCTDH.Controls.Add(this.txtkh);
            this.grbTTCTDH.Controls.Add(this.txtdh);
            this.grbTTCTDH.Controls.Add(this.lblNhanVien);
            this.grbTTCTDH.Controls.Add(this.lblKhachHang);
            this.grbTTCTDH.Controls.Add(this.lblNgayLap);
            this.grbTTCTDH.Controls.Add(this.lblMaDH);
            this.grbTTCTDH.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbTTCTDH.Location = new System.Drawing.Point(45, 125);
            this.grbTTCTDH.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.grbTTCTDH.Name = "grbTTCTDH";
            this.grbTTCTDH.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.grbTTCTDH.Size = new System.Drawing.Size(1216, 335);
            this.grbTTCTDH.TabIndex = 0;
            this.grbTTCTDH.TabStop = false;
            this.grbTTCTDH.Text = "Chi Tiết Đơn Hàng";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(228, 143);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(195, 37);
            this.dateTimePicker1.TabIndex = 5;
            // 
            // btnCT
            // 
            this.btnCT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnCT.Location = new System.Drawing.Point(891, 249);
            this.btnCT.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnCT.Name = "btnCT";
            this.btnCT.Size = new System.Drawing.Size(248, 48);
            this.btnCT.TabIndex = 4;
            this.btnCT.Text = "Chi Tiết Đơn Hàng";
            this.btnCT.UseVisualStyleBackColor = false;
            // 
            // btnTao
            // 
            this.btnTao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnTao.Location = new System.Drawing.Point(605, 249);
            this.btnTao.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnTao.Name = "btnTao";
            this.btnTao.Size = new System.Drawing.Size(232, 48);
            this.btnTao.TabIndex = 4;
            this.btnTao.Text = "Tạo Đơn Mới";
            this.btnTao.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnXoa.Location = new System.Drawing.Point(392, 253);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(108, 40);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSua.Location = new System.Drawing.Point(218, 253);
            this.btnSua.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(108, 40);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnThem.Location = new System.Drawing.Point(46, 253);
            this.btnThem.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(108, 40);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            // 
            // txtnv
            // 
            this.txtnv.Location = new System.Drawing.Point(908, 149);
            this.txtnv.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtnv.Name = "txtnv";
            this.txtnv.Size = new System.Drawing.Size(186, 37);
            this.txtnv.TabIndex = 3;
            // 
            // txtkh
            // 
            this.txtkh.Location = new System.Drawing.Point(908, 78);
            this.txtkh.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtkh.Name = "txtkh";
            this.txtkh.Size = new System.Drawing.Size(186, 37);
            this.txtkh.TabIndex = 3;
            // 
            // txtdh
            // 
            this.txtdh.Location = new System.Drawing.Point(235, 67);
            this.txtdh.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtdh.Name = "txtdh";
            this.txtdh.Size = new System.Drawing.Size(186, 37);
            this.txtdh.TabIndex = 3;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Location = new System.Drawing.Point(712, 157);
            this.lblNhanVien.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(125, 29);
            this.lblNhanVien.TabIndex = 2;
            this.lblNhanVien.Text = "Nhân Viên";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(712, 86);
            this.lblKhachHang.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(145, 29);
            this.lblKhachHang.TabIndex = 1;
            this.lblKhachHang.Text = "Khách Hàng";
            // 
            // lblNgayLap
            // 
            this.lblNgayLap.AutoSize = true;
            this.lblNgayLap.Location = new System.Drawing.Point(55, 147);
            this.lblNgayLap.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNgayLap.Name = "lblNgayLap";
            this.lblNgayLap.Size = new System.Drawing.Size(116, 29);
            this.lblNgayLap.TabIndex = 0;
            this.lblNgayLap.Text = "Ngày Lập";
            // 
            // lblMaDH
            // 
            this.lblMaDH.AutoSize = true;
            this.lblMaDH.Location = new System.Drawing.Point(55, 70);
            this.lblMaDH.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaDH.Name = "lblMaDH";
            this.lblMaDH.Size = new System.Drawing.Size(164, 29);
            this.lblMaDH.TabIndex = 0;
            this.lblMaDH.Text = "Mã Đơn Hàng";
            // 
            // lblDonHang
            // 
            this.lblDonHang.AutoSize = true;
            this.lblDonHang.Font = new System.Drawing.Font("Times New Roman", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonHang.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblDonHang.Location = new System.Drawing.Point(457, 32);
            this.lblDonHang.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDonHang.Name = "lblDonHang";
            this.lblDonHang.Size = new System.Drawing.Size(321, 32);
            this.lblDonHang.TabIndex = 1;
            this.lblDonHang.Text = "THÔNG TIN ĐƠN HÀNG";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // lblDSDon
            // 
            this.lblDSDon.AutoSize = true;
            this.lblDSDon.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDSDon.Location = new System.Drawing.Point(57, 498);
            this.lblDSDon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDSDon.Name = "lblDSDon";
            this.lblDSDon.Size = new System.Drawing.Size(277, 32);
            this.lblDSDon.TabIndex = 3;
            this.lblDSDon.Text = "Danh Sách Đơn Hàng";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(62, 559);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1209, 273);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // frmDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1351, 845);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblDSDon);
            this.Controls.Add(this.lblDonHang);
            this.Controls.Add(this.grbTTCTDH);
            this.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "frmDonHang";
            this.Text = "Đơn Hàng";
            this.Load += new System.EventHandler(this.frmDonHang_Load);
            this.grbTTCTDH.ResumeLayout(false);
            this.grbTTCTDH.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox grbTTCTDH;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.Label lblMaDH;
        private System.Windows.Forms.Label lblDonHang;
        private System.Windows.Forms.TextBox txtnv;
        private System.Windows.Forms.TextBox txtkh;
        private System.Windows.Forms.TextBox txtdh;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button btnCT;
        private System.Windows.Forms.Button btnTao;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblDSDon;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}