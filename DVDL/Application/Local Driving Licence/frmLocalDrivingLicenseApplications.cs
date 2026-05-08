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

namespace DVDL
{
    public partial class frmLocalDrivingLicenseApplications : Form
    {
        public frmLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }
        private DataTable _dtLocalDrivingLicensDisplay;
        clsLoacalDrivingLicenseApplication _LocalDrivingLicensApplication;
        void _RefreshLocalDrivingLicensList()
        {
           _dtLocalDrivingLicensDisplay = clsLoacalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvManageLocalLicens.DataSource = _dtLocalDrivingLicensDisplay;
        }
        private void frmLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _RefreshLocalDrivingLicensList();
            lblRecordsCount.Text = "# Records: " + _dtLocalDrivingLicensDisplay.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
            _RefreshLocalDrivingLicensList();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch(cbFilterBy.Text) 
            {
                case "L.D.LAppID":FilterColumn = "LocalDrivingLicenseApplicationID"; break;
                case "Class Name": FilterColumn = "ClassName"; break;
                case "National No.": FilterColumn = "NationalNo"; break;
                case "Full Name": FilterColumn = "FullName"; break;
                case "Passed Test": FilterColumn = "PassedTest"; break;
                case "Status": FilterColumn = "Status"; break;
                default: FilterColumn = "None"; break;


            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtLocalDrivingLicensDisplay.DefaultView.RowFilter = "";
                lblRecordsCount.Text = "# Records: " + _dtLocalDrivingLicensDisplay.DefaultView.Count.ToString();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID" || FilterColumn == "PassedTestCount")
                _dtLocalDrivingLicensDisplay.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtLocalDrivingLicensDisplay.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            lblRecordsCount.Text = "# Records: " + _dtLocalDrivingLicensDisplay.DefaultView.Count.ToString();

        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDrivingLicenseApplicationInfo frm = new frmDrivingLicenseApplicationInfo((int)dgvManageLocalLicens.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value);
            frm.ShowDialog();
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointments frm = new frmTestAppointments((int)dgvManageLocalLicens.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value, clsTestTypes.enTestType.Vision);
            frm.ShowDialog();
            _RefreshLocalDrivingLicensList();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvManageLocalLicens.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value);
            frm.ShowDialog();
            _RefreshLocalDrivingLicensList();
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvManageLocalLicens.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;

            clsLoacalDrivingLicenseApplication LocalDrivingLicenseApplication =
                clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("This application was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (MessageBox.Show("Are you sure you want to delete this application?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsLoacalDrivingLicenseApplication.DeleteLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID))
                {
                    MessageBox.Show("Deleted Successfully.");
                    _RefreshLocalDrivingLicensList();
                }
                else
                {
                    MessageBox.Show("Cannot delete: linked data found.");
                }
            }
    }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvManageLocalLicens.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;

            clsLoacalDrivingLicenseApplication LocalDrivingLicenseApplication =
                clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enStatus.Cancelled) // Cancelled
            {
                MessageBox.Show("This application is already cancelled.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to cancel this application?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (LocalDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshLocalDrivingLicensList();
                }
                else
                {
                    MessageBox.Show("Could not cancel the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void sechduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointments frm = new frmTestAppointments((int)dgvManageLocalLicens.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value, clsTestTypes.enTestType.Written);
            frm.ShowDialog();
            _RefreshLocalDrivingLicensList();
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointments frm = new frmTestAppointments((int)dgvManageLocalLicens.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value, clsTestTypes.enTestType.Street);
            frm.ShowDialog();
            _RefreshLocalDrivingLicensList();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvManageLocalLicens.CurrentRow.Cells[0].Value;
            IssueLicenseForTheFirstTime frm = new IssueLicenseForTheFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();

            _RefreshLocalDrivingLicensList();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvManageLocalLicens.CurrentRow.Cells[0].Value;

            clsLoacalDrivingLicenseApplication LocalApp = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            if (LocalApp == null)
            {
                MessageBox.Show("Error: Could not find Application with ID " + LocalDrivingLicenseApplicationID);
                return;
            }

            int LicenseID = LocalApp.GetActiveLicenseID();


            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License issued for this application yet!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

    }
}
