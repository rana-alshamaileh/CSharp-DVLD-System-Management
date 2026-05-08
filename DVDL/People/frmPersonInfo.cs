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
    public partial class frmPersonInfo : Form
    {
        clsPerson _Person;
        int _ID;
        public frmPersonInfo(int ID)
        {
            _ID = ID;
            InitializeComponent();
        }

        private void frmPersonInfo_Load(object sender, EventArgs e)
        {
            ucPersonCard1.ShowPersonDetails(_ID);
         
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
