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
    public partial class frmApplicationTypes : Form
    {
        public frmApplicationTypes()
        {
            InitializeComponent();
        }
        DataTable _AllApplicationTypes;
        void _RefreshApplicationTypesList()
        {
            _AllApplicationTypes =  clsApplicationTypes.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _AllApplicationTypes;
        }
        private void frmApplicationTypes_Load(object sender, EventArgs e)
        {
            _RefreshApplicationTypesList();
            lblRecordsCount.Text = "#Record: "+_AllApplicationTypes.Rows.Count;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedID = (int)dgvApplicationTypes.CurrentRow.Cells["ApplicationTypeID"].Value;
            frmEditApplicatioTypes frm = new frmEditApplicatioTypes(SelectedID);
            frm.ShowDialog();
            _RefreshApplicationTypesList();

        }
    }
}
