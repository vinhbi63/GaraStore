namespace GaraStoreAPP.View
{
    partial class frmkhachhang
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
            txtSdt = new TextBox();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label8 = new Label();
            btnLuu = new Button();
            label1 = new Label();
            btnThoat = new Button();
            txtEmail = new TextBox();
            txtDiachi = new TextBox();
            txtHoten = new TextBox();
            txtTimkiem = new TextBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnTim = new Button();
            btnThem = new Button();
            dgvKhachhang = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKhachhang).BeginInit();
            SuspendLayout();
            // 
            // txtSdt
            // 
            txtSdt.Location = new Point(556, 443);
            txtSdt.Margin = new Padding(2);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(269, 31);
            txtSdt.TabIndex = 36;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(428, 560);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(58, 25);
            label6.TabIndex = 35;
            label6.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(428, 443);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(121, 25);
            label4.TabIndex = 34;
            label4.Text = "Số điện thoại:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 560);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(74, 25);
            label3.TabIndex = 33;
            label3.Text = "Địa chỉ: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(47, 443);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(70, 25);
            label8.TabIndex = 32;
            label8.Text = "Họ tên:";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(888, 605);
            btnLuu.Margin = new Padding(2);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(115, 36);
            btnLuu.TabIndex = 31;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 79);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(93, 25);
            label1.TabIndex = 30;
            label1.Text = "Tìm kiếm :";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(755, 73);
            btnThoat.Margin = new Padding(2);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(115, 36);
            btnThoat.TabIndex = 29;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(512, 560);
            txtEmail.Margin = new Padding(2);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(269, 31);
            txtEmail.TabIndex = 28;
            // 
            // txtDiachi
            // 
            txtDiachi.Location = new Point(134, 560);
            txtDiachi.Margin = new Padding(2);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(247, 31);
            txtDiachi.TabIndex = 27;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(132, 443);
            txtHoten.Margin = new Padding(2);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(249, 31);
            txtHoten.TabIndex = 26;
            // 
            // txtTimkiem
            // 
            txtTimkiem.Location = new Point(168, 77);
            txtTimkiem.Margin = new Padding(2);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.Size = new Size(382, 31);
            txtTimkiem.TabIndex = 25;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(888, 549);
            btnXoa.Margin = new Padding(2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 36);
            btnXoa.TabIndex = 23;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(888, 487);
            btnSua.Margin = new Padding(2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(115, 36);
            btnSua.TabIndex = 22;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(625, 73);
            btnTim.Margin = new Padding(2);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(115, 36);
            btnTim.TabIndex = 21;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(888, 432);
            btnThem.Margin = new Padding(2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(115, 36);
            btnThem.TabIndex = 20;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // dgvKhachhang
            // 
            dgvKhachhang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachhang.Location = new Point(74, 120);
            dgvKhachhang.Margin = new Padding(2);
            dgvKhachhang.Name = "dgvKhachhang";
            dgvKhachhang.RowHeadersWidth = 82;
            dgvKhachhang.Size = new Size(968, 279);
            dgvKhachhang.TabIndex = 37;
            dgvKhachhang.CellClick += dgvKhachhang_CellClick;
            // 
            // frmkhachhang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1089, 668);
            Controls.Add(dgvKhachhang);
            Controls.Add(txtSdt);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label8);
            Controls.Add(btnLuu);
            Controls.Add(label1);
            Controls.Add(btnThoat);
            Controls.Add(txtEmail);
            Controls.Add(txtDiachi);
            Controls.Add(txtHoten);
            Controls.Add(txtTimkiem);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnTim);
            Controls.Add(btnThem);
            Margin = new Padding(2);
            Name = "frmkhachhang";
            Text = "frmkhachhang";
            Load += frmkhachhang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhachhang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtSdt;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label8;
        private Button btnLuu;
        private Label label1;
        private Button btnThoat;
        private TextBox txtEmail;
        private TextBox txtDiachi;
        private TextBox txtHoten;
        private TextBox txtTimkiem;
        private Button btnXoa;
        private Button btnSua;
        private Button btnTim;
        private Button btnThem;
        private DataGridView dgvKhachhang;
    }
}