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
    public partial class ucUserCard : UserControl
    {
        clsUser _User;
        int _UserID = -1;
        public int UserID { get { return _UserID; } }
        
        public ucUserCard()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        void _FillUserInfo()
        {
            ucPersonCard1.LoadInfo(_User.PersonID);
            lblUserID.Text = _UserID.ToString();
            lblUserName.Text = _User.UserName;
            if (_User.IsActive == true)
                lblIsActive.Text = "Yes";
            else
                lblIsActive.Text = "No";
        }
        public void ShowUserDetails(int UserID)
        {
            _UserID = UserID;
            _User = clsUser.FindUser(UserID);
            if (_User != null)
            {
                _UserID = _User.UserID;
                _FillUserInfo();
            }
        }
    }
}
