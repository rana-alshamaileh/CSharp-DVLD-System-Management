using DVDLBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL.People
{
    public partial class ucPersonCard : UserControl
    {
        private clsPerson _Person;
        private int _PersonID = -1;
        public int PersonID()
            { return _PersonID; }
        public clsPerson PersonInfo() { return _Person; }
        public void _FillPersonInfo()
        {
            lblPersonID.Text = _Person.PersonID.ToString();
            lblName.Text = _Person.FirstName+" " + _Person.SecondName+" " + _Person.ThirdName+" " + _Person.LastName;
            lblNAtionalNo.Text = _Person.NationalNo.ToString();
            if (_Person.Gendor == 0)
                lblGendor.Text = "Male";
            else
                lblGendor.Text = "Female";
                lblEmail.Text = _Person.Email;
            lblPhone.Text = _Person.Phone;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblCountry.Text = _Person.NationalityCountryID.ToString();
           _LoadPersonImage();
        }
        public void LoadInfo(int PersonID)
        {
            _Person = clsPerson.FindPerson(PersonID);

            if (_Person == null)
            {
                MessageBox.Show("No Person with ID = " + PersonID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();
        }
        void _LoadPersonImage()
        {
            if (_Person.Gendor == 0)
                PicPersonImage.Image = Properties.Resources.Male_512;
            else
                PicPersonImage.Image = Properties.Resources.Female_512;
            if (_Person.ImagePath != "" && _Person.ImagePath != null)
            {
                if (File.Exists(_Person.ImagePath))
                    PicPersonImage.ImageLocation = _Person.ImagePath;
                else
                    MessageBox.Show("Could not found this image", "Error");
            }
           
        }
        public ucPersonCard()
        {
            InitializeComponent();
        }
       public void ShowPersonDetails(int ID)
       {
            _Person = clsPerson.FindPerson(ID);
            if (_Person != null )
            {
                _PersonID = _Person.PersonID;
                _FillPersonInfo();
            }
            else
            {
                _PersonID = -1;
                MessageBox.Show("No Person with Person ID :"+_PersonID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        public void ShowPersonDetails(string NationalNo)
        {
            _Person = clsPerson.FindPerson(NationalNo);
            if (_Person != null)
            {
                _PersonID = _Person.PersonID;
                _FillPersonInfo();
            }
            else
            {
                _PersonID = -1;
                MessageBox.Show("No Person with National No :" + _Person.NationalNo, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_Person == null || _Person.PersonID == -1)
            {
                MessageBox.Show("No person selected to edit!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form frm = new frmAddUpdate(_Person.PersonID);
            frm.ShowDialog();

            if (_Person.PersonID != -1)
            {
                ShowPersonDetails(_Person.PersonID);
            }
        }

        private void ucPersonCard_Load(object sender, EventArgs e)
        {

        }
    }
}
