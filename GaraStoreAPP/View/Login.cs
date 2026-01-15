using GaraStoreBUL.Implements;
using GaraStoreBUL.Interfaces;
using GaraStoreBUL.Security;
using GaraStoreDAL.DAO;
using GaraStoreDAL.DAO.Implements;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GaraStoreAPP.View
{
    public partial class Login : Form
    {
        private readonly AccountBUS _accountBUS;

        public Login()
        {
            InitializeComponent();

            // Khởi tạo Service
            var db = DbContextFactory.Create();
            var accountDao = new AccountDAO(db);
            _accountBUS = new AccountBUS(accountDao);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtTK.Text.Trim();
            var password = txtMK.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var acc = _accountBUS.Login(username, password);

            if (acc == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu",
                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lưu session
            AppSession.Set(
                acc.AName,
                acc.Role,
                acc.StaffId,
                acc.StaffName,
                acc.Position
            );

            // Mở MainForm (MDI)
            this.Hide();
            var main = new Main();
            main.Show();

        }
    }
}
