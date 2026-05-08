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
using static System.Net.Mime.MediaTypeNames;

namespace DVDL
{
    public partial class frmEditTestTypes : Form
    {
        clsTestTypes _TestType;
        int _ID;
        public frmEditTestTypes(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void frmEditTestTypes_Load(object sender, EventArgs e)
        {
            _TestType = clsTestTypes.Find(_ID);
            if (_TestType != null )
            {
                lblID.Text = _TestType.TestTypeID.ToString();
                txtTitle.Text = _TestType.TestTypeTitle;
                txtDescription.Text = _TestType.TestTypeDescription;
                txtFees.Text = _TestType.TestTypeFees.ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_TestType != null)
            {
                _TestType.TestTypeTitle = txtTitle.Text;
                _TestType.TestTypeDescription = txtDescription.Text;
                _TestType.TestTypeFees = Convert.ToDecimal(txtFees.Text);
                if (_TestType.Save())
                    MessageBox.Show("Data Saved Successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Error: Data was not saved successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
