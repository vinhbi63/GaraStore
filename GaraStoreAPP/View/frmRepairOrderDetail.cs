using GaraStoreBUL.Interfaces;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.Cmp;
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
    public partial class frmRepairOrderDetail : Form
    {
        private readonly IRepairOrderBUS _bus;
        private readonly int _orderId;
        public frmRepairOrderDetail(int orderId, IRepairOrderBUS bus)
        {
            InitializeComponent();
            _orderId = orderId;
            _bus = bus;
        }

        private void frmRepairOrderDetail_Load(object sender, EventArgs e)
        {
            var header = _bus.GetDetailHeader(_orderId);
            if (header == null)
            {
                MessageBox.Show("Không tìm thấy phiếu sửa chữa");
                Close();
                return;
            }

            // ===== KH =====
            lblTenKH.Text = header.CustomerName;
            lblSdt.Text = header.Phone;
            lblDiachi.Text = header.Address;

            // ===== XE =====
            lblBienso.Text = header.LicensePlate;
            lblHangxe.Text = header.Brand;
            lblModel.Text = header.Model;
            lblNamSX.Text = header.Year.ToString();

            // ===== SỬA CHỮA =====
            lblNgaySua.Text = header.RepairDate.ToShortDateString();
            lblMoTa.Text = header.Description;
            lblTienCong.Text = header.LaborCost.ToString("N0");

            // ===== TỔNG =====
            lblTongTien.Text = header.TotalAmount.ToString("N0");

            // ===== CHI TIẾT =====
            dgvChiTiet.AutoGenerateColumns = true;
            dgvChiTiet.DataSource = _bus.GetDetailLines(_orderId);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
