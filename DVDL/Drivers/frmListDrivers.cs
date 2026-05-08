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
    public partial class frmListDrivers : Form
    {
        DataTable _dtAllDrivers;
        public frmListDrivers()
        {
            InitializeComponent();
        }
        void _RefreshDriversList()
        {
            _dtAllDrivers = clsDriver.GetAllDrivers();
            dgvListDrivers.DataSource = _dtAllDrivers;
            lblRecordsCount.Text = "# Records: " + _dtAllDrivers.Rows.Count;
        }
        private void frmListDrivers_Load(object sender, EventArgs e)                             
        {                                                                                        
            _RefreshDriversList();                                                               
        }                                                                                        
                                                                                                 
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "Driver ID": FilterColumn = "DriverID"; break;
                case "Person ID": FilterColumn = "PersonID"; break;
                case "First Name": FilterColumn = "FirstName"; break;
                case "National No": FilterColumn = "NationalNo"; break;
                case "Full Name": FilterColumn = "FullName"; break;
                default: FilterColumn = "None"; break;
            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = "# Records: " + _dtAllDrivers.DefaultView.Count.ToString();
                return;
            }

            if (FilterColumn == "PersonID" || FilterColumn == "DriverID")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out int Result))
                    _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, Result);
                else
                    _dtAllDrivers.DefaultView.RowFilter = "1=0";
            }
            else
            {
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }

            lblRecordsCount.Text = "# Records: " + _dtAllDrivers.DefaultView.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvListDrivers.CurrentRow.Cells["PersonID"].Value;

            Form frm = new frmPersonInfo(SelectedPersonID);

            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonLicenseHistory frm = new frmPersonLicenseHistory((int)dgvListDrivers.CurrentRow.Cells["PersonID"].Value);
            frm.ShowDialog();
        }
    }
}
