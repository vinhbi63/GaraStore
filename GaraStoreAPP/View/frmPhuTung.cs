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
    public partial class frmPhuTung : Form
    {
        private readonly IPartBUS _partBUS;

        private List<PartDto> _parts;
        private List<int> _deletedIds = new();
        public frmPhuTung(IPartBUS partBUS)
        {
            InitializeComponent();
            _partBUS = partBUS;
        }

        private void frmPhuTung_Load(object sender, EventArgs e)
        {
            _parts = _partBUS.LoadAll();

            dgvPhuTung.AutoGenerateColumns = true;
            dgvPhuTung.DataSource = _parts
                .OrderBy(p => p.PartId)
                .ToList();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string kw = (txtTimKiem.Text ?? "").Trim().ToLower();

            var result = _parts.Where(p =>
                string.IsNullOrWhiteSpace(kw) ||
                (p.PartName ?? "").ToLower().Contains(kw)
            ).ToList();

            dgvPhuTung.DataSource = null;
            dgvPhuTung.DataSource = result;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDonGia.Text, out decimal price))
            {
                MessageBox.Show("Đơn giá không hợp lệ");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int qty))
            {
                MessageBox.Show("Số lượng không hợp lệ");
                return;
            }

            var p = new PartDto
            {
                PartId = 0,
                PartName = txtTenPhuTung.Text.Trim(),
                UnitPrice = price,
                StockQuantity = qty,
                Description = txtMoTa.Text.Trim()
            };

            _parts.Add(p);

            dgvPhuTung.DataSource = null;
            dgvPhuTung.DataSource = _parts;
            ClearInput();
        }
        private void ClearInput()
        {
            txtTenPhuTung.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            txtMoTa.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvPhuTung.CurrentRow == null) return;

            var p = dgvPhuTung.CurrentRow.DataBoundItem as PartDto;
            if (p == null) return;

            if (!decimal.TryParse(txtDonGia.Text, out decimal price)) return;
            if (!int.TryParse(txtSoLuong.Text, out int qty)) return;

            p.PartName = txtTenPhuTung.Text.Trim();
            p.UnitPrice = price;
            p.StockQuantity = qty;
            p.Description = txtMoTa.Text.Trim();

            dgvPhuTung.Refresh();
            ClearInput();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhuTung.CurrentRow == null) return;

            var p = dgvPhuTung.CurrentRow.DataBoundItem as PartDto;
            if (p == null) return;

            if (MessageBox.Show("Xóa phụ tùng này?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            if (p.PartId > 0)
                _deletedIds.Add(p.PartId);

            _parts.Remove(p);

            dgvPhuTung.DataSource = null;
            dgvPhuTung.DataSource = _parts;
            ClearInput();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            _partBUS.Commit(_parts, _deletedIds);

            MessageBox.Show("Đã lưu phụ tùng");

            _parts = _partBUS.LoadAll();
            _deletedIds.Clear();

            dgvPhuTung.DataSource = null;
            dgvPhuTung.DataSource = _parts
                .OrderBy(p => p.PartId)
                .ToList();

            ClearInput();
        }

        private void dgvPhuTung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var p = dgvPhuTung.Rows[e.RowIndex].DataBoundItem as PartDto;
            if (p == null) return;

            txtTenPhuTung.Text = p.PartName;
            txtDonGia.Text = p.UnitPrice.ToString();
            txtSoLuong.Text = p.StockQuantity.ToString();
            txtMoTa.Text = p.Description;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
