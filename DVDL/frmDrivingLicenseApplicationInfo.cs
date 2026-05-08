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
    public partial class frmDrivingLicenseApplicationInfo : Form
    {
        int _DrivingLicenseID;
        public frmDrivingLicenseApplicationInfo(int DrivingLicenseID)
        {
            InitializeComponent();
            _DrivingLicenseID = DrivingLicenseID;
        }

        private void frmDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {
            ucDrivingLicenseApplicationInfo1.LoadInfo(_DrivingLicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
