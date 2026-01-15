namespace GaraStoreAPP.View
{
    partial class frmPhuTung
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtMoTa = new TextBox();
            txtSoLuong = new TextBox();
            txtDonGia = new TextBox();
            btnThoat = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtTenPhuTung = new TextBox();
            label2 = new Label();
            btnTim = new Button();
            groupBox3 = new GroupBox();
            dgvPhuTung = new DataGridView();
            label6 = new Label();
            txtTimKiem = new TextBox();
            groupBox2 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhuTung).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(633, 75);
            label1.Name = "label1";
            label1.Size = new Size(172, 25);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÍ PHỤ TÙNG";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(txtSoLuong);
            groupBox1.Controls.Add(txtDonGia);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenPhuTung);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(83, 194);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(576, 414);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phụ tùng";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(161, 150);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(385, 31);
            txtMoTa.TabIndex = 14;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(161, 113);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(150, 31);
            txtSoLuong.TabIndex = 13;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(161, 76);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(150, 31);
            txtDonGia.TabIndex = 12;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(267, 338);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 34);
            btnThoat.TabIndex = 11;
            btnThoat.Text = "THOÁT";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(114, 338);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 34);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "LƯU";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(339, 246);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "XÓA";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(199, 246);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 8;
            btnSua.Text = "SỬA";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(61, 246);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 7;
            btnThem.Text = "THÊM";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(87, 149);
            label5.Name = "label5";
            label5.Size = new Size(68, 25);
            label5.TabIndex = 6;
            label5.Text = "Mô tả: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 113);
            label4.Name = "label4";
            label4.Size = new Size(94, 25);
            label4.TabIndex = 5;
            label4.Text = "Số lượng: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 79);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 4;
            label3.Text = "Đơn giá: ";
            // 
            // txtTenPhuTung
            // 
            txtTenPhuTung.Location = new Point(161, 39);
            txtTenPhuTung.Name = "txtTenPhuTung";
            txtTenPhuTung.Size = new Size(150, 31);
            txtTenPhuTung.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 42);
            label2.Name = "label2";
            label2.Size = new Size(125, 25);
            label2.TabIndex = 2;
            label2.Text = "Tên phụ tùng: ";
            // 
            // btnTim
            // 
            btnTim.Location = new Point(187, 104);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(112, 34);
            btnTim.TabIndex = 15;
            btnTim.Text = "TÌM";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvPhuTung);
            groupBox3.Location = new Point(83, 643);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(972, 364);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách phụ tùng";
            // 
            // dgvPhuTung
            // 
            dgvPhuTung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhuTung.Location = new Point(65, 46);
            dgvPhuTung.Name = "dgvPhuTung";
            dgvPhuTung.RowHeadersWidth = 62;
            dgvPhuTung.Size = new Size(851, 291);
            dgvPhuTung.TabIndex = 0;
            dgvPhuTung.CellClick += dgvPhuTung_CellClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 45);
            label6.Name = "label6";
            label6.Size = new Size(125, 25);
            label6.TabIndex = 15;
            label6.Text = "Tên phụ tùng: ";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(172, 45);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(150, 31);
            txtTimKiem.TabIndex = 15;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(txtTimKiem);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(833, 194);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(454, 181);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tìm kiếm";
            // 
            // frmPhuTung
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1430, 1118);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "frmPhuTung";
            Text = "frmPhuTung";
            Load += frmPhuTung_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhuTung).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label3;
        private TextBox txtTenPhuTung;
        private Label label2;
        private TextBox txtMoTa;
        private TextBox txtSoLuong;
        private TextBox txtDonGia;
        private Button btnThoat;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label5;
        private Label label4;
        private Button btnTim;
        private GroupBox groupBox3;
        private DataGridView dgvPhuTung;
        private Label label6;
        private TextBox txtTimKiem;
        private GroupBox groupBox2;
    }
}