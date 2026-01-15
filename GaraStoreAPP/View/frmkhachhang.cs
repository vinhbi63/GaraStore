using GaraStoreBUL.Implements;
using GaraStoreBUL.Interfaces;
using GaraStoreDAL.DTO;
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
    public partial class frmkhachhang : Form
    {
        private readonly ICustomerBUS _customerBUS;

        private List<CustomerDto> _customers;
        private List<int> _deletedIds = new();

        private int _selectedCustomerId = 0;
        public frmkhachhang(ICustomerBUS customerBUS)
        {
            InitializeComponent();
            _customerBUS = customerBUS;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void frmkhachhang_Load(object sender, EventArgs e)
        {
            _customers = _customerBUS.LoadAll();

            dgvKhachhang.AutoGenerateColumns = true;
            dgvKhachhang.DataSource = _customers
                .OrderBy(c => c.CustomerId)
                .ToList();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string kw = (txtTimkiem.Text ?? "").Trim().ToLower();

            var result = _customers.Where(c =>
                string.IsNullOrWhiteSpace(kw) ||
                (c.FullName ?? "").ToLower().Contains(kw)
            )
            .OrderBy(c => c.CustomerId)
            .ToList();

            dgvKhachhang.DataSource = null;
            dgvKhachhang.DataSource = result;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var c = new CustomerDto
            {
                CustomerId = 0,
                FullName = txtHoten.Text.Trim(),
                Phone = txtSdt.Text.Trim(),
                Address = txtDiachi.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            _customers.Add(c);

            dgvKhachhang.DataSource = null;
            dgvKhachhang.DataSource = _customers;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKhachhang.CurrentRow == null) return;

            var c = dgvKhachhang.CurrentRow.DataBoundItem as CustomerDto;
            if (c == null) return;

            c.FullName = txtHoten.Text.Trim();
            c.Phone = txtSdt.Text.Trim();
            c.Address = txtDiachi.Text.Trim();
            c.Email = txtEmail.Text.Trim();

            dgvKhachhang.Refresh();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhachhang.CurrentRow == null)
            {
                MessageBox.Show("Chọn khách hàng cần xóa");
                return;
            }

            var c = dgvKhachhang.CurrentRow.DataBoundItem as CustomerDto;
            if (c == null) return;

            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa khách hàng này?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (confirm != DialogResult.Yes)
                return;

            // 🔥 ĐOẠN CODE BẠN HỎI ĐẶT Ở ĐÂY
            bool ok = _customerBUS.Delete(c.CustomerId);

            if (!ok)
            {
                MessageBox.Show("Khách hàng đang có xe, không thể xóa.");
                return;
            }

            MessageBox.Show("Xóa khách hàng thành công");

            // Reload lại danh sách
            _customers = _customerBUS.LoadAll();
            dgvKhachhang.DataSource = null;
            dgvKhachhang.DataSource = _customers;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            _customerBUS.Commit(_customers, _deletedIds);

            MessageBox.Show("Đã lưu xuống database.");

            _customers = _customerBUS.LoadAll();
            _deletedIds.Clear();

            dgvKhachhang.DataSource = null;
            dgvKhachhang.DataSource = _customers
                .OrderBy(c => c.CustomerId)
                .ToList();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var ok = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo);
            if (ok == DialogResult.Yes)
                this.Close();
        }

        private void dgvKhachhang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var c = dgvKhachhang.Rows[e.RowIndex].DataBoundItem as CustomerDto;
            if (c == null) return;

            _selectedCustomerId = c.CustomerId;

            txtHoten.Text = c.FullName;
            txtSdt.Text = c.Phone;
            txtDiachi.Text = c.Address;
            txtEmail.Text = c.Email;

        }
    }
}
