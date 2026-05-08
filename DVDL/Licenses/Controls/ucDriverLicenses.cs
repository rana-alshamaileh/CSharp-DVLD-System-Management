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
    public partial class ucDriverLicenses : UserControl
    {
        int _DriverID;
        clsDriver _Driver;
        DataTable _dtDriverLocalLicenseHistory;
        DataTable _dtDriverInternationalLicenseHistory;
        public ucDriverLicenses()
        {
            InitializeComponent();
        }
        void _LoadLocalLicenseInfo()
        {
            _dtDriverLocalLicenseHistory = clsDriver.GetLicenses(_DriverID);
            dgvLocalLicenses.DataSource = _dtDriverLocalLicenseHistory;
            lblLocalCount.Text = "# Record: " + _dtDriverLocalLicenseHistory.Rows.Count;
        }
        void _LoadInternationalLicenseInfo()
        {
            _dtDriverInternationalLicenseHistory = clsInternationalLicense.GetInternationalLicenses(_DriverID);
            dgvInternationalLicenses.DataSource = _dtDriverInternationalLicenseHistory;
            lblInternationalCount.Text = "# Record: " + _dtDriverInternationalLicenseHistory.Rows.Count;
        }
        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriver.FindByDriverID(_DriverID);
            if ( _Driver == null )
            {
                MessageBox.Show("There is no driver with ID: " + _DriverID, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();
        }
        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindByPersonID(PersonID);
            if (_Driver == null)
            {
                MessageBox.Show("There is no Driver linked  with PersonID: " + PersonID, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;
            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();
        }
        public void Clear()
        {
            _dtDriverLocalLicenseHistory?.Clear();
            _dtDriverInternationalLicenseHistory?.Clear();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvLocalLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvInternationalLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
