namespace GaraStoreAPP.View
{
    partial class frmRepairOrderList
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
            label2 = new Label();
            txtSdt = new TextBox();
            btnTim = new Button();
            btnThoat = new Button();
            dgvPhieu = new DataGridView();
            btnXemChiTiet = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(270, 97);
            label1.Name = "label1";
            label1.Size = new Size(262, 25);
            label1.TabIndex = 0;
            label1.Text = "DANH SÁCH PHIẾU SỬA CHỮA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 180);
            label2.Name = "label2";
            label2.Size = new Size(150, 25);
            label2.TabIndex = 1;
            label2.Text = "SĐT Khách hàng: ";
            // 
            // txtSdt
            // 
            txtSdt.Location = new Point(215, 177);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(197, 31);
            txtSdt.TabIndex = 2;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(440, 175);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(112, 34);
            btnTim.TabIndex = 3;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(558, 175);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 34);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // dgvPhieu
            // 
            dgvPhieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieu.Location = new Point(51, 290);
            dgvPhieu.Name = "dgvPhieu";
            dgvPhieu.RowHeadersWidth = 62;
            dgvPhieu.Size = new Size(890, 426);
            dgvPhieu.TabIndex = 5;
            dgvPhieu.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.Location = new Point(686, 174);
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.Size = new Size(112, 34);
            btnXemChiTiet.TabIndex = 6;
            btnXemChiTiet.Text = "Chi tiết";
            btnXemChiTiet.UseVisualStyleBackColor = true;
            btnXemChiTiet.Click += btnXemChiTiet_Click;
            // 
            // frmRepairOrderList
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 847);
            Controls.Add(btnXemChiTiet);
            Controls.Add(dgvPhieu);
            Controls.Add(btnThoat);
            Controls.Add(btnTim);
            Controls.Add(txtSdt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmRepairOrderList";
            Text = "frmRepairOrderList";
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtSdt;
        private Button btnTim;
        private Button btnThoat;
        private DataGridView dgvPhieu;
        private Button btnXemChiTiet;
    }
}