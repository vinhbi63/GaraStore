namespace GaraStoreAPP.View
{
    partial class frmxe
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
            btnThem = new Button();
            btnTim = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvXe = new DataGridView();
            txtTimkiem = new TextBox();
            txtBienso = new TextBox();
            txtHangxe = new TextBox();
            txtModel = new TextBox();
            btnThoat = new Button();
            label1 = new Label();
            btnLuu = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            txtNamsx = new TextBox();
            cboKhachhang = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvXe).BeginInit();
            SuspendLayout();
            // 
            // btnThem
            // 
            btnThem.Location = new Point(1241, 610);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 46);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(871, 67);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(150, 46);
            btnTim.TabIndex = 1;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(1241, 680);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 46);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1241, 760);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 46);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // dgvXe
            // 
            dgvXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXe.Location = new Point(111, 124);
            dgvXe.Name = "dgvXe";
            dgvXe.RowHeadersWidth = 82;
            dgvXe.Size = new Size(1359, 300);
            dgvXe.TabIndex = 4;
            dgvXe.CellClick += dgvXe_CellClick;
            // 
            // txtTimkiem
            // 
            txtTimkiem.Location = new Point(277, 67);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.Size = new Size(495, 39);
            txtTimkiem.TabIndex = 5;
            // 
            // txtBienso
            // 
            txtBienso.Location = new Point(257, 624);
            txtBienso.Name = "txtBienso";
            txtBienso.Size = new Size(323, 39);
            txtBienso.TabIndex = 6;
            // 
            // txtHangxe
            // 
            txtHangxe.Location = new Point(260, 774);
            txtHangxe.Name = "txtHangxe";
            txtHangxe.Size = new Size(320, 39);
            txtHangxe.TabIndex = 7;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(752, 774);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(349, 39);
            txtModel.TabIndex = 8;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(1320, 60);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(150, 46);
            btnThoat.TabIndex = 9;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(138, 70);
            label1.Name = "label1";
            label1.Size = new Size(125, 32);
            label1.TabIndex = 10;
            label1.Text = "Tìm kiếm :";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(1241, 832);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(150, 46);
            btnLuu.TabIndex = 11;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(147, 624);
            label2.Name = "label2";
            label2.Size = new Size(104, 32);
            label2.TabIndex = 12;
            label2.Text = "Biển số: ";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(147, 774);
            label3.Name = "label3";
            label3.Size = new Size(107, 32);
            label3.TabIndex = 13;
            label3.Text = "Hãng xe:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(642, 624);
            label4.Name = "label4";
            label4.Size = new Size(104, 32);
            label4.TabIndex = 14;
            label4.Text = "Năm SX:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(642, 774);
            label6.Name = "label6";
            label6.Size = new Size(88, 32);
            label6.TabIndex = 16;
            label6.Text = "Model:";
            // 
            // txtNamsx
            // 
            txtNamsx.Location = new Point(752, 624);
            txtNamsx.Name = "txtNamsx";
            txtNamsx.Size = new Size(349, 39);
            txtNamsx.TabIndex = 17;
            // 
            // cboKhachhang
            // 
            cboKhachhang.FormattingEnabled = true;
            cboKhachhang.Location = new Point(296, 503);
            cboKhachhang.Name = "cboKhachhang";
            cboKhachhang.Size = new Size(284, 40);
            cboKhachhang.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(147, 503);
            label5.Name = "label5";
            label5.Size = new Size(152, 32);
            label5.TabIndex = 19;
            label5.Text = "Khách hàng: ";
            label5.Click += label5_Click;
            // 
            // frmxe
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1514, 993);
            Controls.Add(label5);
            Controls.Add(cboKhachhang);
            Controls.Add(txtNamsx);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnLuu);
            Controls.Add(label1);
            Controls.Add(btnThoat);
            Controls.Add(txtModel);
            Controls.Add(txtHangxe);
            Controls.Add(txtBienso);
            Controls.Add(txtTimkiem);
            Controls.Add(dgvXe);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnTim);
            Controls.Add(btnThem);
            Name = "frmxe";
            Text = "frmxe";
            Load += frmxe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvXe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnThem;
        private Button btnTim;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvXe;
        private TextBox txtTimkiem;
        private TextBox txtBienso;
        private TextBox txtHangxe;
        private TextBox txtModel;
        private Button btnThoat;
        private Label label1;
        private Button btnLuu;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private TextBox txtNamsx;
        private ComboBox cboKhachhang;
        private Label label5;
    }
}