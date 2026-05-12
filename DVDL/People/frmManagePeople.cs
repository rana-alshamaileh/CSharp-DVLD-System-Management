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
    public partial class frmManagePeople : Form
    {

        public frmManagePeople()
        {
            InitializeComponent();
        }
        private static DataTable _dtAllPeople;
        private DataTable _dtPeopleDisplay;
        void _RefreshPeopleList()
        {
            _dtAllPeople = clsPerson.GetAllPeople();

            if (_dtAllPeople != null)
            {
                 _dtPeopleDisplay = _dtAllPeople.DefaultView.ToTable(false,
                    "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName",
                    "LastName", "DateOfBirth", "CountryName", "GendorCaption", "Phone", "Email", "Address");

                dgvManagePeople.DataSource = _dtPeopleDisplay;

                lblRecordsCount.Text = "# Records: " + _dtAllPeople.Rows.Count.ToString();
            }
        }
        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            _RefreshPeopleList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdate(-1);
            frm.ShowDialog();
            _RefreshPeopleList();
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This process will be handled soon.", "Call", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvManagePeople.CurrentRow.Cells["PersonID"].Value;

            Form frm = new frmAddUpdate(SelectedPersonID);

            frm.ShowDialog();

            _RefreshPeopleList();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdate(-1);
            frm.ShowDialog();
            _RefreshPeopleList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvManagePeople.CurrentRow.Cells["PersonID"].Value;

            Form frm = new frmPersonInfo(SelectedPersonID);

            frm.ShowDialog();
            _RefreshPeopleList();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this person?", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                int PersonID = (int)dgvManagePeople.CurrentRow.Cells["PersonID"].Value;

                if (clsPerson.DeletePerson(PersonID))
                {
                    MessageBox.Show("Person Deleted Successfully.");
                    _RefreshPeopleList();
                }
                else
                {
                    MessageBox.Show("Person was not deleted because he has data linked to other systems.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This process will be handled soon.", "Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "Person ID": FilterColumn = "PersonID"; break;
                case "National No.": FilterColumn = "NationalNo"; break;
                case "First Name": FilterColumn = "FirstName"; break;
                case "Phone": FilterColumn = "Phone"; break;
                case "Nationality": FilterColumn = "CountryName"; break; 
                default: FilterColumn = "None"; break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPeopleDisplay.DefaultView.RowFilter = "";
                lblRecordsCount.Text = "# Records: " + _dtPeopleDisplay.DefaultView.Count.ToString();
                return;
            }

            if (FilterColumn == "PersonID")
            {
                if (!int.TryParse(txtFilterValue.Text.Trim(), out int _))
                {
                    txtFilterValue.Text = "";
                    return;
                }
                _dtPeopleDisplay.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtPeopleDisplay.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }

            lblRecordsCount.Text = "# Records: " + _dtPeopleDisplay.DefaultView.Count.ToString();
        }

    
    }
}
