using GaraStoreBUL.Implements;
using GaraStoreBUL.Interfaces;
using GaraStoreDAL.DAO.Implements;
using GaraStoreDAL.DAO.Interfaces;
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
using static Org.BouncyCastle.Pqc.Crypto.Utilities.PqcOtherInfoGenerator;


namespace GaraStoreAPP.View
{
    public partial class frmRepairOrder : Form
    {
        private readonly RepairOrderBUS _repairOrderBUS;
        private readonly RepairCustomerBUS _repairCustomerBUS;
        private readonly ICarBUS _carBUS;
        private readonly IPartBUS _partBUS;
        private int _currentCustomerId = 0;   // 0 = chưa tồn tại
        private bool _isNewCustomer = false;
        private List<PartDto> _parts;


        private List<RepairOrderDetailDto> _details = new();
        public frmRepairOrder(RepairOrderBUS repairOrderBUS,
            RepairCustomerBUS repairCustomerBUS,
            ICarBUS carBUS,
            IPartBUS partBUS)
        {
            InitializeComponent();
            _repairOrderBUS = repairOrderBUS;
            _repairCustomerBUS = repairCustomerBUS;
            _carBUS = carBUS;
            _partBUS = partBUS;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void frmRepairOrder_Load(object sender, EventArgs e)
        {
            // ================= XE =================
            cboXe.DataSource = _carBUS.LoadAll();
            cboXe.DisplayMember = "LicensePlate";
            cboXe.ValueMember = "CarId";
            cboXe.SelectedIndex = -1;

            // ================= PHỤ TÙNG =================
            _parts = _partBUS.LoadAll();

            cboPhuTung.DataSource = _parts;
            cboPhuTung.DisplayMember = "PartName";
            cboPhuTung.ValueMember = "PartId";
            cboPhuTung.SelectedIndex = -1;

            txtDonGia.Clear();

            // ================= SỐ LƯỢNG =================
            nudSoLuong.Minimum = 1;
            nudSoLuong.Value = 1;

            // ================= DGV CHI TIẾT =================
            dgvChiTiet.AutoGenerateColumns = true;
            dgvChiTiet.DataSource = _details;
        }

        private void btnTimKH_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Nhập số điện thoại");
                return;
            }

            var customer = _repairCustomerBUS.FindByPhone(phone);

