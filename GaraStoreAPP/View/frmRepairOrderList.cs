using GaraStoreBUL.Implements;
using GaraStoreBUL.Interfaces;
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
    public partial class frmRepairOrderList : Form
    {
        private readonly IRepairOrderBUS _bus;
        public frmRepairOrderList(IRepairOrderBUS bus)
        {
            InitializeComponent();
            _bus = bus;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string phone = txtSdt.Text.Trim();

            var data = _bus.SearchByCustomerPhone(phone);

            dgvPhieu.AutoGenerateColumns = true;
            dgvPhieu.DataSource = data;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null)
            {
                MessageBox.Show("Chọn một phiếu sửa chữa");
                return;
            }

            int orderId = (int)dgvPhieu.CurrentRow
                .Cells["RepairOrderId"].Value;

            var db = DbContextFactory.Create();
            var bus = new RepairOrderBUS(new RepairOrderDAO(db));

            var frm = new frmRepairOrderDetail(orderId, bus);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
    }
}
