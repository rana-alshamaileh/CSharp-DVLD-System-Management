using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVDLBussinessLayer; 

namespace DVDL.Licenses.Local_License
{
    public partial class ucDriverLicense_nfoWithFilter : UserControl
    {

        public event Action<int> OnLicenseSelected;

        protected virtual void LicenseSelected(int LicenseID)
        {
            OnLicenseSelected?.Invoke(LicenseID);
        }

        public void LoadLicenseInfo(int LicenseID)
        {
            txtLicenseID.Text = LicenseID.ToString();
            ucDriverLicenseInfo1.LoadInfo(LicenseID);

            if (ucDriverLicenseInfo1.LicenseID != -1)
            {
                LicenseSelected(ucDriverLicenseInfo1.LicenseID);
            }
        }

        public int LicenseID
        {
            get { return ucDriverLicenseInfo1.LicenseID; }
        }

        public clsLicense SelectedLicenseInfo
        {
            get { return ucDriverLicenseInfo1.SelectedLicenseInfo; }
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }

        public ucDriverLicense_nfoWithFilter()
        {
            InitializeComponent();
        }

        private void btnLoadInfo_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtLicenseID.Text, out int LicenseID))
            {
                MessageBox.Show("Please enter a valid License ID (Numbers only).", "Invalid Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LoadLicenseInfo(LicenseID);
        }
        public void txtLicenseIDFocus()
        {
            txtLicenseID.Focus();
        }

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            // للبحث عند الضغط على Enter
            if (e.KeyChar == (char)13)
            {
                btnLoadInfo.PerformClick();
            }
        }
    }
}
