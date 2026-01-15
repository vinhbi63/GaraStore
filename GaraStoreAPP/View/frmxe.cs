using GaraStoreBUL.Implements;
using GaraStoreBUL.Interfaces;
using GaraStoreDAL.DAO.Implements;
using GaraStoreDAL.DTO;
using GaraStoreDAL.Entities;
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
    public partial class frmxe : Form
    {
        private readonly ICarBUS _carBUS;
        private ICustomerBUS _customerBUS;

        private List<CarDto> _cars;
        private List<int> _deletedIds = new();

        private int _selectedCarId = 0;
        public frmxe(CarBUS carBUS)
        {
            InitializeComponent();
            _carBUS = carBUS;
        }

        public frmxe(CustomerBUS customerBUS)
        {
            _customerBUS = customerBUS;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string kw = (txtTimkiem.Text ?? "").Trim().ToLower();

            var result = _cars.Where(c =>
                string.IsNullOrWhiteSpace(kw) ||
                (c.Model ?? "").ToLower().Contains(kw)
            )
            .OrderBy(c => c.CarId)
            .ToList();

            dgvXe.DataSource = null;
            dgvXe.DataSource = result;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var ok = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (ok == DialogResult.Yes)
                this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboKhachhang.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng");
                return;
            }

            var customer = cboKhachhang.SelectedItem as CustomerDto;
            if (customer == null) return;

            var car = new CarDto
            {
                CarId = 0,
                LicensePlate = txtBienso.Text.Trim(),
                Brand = txtHangxe.Text.Trim(),
                Model = txtModel.Text.Trim(),
                Year = int.Parse(txtNamsx.Text),
                CustomerId = customer.CustomerId,
                CustomerName = customer.FullName
            };

            _cars.Add(car);

            dgvXe.DataSource = null;
            dgvXe.DataSource = _cars;
        }
        private void ClearInput()
        {
            txtBienso.Clear();
            txtHangxe.Clear();
            txtModel.Clear();
            txtNamsx.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvXe.CurrentRow == null) return;

            var c = dgvXe.CurrentRow.DataBoundItem as CarDto;
            if (c == null) return;

            c.LicensePlate = txtBienso.Text.Trim();
            c.Brand = txtHangxe.Text.Trim();
            c.Model = txtModel.Text.Trim();
            c.Year = int.Parse(txtNamsx.Text);

            dgvXe.Refresh();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvXe.CurrentRow == null) return;

            var c = dgvXe.CurrentRow.DataBoundItem as CarDto;
            if (c == null) return;

            var confirm = MessageBox.Show("Xóa xe này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            // ===== XE ĐÃ LƯU DB =====
            if (c.CarId > 0)
            {
                bool ok = _carBUS.Delete(c.CarId);
                if (!ok)
                {
                    MessageBox.Show("Xe đã có phiếu sửa chữa, không thể xóa.");
                    return;
                }
            }

            // ===== XÓA KHỎI DANH SÁCH HIỂN THỊ =====
            _cars.Remove(c);

            dgvXe.DataSource = null;
            dgvXe.DataSource = _cars;

            MessageBox.Show("Xóa xe thành công");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            _carBUS.Commit(_cars, _deletedIds);

            MessageBox.Show("Đã lưu xuống database.");

            _cars = _carBUS.LoadAll();
            _deletedIds.Clear();

            dgvXe.DataSource = null;
            dgvXe.DataSource = _cars
                .OrderBy(c => c.CarId)
                .ToList();
        }

        private void frmxe_Load(object sender, EventArgs e)
        {
            _cars = _carBUS.LoadAll();

            _customerBUS = new CustomerBUS(new CustomerDAO(DbContextFactory.Create()));

            var customers = _customerBUS.LoadAll();
            cboKhachhang.DataSource = customers;
            cboKhachhang.DisplayMember = "FullName";
            cboKhachhang.ValueMember = "CustomerId";
            cboKhachhang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboKhachhang.AutoCompleteSource = AutoCompleteSource.ListItems;

            dgvXe.AutoGenerateColumns = true;
            dgvXe.DataSource = _cars
                .OrderBy(c => c.CarId)
                .ToList();
        }

        private void dgvXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var c = dgvXe.Rows[e.RowIndex].DataBoundItem as CarDto;
            if (c == null) return;

            _selectedCarId = c.CarId;

            txtBienso.Text = c.LicensePlate;
            txtHangxe.Text = c.Brand;
            txtModel.Text = c.Model;
            txtNamsx.Text = c.Year.ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
