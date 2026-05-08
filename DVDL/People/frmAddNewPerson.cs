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
    public partial class frmAddUpdate : Form
    {
        private int _ID = -1;
        clsPerson _Person;
        public frmAddUpdate(int ID)
        {
            _ID = ID;
            InitializeComponent();
        }
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;

        private void frmAddNewPerson_Load(object sender, EventArgs e)
        {
            ucUserInfo3.LoadPersonData(_ID);

            if (_ID == -1)
            {
                this.Text = "Add Person";
                lblTitel.Text = "Add New Person";
                lblPersonID.Text = "N/A"; 
            }
            else
            {
                this.Text = "Update";
                lblTitel.Text = "Update Person Info";

                lblPersonID.Text = _ID.ToString();
            }
        
    }

      
    }
}