            if (customer != null)
            {

                _currentCustomerId = customer.CustomerId;

                txtTenKH.Text = customer.FullName;
                txtDiaChi.Text = customer.Address;
                txtEmail.Text = customer.Email;


                txtTenKH.ReadOnly = true;
                txtDiaChi.ReadOnly = true;
                txtEmail.ReadOnly = true;


                var cars = _carBUS.LoadByCustomer(customer.CustomerId);

                cboXe.DataSource = cars;
                cboXe.DisplayMember = "LicensePlate";
                cboXe.ValueMember = "CarId";
            }
            else
            {

                _currentCustomerId = 0;

                MessageBox.Show("Khách hàng chưa tồn tại. Vui lòng nhập thông tin.");

                txtTenKH.Clear();
                txtDiaChi.Clear();
                txtEmail.Clear();

                txtTenKH.ReadOnly = false;
                txtDiaChi.ReadOnly = false;
                txtEmail.ReadOnly = false;


                cboXe.DataSource = null;
            }
        }
        private void cboPhuTung_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhuTung.SelectedValue == null) return;

            int partId;
            if (!int.TryParse(cboPhuTung.SelectedValue.ToString(), out partId))
                return;

            var part = _parts.FirstOrDefault(x => x.PartId == partId);
            if (part == null) return;

            txtDonGia.Text = part.UnitPrice.ToString("N0");
            txtDonGia.Text = part.UnitPrice.ToString("N0");
        }

        private void btnThemCT_Click(object sender, EventArgs e)
        {
            if (cboPhuTung.SelectedItem is not PartDto p) return;

            int qty = (int)nudSoLuong.Value;

            var exist = _details.FirstOrDefault(x => x.PartId == p.PartId);
            if (exist != null)
            {
                exist.Quantity += qty;
            }
            else
            {
                _details.Add(new RepairOrderDetailDto
                {
                    PartId = p.PartId,
                    Quantity = qty,
                    UnitPrice = p.UnitPrice
                });
            }

            dgvChiTiet.Refresh();
            TinhTongTien();
        }
        private void TinhTongTien()
        {
            decimal tong = _details.Sum(d => d.Quantity * d.UnitPrice);

            if (decimal.TryParse(txtTienCong.Text, out decimal cong))
                tong += cong;

            txtTongTien.Text = tong.ToString("N0");
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            // =============================
            // 0️⃣ VALIDATE TIỀN CÔNG
            // =============================
            if (!decimal.TryParse(txtTienCong.Text, out decimal cong))
            {
                MessageBox.Show("Tiền công không hợp lệ");
                return;
            }

            int customerId = _currentCustomerId;

            // 🔴 QUAN TRỌNG: xác định trạng thái NGAY TỪ ĐẦU
            _isNewCustomer = customerId == 0;

            // =============================
            // 1️⃣ KIỂM TRA KH THEO SĐT
            // =============================
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Nhập số điện thoại");
                return;
            }

            var existed = _repairCustomerBUS.FindByPhone(txtPhone.Text.Trim());
            if (existed != null)
            {
                // ---- KH CŨ ----
                customerId = existed.CustomerId;
                _isNewCustomer = false;
            }
            else
            {
                // ---- KH MỚI ----
                _isNewCustomer = true;
            }

            // =============================
            // 2️⃣ VALIDATE & XỬ LÝ XE
            // =============================
            int carId = 0;

            if (_isNewCustomer)
            {
                // ---- XE MỚI ----
                if (string.IsNullOrWhiteSpace(txtBienSoMoi.Text))
                {
                    MessageBox.Show("Vui lòng nhập biển số xe");
                    return;
                }

                if (!int.TryParse(txtNamSXMoi.Text, out int year))
                {
                    MessageBox.Show("Năm sản xuất không hợp lệ");
                    return;
                }
            }
            else
            {
                // ---- XE CŨ ----
                if (cboXe.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn xe");
                    return;
                }

                carId = (int)cboXe.SelectedValue;
            }

            // =============================
            // 3️⃣ TẠO KH MỚI (NẾU CẦN)
            // =============================
            if (_isNewCustomer)
            {
                if (string.IsNullOrWhiteSpace(txtTenKH.Text))
                {
                    MessageBox.Show("Nhập tên khách hàng");
                    return;
                }

                var newCustomer = new CustomerDto
                {
                    FullName = txtTenKH.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Address = txtDiaChi.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                customerId = _repairCustomerBUS.CreateCustomer(newCustomer);
            }

            // =============================
            // 4️⃣ TẠO XE MỚI (NẾU CẦN)
            // =============================
            if (_isNewCustomer)
            {
                var newCar = new CarDto
                {
                    LicensePlate = txtBienSoMoi.Text.Trim(),
                    Brand = txtHangXeMoi.Text.Trim(),
                    Model = txtModelMoi.Text.Trim(),
                    Year = int.Parse(txtNamSXMoi.Text),
                    CustomerId = customerId
                };

                carId = _carBUS.CreateCar(newCar);
            }

            // =============================
            // 5️⃣ TẠO PHIẾU SỬA CHỮA
            // =============================
            var orderDto = new RepairOrderCreateDto
            {
                CustomerId = customerId,
                CarId = carId,
                RepairDate = dtpNgaySua.Value,
                Description = txtMoTa.Text.Trim(),
                LaborCost = cong,
                Details = _details
            };

            try
            {
                _repairOrderBUS.CreateRepairOrder(orderDto);
                MessageBox.Show("Lập phiếu sửa chữa thành công");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            _details.Clear();

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _details;


            txtTongTien.Text = "";


            txtTienCong.Clear();


            cboPhuTung.SelectedIndex = -1;
            nudSoLuong.Value = 1;
            txtDonGia.Clear();

            MessageBox.Show("Đã xóa kết quả tính. Bạn có thể nhập lại.");
        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
