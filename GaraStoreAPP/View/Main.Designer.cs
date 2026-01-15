namespace GaraStoreAPP
{
    partial class Main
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
            components = new System.ComponentModel.Container();
            menuStrip = new MenuStrip();
            mnuXe = new ToolStripMenuItem();
            kháchHàngToolStripMenuItem = new ToolStripMenuItem();
            mnuPhieuSuaChua = new ToolStripMenuItem();
            mnuPhuTung = new ToolStripMenuItem();
            mnuDanhSachPhieu = new ToolStripMenuItem();
            toolTip = new ToolTip(components);
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(32, 32);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuXe, kháchHàngToolStripMenuItem, mnuPhieuSuaChua, mnuPhuTung, mnuDanhSachPhieu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(10, 4, 0, 4);
            menuStrip.Size = new Size(1053, 37);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "MenuStrip";
            // 
            // mnuXe
            // 
            mnuXe.Name = "mnuXe";
            mnuXe.Size = new Size(48, 29);
            mnuXe.Text = "Xe";
            mnuXe.Click += mnuXe_Click;
            // 
            // kháchHàngToolStripMenuItem
            // 
            kháchHàngToolStripMenuItem.Name = "kháchHàngToolStripMenuItem";
            kháchHàngToolStripMenuItem.Size = new Size(120, 29);
            kháchHàngToolStripMenuItem.Text = "Khách hàng";
            kháchHàngToolStripMenuItem.Click += mnuKhachhang_Click;
            // 
            // mnuPhieuSuaChua
            // 
            mnuPhieuSuaChua.Name = "mnuPhieuSuaChua";
            mnuPhieuSuaChua.Size = new Size(147, 29);
            mnuPhieuSuaChua.Text = "Phiếu sửa chữa";
            mnuPhieuSuaChua.Click += mnuPhieuSuaChua_Click;
            // 
            // mnuPhuTung
            // 
            mnuPhuTung.Name = "mnuPhuTung";
            mnuPhuTung.Size = new Size(100, 29);
            mnuPhuTung.Text = "Phụ tùng";
            mnuPhuTung.Click += mnuPhuTung_Click;
            // 
            // mnuDanhSachPhieu
            // 
            mnuDanhSachPhieu.Name = "mnuDanhSachPhieu";
            mnuDanhSachPhieu.Size = new Size(158, 29);
            mnuDanhSachPhieu.Text = "Danh sách Phiếu";
            mnuDanhSachPhieu.Click += mnuDanhSachPhieu_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 871);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(5);
            Name = "Main";
            Text = "Main";
            Load += Main_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolTip toolTip;
        private ToolStripMenuItem mnuXe;
        private ToolStripMenuItem kháchHàngToolStripMenuItem;
        private ToolStripMenuItem mnuPhuTung;
        private ToolStripMenuItem mnuPhieuSuaChua;
        private ToolStripMenuItem mnuDanhSachPhieu;
    }
}



