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
    public partial class frmPersonLicenseHistory : Form
    {
        int _PersonID;
        public frmPersonLicenseHistory(int personID)
        {
            InitializeComponent();
            _PersonID = personID;
        }

        private void frmPersonLicenseHistory_Load(object sender, EventArgs e)
        {
            if(_PersonID != -1)
            {
                ucPersonCardWithFilters1.LoadPersonInfo(_PersonID);
                ucPersonCardWithFilters1.FilterEnableed();
                ucDriverLicenses1.LoadInfoByPersonID(_PersonID);
            }
           else
            {
                MessageBox.Show("Error: No Person ID provided!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
    }
}
