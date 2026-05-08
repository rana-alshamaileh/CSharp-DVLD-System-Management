using DVDL.Application.Release_Detained_License;
using DVDL.Licenses;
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

namespace DVDL.Application.International_License
{
    public partial class frmListInternationalLicenseApplications : Form
    {
        public frmListInternationalLicenseApplications()
        {
            InitializeComponent();
        }
        DataTable _dtAllLicenses;
        void _RefreshLicenseList()
        {
            _dtAllLicenses = clsInternationalLicense.GetAllInternationalLicenses();

            if (_dtAllLicenses != null)
            {
                dgvManageLicenses.DataSource = _dtAllLicenses;

                lblRecordsCount.Text = "# Records: " + _dtAllLicenses.Rows.Count.ToString();
            }
        }
        private void frmListInternationalLicenseApplications_Load(object sender, EventArgs e)
        {
            _RefreshLicenseList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm .ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvManageLicenses.CurrentRow.Cells["PersonID"].Value;

            frmPersonInfo frm = new frmPersonInfo(SelectedPersonID);

            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedLicenseID = (int)dgvManageLicenses.CurrentRow.Cells["LicenseID"].Value;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(SelectedLicenseID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonLicenseHistory frm = new frmPersonLicenseHistory((int)dgvManageLicenses.CurrentRow.Cells["PersonID"].Value);
            frm.ShowDialog();
        }
    }
}
