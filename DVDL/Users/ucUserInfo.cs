using DVDLBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL
{
    public partial class ucUserInfo : UserControl
    {
        private clsPerson _Person;
        private int _PersonID = -1;
        public ucUserInfo()
        {
            InitializeComponent();
        }
        public void LoadPersonData(int ID)
        {
            _PersonID = ID;
            if (_PersonID == -1)
            {
                _Person = new clsPerson();
                _ResetDefaultValues();
                return;
            }
           _Person = clsPerson.FindPerson(_PersonID);

            if (_Person != null)
            {
                _FillFieldsWithData();
            }
            else
            {
                if (ID != -1)
                {
                    MessageBox.Show("This person does not exist with ID = " + ID);
                }
                return;
            }
        }
        public void ShowPersonDetails(int ID)
        {
            _Person = clsPerson.FindPerson(ID);

            if (_Person != null)
            {
                _FillFieldsWithData();
                DisableControls();
                btnSave.Visible = false;
            }
            else
            {
                MessageBox.Show("This person does not exist");
                return;
            }
        }
        private void _FillFieldsWithData()
        {
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            txtEmail.Text = _Person.Email;
            txtPhone.Text = _Person.Phone;
            cbCountries.SelectedIndex = cbCountries.FindString(_Person.NationalityCountryID.ToString());
            txtAddress.Text = _Person.Address;
            dtpDateOfBirth.Value = _Person.DateOfBirth;
            if (_Person.Gendor == 0) 
                rbMale.Checked = true; 
            else 
                rbFemale.Checked = true;
            if (_Person.ImagePath != "" && _Person.ImagePath != null)
            {
                if (File.Exists(_Person.ImagePath))
                    PicUserImage.ImageLocation = _Person.ImagePath;
                else
                   PicUserImage.Image = Properties.Resources.Male_512; 
            }
            else
                PicUserImage.Image = Properties.Resources.Male_512;

            llRemoveImage.Visible = (_Person.ImagePath != "");
        }
        private void _ResetDefaultValues()
        {
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            rbMale.Checked = true;
        }
        void DisableControls()
        {
            txtFirstName.ReadOnly = true;
            txtSecondName.ReadOnly = true;
            txtThirdName.ReadOnly = true;
            txtLastName.ReadOnly = true;
            txtNationalNo.ReadOnly = true;
            txtEmail.ReadOnly = true;
            txtPhone.ReadOnly = true;
            cbCountries.Enabled = false;
            dtpDateOfBirth.Enabled = false;
            txtAddress.ReadOnly = true;
            rbMale.Enabled = false;
            rbFemale.Enabled = false;
            llSetImage.Visible = false;
            llRemoveImage.Visible = false;
        }
        private bool ValidateRequiredFields()
        {
            bool IsValid = true;

            TextBox[] RequiredTextBoxes = { txtFirstName, txtSecondName, txtLastName, txtNationalNo, txtPhone, txtAddress };

            foreach (TextBox textBox in RequiredTextBoxes)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    errorProvider1.SetError(textBox, "This field is required");
                    IsValid = false;
                }
                else
                {
                    errorProvider1.SetError(textBox, "");
                }
            }
            if (clsPerson.IsPersonExist(txtNationalNo.Text))
            {
                errorProvider1.SetError(txtNationalNo, "National No is used for another person");
                IsValid = false;
            }
            if (cbCountries.SelectedIndex == -1)
            {
                errorProvider1.SetError(cbCountries, "}Choose Country");
                IsValid = false;
            }
            else
            {
                errorProvider1.SetError(cbCountries, ""); 
            }
            if (txtEmail.Text.Trim() != "")
            {
                var pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";
                if (!Regex.IsMatch(txtEmail.Text.Trim(), pattern))
                {
                    errorProvider1.SetError(txtEmail, "Invalid Email Format");
                    IsValid = false;
                }
                else
                {
                    errorProvider1.SetError(txtEmail, ""); 
                }
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
            }

            return IsValid;
        }
        private bool _HandlePersonImage()
        {
            // 1. إذا لم تتغير الصورة (المسار الحالي في الكائن يطابق مسار الـ PictureBox) لا نفعل شيئاً
            if (_Person.ImagePath == PicUserImage.ImageLocation)
                return true;

            // 2. إذا كانت هناك صورة قديمة، يفضل حذفها لتوفير المساحة (اختياري)
            if (_Person.ImagePath != "" && File.Exists(_Person.ImagePath))
            {
                try { File.Delete(_Person.ImagePath); } catch { /* فشل الحذف لا يعطل البرنامج */ }
            }

            // 3. إذا قام المستخدم باختيار صورة جديدة
            if (PicUserImage.ImageLocation != null)
            {
                // إنشاء المجلد إذا لم يكن موجوداً
                string FolderPath = @"C:\DVDL_People_Images\";
                if (!Directory.Exists(FolderPath))
                    Directory.CreateDirectory(FolderPath);

                // إنشاء اسم فريد للصورة لضمان عدم التكرار (استخدام GUID)
                string SourceFile = PicUserImage.ImageLocation;
                string DestinationFile = FolderPath + Guid.NewGuid().ToString() + Path.GetExtension(SourceFile);

                try
                {
                    File.Copy(SourceFile, DestinationFile, true);
                    _Person.ImagePath = DestinationFile; 
                    return true;
                }
                catch (IOException iox)
                {
                    MessageBox.Show("Image copying error: " + iox.Message);
                    return false;
                }
            }

            return true;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) 
            {
                MessageBox.Show("Please fix the errors marked with the red icon", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_HandlePersonImage()) return;

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.Gendor = (byte)(rbMale.Checked ? 0 : 1);
            if (cbCountries.SelectedValue != null)
            {
                _Person.NationalityCountryID = (int)cbCountries.SelectedValue;
            }

            if (_Person.Save())
            {
                MessageBox.Show("Data Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _PersonID = _Person.PersonID; 
            }
            else
            {
                MessageBox.Show("Error: Data was not saved successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.FindForm()?.Close();
        }

        private void rdoMale_CheckedChanged(object sender, EventArgs e)
        {
            PicUserImage.Image = Properties.Resources.Male_512;
        }

        private void rdoFemale_CheckedChanged(object sender, EventArgs e)
        {
            PicUserImage.Image = Properties.Resources.Female_512;
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string SelectedFilePath = openFileDialog1.FileName;

                PicUserImage.Load(SelectedFilePath);

                llRemoveImage.Visible = true;

            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
        
            PicUserImage.Image = Properties.Resources.Male_512;

            _Person.ImagePath = "";

            llRemoveImage.Visible = false;
        }
        void _FillCountriesInComboBox()
        {
                DataTable dataTable = clsCountry.GetAllCountries();
                cbCountries.DataSource = dataTable;
                cbCountries.DisplayMember = "CountryName"; // الاسم الذي يظهر لك
                cbCountries.ValueMember = "CountryID";    // الرقم الذي يحتاجه الكود للحفظ

            //DataTable dataTable =clsCountry.GetAllCountries();
            //foreach (DataRow row in dataTable.Rows)
            //{
            //    cbCountries.Items.Add(row["CountryName"]);
            //}
        }
        private void ucUserInfo_Load(object sender, EventArgs e)
        {
            _FillCountriesInComboBox();
            DateTime today = DateTime.Today;

            DateTime eighteenYearsAgo = today.AddYears(-18);

            dtpDateOfBirth.MaxDate = eighteenYearsAgo;

            dtpDateOfBirth.Value = eighteenYearsAgo;
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This field is required!");
                return;
            }

            if (_PersonID != -1) 
            {
                if (txtNationalNo.Text == _Person.NationalNo)
                {
                    errorProvider1.SetError(txtNationalNo, "");
                    return;
                }
            }

            if (clsPerson.IsPersonExist(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National Number is already used by another person!");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, "");
            }
    }
    }
}
