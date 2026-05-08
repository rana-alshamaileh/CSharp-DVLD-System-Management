using DVDL.Application.Release_Detained_License;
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

namespace DVDL.Licenses.Detain_License
{
    public partial class frmListDetainedLicense : Form
    {
        public frmListDetainedLicense()
        {
            InitializeComponent();
        }
        DataTable _dtAllDetainedLicenses;
        void _RefreshDetaindLicenseList()
        {
            _dtAllDetainedLicenses = clsDetainedLicense.GetAllDetainedLicenses();

            if (_dtAllDetainedLicenses != null)
            {
                dgvManageDetainedLicenses.DataSource = _dtAllDetainedLicenses;

                lblRecordsCount.Text = "# Records: " + _dtAllDetainedLicenses.Rows.Count.ToString();
            }
        }
        private void frmListDetainedLicense_Load(object sender, EventArgs e)
        {
            _RefreshDetaindLicenseList();  
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
            _RefreshDetaindLicenseList();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
            _RefreshDetaindLicenseList();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Detain ID": FilterColumn = "DetainID"; break;
                case "Is Released": FilterColumn = "IsReleased"; break;
                case "National No.": FilterColumn = "NationalNo"; break;
                case "Full Name": FilterColumn = "FullName"; break;
                case "Release Application ID": FilterColumn = "ReleaseApplicationID"; break;
                default: FilterColumn = "None"; break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = "# Records: " + _dtAllDetainedLicenses.DefaultView.Count.ToString();
                return;
            }

            if (FilterColumn == "DetainID" || FilterColumn == "ReleaseApplicationID")
            {
                if (!int.TryParse(txtFilterValue.Text.Trim(), out int _))
                {
                    _dtAllDetainedLicenses.DefaultView.RowFilter = "1 = 0";
                    lblRecordsCount.Text = "# Records: 0";
                    return;
                }

                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else if (FilterColumn == "IsReleased")
            {
                string bitValue = (txtFilterValue.Text.Trim().ToLower() == "yes" || txtFilterValue.Text.Trim() == "1") ? "1" : "0";
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, bitValue);
            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim().Replace("'", "''"));
            }

            lblRecordsCount.Text = "# Records: " + _dtAllDetainedLicenses.DefaultView.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvManageDetainedLicenses.CurrentRow.Cells["PersonID"].Value;

            frmPersonInfo frm = new frmPersonInfo(SelectedPersonID);

            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedLicenseID = (int)dgvManageDetainedLicenses.CurrentRow.Cells["LicenseID"].Value;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(SelectedLicenseID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonLicenseHistory frm = new frmPersonLicenseHistory((int)dgvManageDetainedLicenses.CurrentRow.Cells["PersonID"].Value);
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvManageDetainedLicenses.CurrentRow.Cells["LicenseID"].Value;
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense(LicenseID);
            frm.ShowDialog();
            _RefreshDetaindLicenseList();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvManageDetainedLicenses.CurrentRow.Cells["IsReleased"].Value;
        }
    }
}      
