using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL.People
{
    public partial class ucPersonCardWithFilters : UserControl
    {
        public ucPersonCardWithFilters()
        {
            InitializeComponent();
        }
        int _PersonID = -1;
        public int PersonID
        {
            get { return ucPersonCard1.PersonID(); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text)) return;

            if (cbFilter.SelectedIndex == 0) 
            {
                ucPersonCard1.ShowPersonDetails(txtFilter.Text.Trim());
            }
            else if (cbFilter.SelectedIndex == 1) 
            {
                if (int.TryParse(txtFilter.Text, out int PersonID))
                {
                    ucPersonCard1.ShowPersonDetails(PersonID);
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric ID.");
                }
            }
            }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdate frm = new frmAddUpdate(-1);
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }
        private void DataBackEvent(object sender, int PersonID)
        {
            cbFilter.SelectedIndex = 1;
            ucPersonCard1.ShowPersonDetails(PersonID);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ucPersonCardWithFilters
            // 
            this.Name = "ucPersonCardWithFilters";
            this.Size = new System.Drawing.Size(962, 443);
            this.ResumeLayout(false);

        }
    }
}
