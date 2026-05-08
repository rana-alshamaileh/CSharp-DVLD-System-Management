using DVDLBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL
{
    public partial class frmTestTypes : Form
    {
        DataTable _AllTestTypes;
        public frmTestTypes()
        {
            InitializeComponent();
        }
        void _RefreshTestTypesList()
        {
            _AllTestTypes = clsTestTypes.GetAllTestTypes();
            dgvTestTypes.DataSource = _AllTestTypes;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTestTypes_Load(object sender, EventArgs e)
        {
            _RefreshTestTypesList();
            lblRecordsCount.Text = "#Record: "+_AllTestTypes.Rows.Count;
        }

        private void editApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestTypes frm = new frmEditTestTypes((int)dgvTestTypes.CurrentRow.Cells["TestTypeID"].Value);
            frm.ShowDialog();
            _RefreshTestTypesList();
        }
    }
}
