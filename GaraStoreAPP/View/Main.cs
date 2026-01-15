using GaraStoreAPP.View;
using GaraStoreBUL.Implements;
using GaraStoreBUL.Interfaces;
using GaraStoreDAL.DAO;
using GaraStoreDAL.DAO.Implements;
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



namespace GaraStoreAPP
{
    public partial class Main : Form
    {
        private int childFormNumber = 0;
        private CarBUS _carBUS;
        private CustomerBUS _customerBUS;
        private PartBUS _partBUS;
        private RepairCustomerBUS _repairCustomerBUS;
        private RepairOrderBUS _repairOrderBUS;

        public Main()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            var db = DbContextFactory.Create();

            _carBUS = new CarBUS(new CarDAO(db));
            _customerBUS = new CustomerBUS(new CustomerDAO(db));

            _partBUS = new PartBUS(new PartDAO(db));

            _repairCustomerBUS = new RepairCustomerBUS(new CustomerDAO(db));
            _repairOrderBUS = new RepairOrderBUS(
                db,
                new CustomerDAO(db),
                new RepairOrderDAO(db)
            );
        }

        private void mnuXe_Click(object sender, EventArgs e)
        {
            OpenChild(new frmxe(_carBUS));
        }

        private void OpenChild(Form frm)
        {
            foreach (Form f in MdiChildren)
            {
                if (f.GetType() == frm.GetType())
                {
                    f.Activate();
                    return;
                }
            }

            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void mnuKhachhang_Click(object sender, EventArgs e)
        {
            OpenChild(new frmkhachhang(_customerBUS));
        }
        private void mnuPhuTung_Click(object sender, EventArgs e)
        {
            OpenChild(new frmPhuTung(_partBUS));
        }
        private void mnuPhieuSuaChua_Click(object sender, EventArgs e)
        {
            OpenChild(new frmRepairOrder(
                _repairOrderBUS,
                _repairCustomerBUS,
                _carBUS,
                _partBUS
            ));
        }

        private void mnuDanhSachPhieu_Click(object sender, EventArgs e)
        {
            var db = DbContextFactory.Create();
            var bus = new RepairOrderBUS(new RepairOrderDAO(db));

            OpenChild(new frmRepairOrderList(bus));
        }
    }
}
