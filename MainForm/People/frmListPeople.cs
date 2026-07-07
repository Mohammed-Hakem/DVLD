using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
using MainForm.People;

namespace MainForm
{
    
    public partial class frmPeopleForm : Form
    {
      
        public frmPeopleForm()
        {
            InitializeComponent();
        }

        clsPerson Person;

        private static DataTable _dtAllPeople = clsPerson.GetAllPeople();

        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                      "FirstName", "SecondName", "ThirdName", "LastName",
                                                      "GendorCaption", "DateOfBirth", "CountryName",
                                                      "Phone", "Email");
        private void Refresh()
        {
            _dtAllPeople = clsPerson.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "GendorCaption", "DateOfBirth", "CountryName",
                                                       "Phone", "Email");

            dgvAllPeopleList.DataSource = _dtPeople;
            lbNumberOfRecords.Text = dgvAllPeopleList.Rows.Count.ToString();
        }

        private void frmPeopleForm_Load(object sender, EventArgs e)
        {
            dgvAllPeopleList.DataSource = _dtPeople;
            cbFilterationMode.SelectedIndex = 0;
            lbNumberOfRecords.Text = dgvAllPeopleList.Rows.Count.ToString();
            if (dgvAllPeopleList.Rows.Count > 0)
            {

                dgvAllPeopleList.Columns[0].HeaderText = "Person ID";
                dgvAllPeopleList.Columns[0].Width = 110;

                dgvAllPeopleList.Columns[1].HeaderText = "National No.";
                dgvAllPeopleList.Columns[1].Width = 120;


                dgvAllPeopleList.Columns[2].HeaderText = "First Name";
                dgvAllPeopleList.Columns[2].Width = 120;

                dgvAllPeopleList.Columns[3].HeaderText = "Second Name";
                dgvAllPeopleList.Columns[3].Width = 140;


                dgvAllPeopleList.Columns[4].HeaderText = "Third Name";
                dgvAllPeopleList.Columns[4].Width = 120;

                dgvAllPeopleList.Columns[5].HeaderText = "Last Name";
                dgvAllPeopleList.Columns[5].Width = 120;

                dgvAllPeopleList.Columns[6].HeaderText = "Gendor";
                dgvAllPeopleList.Columns[6].Width = 120;

                dgvAllPeopleList.Columns[7].HeaderText = "Date Of Birth";
                dgvAllPeopleList.Columns[7].Width = 140;

                dgvAllPeopleList.Columns[8].HeaderText = "Nationality";
                dgvAllPeopleList.Columns[8].Width = 120;


                dgvAllPeopleList.Columns[9].HeaderText = "Phone";
                dgvAllPeopleList.Columns[9].Width = 120;


                dgvAllPeopleList.Columns[10].HeaderText = "Email";
                dgvAllPeopleList.Columns[10].Width = 170;
            }
        }


        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm  = new frmAddUpdatePerson();
            frm.ShowDialog();
            Refresh();
        }

        private void cbFilterationMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            int SelectedIndex = cbFilterationMode.SelectedIndex;
            // 0 = None 
            // 1 = ID
            // 2 National Number
            // 3 First Name



            if (SelectedIndex == 1)
            {
                //Implementation
                MessageBox.Show("This action is not Implemented yet");
            }
            if (SelectedIndex == 2)
            {
                //Implementation
                MessageBox.Show("This action is not Implemented yet");
            }
            if (SelectedIndex == 3)
            {
                //Implementation
                MessageBox.Show("This action is not Implemented yet");
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.ShowDialog();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            
            if (dgvAllPeopleList.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvAllPeopleList.SelectedRows[0];
                int SelectedPersonID = Convert.ToInt32(selectedRow.Cells["PersonID"].Value);

                if (MessageBox.Show("Are you sure you want to Delete the Person (ID = " + SelectedPersonID.ToString() +'?',
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (clsPerson.DeletePerson(SelectedPersonID))
                    {
                        MessageBox.Show("Deleted Sucsessfuly!");
                    }
                    Refresh();

                }
            }
        }

        private void dgvAllPeopleList_DoubleClick(object sender, EventArgs e)
        {
            Form frm = new frmShowPersonInfo((int)dgvAllPeopleList.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }//Class End

}//namespace end
