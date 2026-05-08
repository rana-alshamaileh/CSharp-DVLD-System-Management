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
    public partial class frmEditApplicatioTypes : Form
    {
        clsApplicationTypes _Application;
        int _ID;
        public frmEditApplicatioTypes(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Application != null)
            {
                _Application.ApplicationTypeTitle = txtTitle.Text.Trim();
                _Application.ApplicationFees = Convert.ToDecimal(txtFees.Text);

                if (_Application.Save())
                {
                    MessageBox.Show("Data Saved Successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error: Data was not saved successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void frmEditApplicatioTypes_Load(object sender, EventArgs e)
        {
            _Application = clsApplicationTypes.Find(_ID);

            if (_Application != null)
            {
                lblID.Text = _Application.ApplicationTypeID.ToString();
                txtTitle.Text = _Application.ApplicationTypeTitle;
                txtFees.Text = _Application.ApplicationFees.ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
