using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainForm.People
{
    public partial class frmShowPersonInfo : Form
    {
        clsPerson _Person;
        int _PersonID;

        public frmShowPersonInfo(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;

        }

        void LoadData()
        {
            _Person = new clsPerson();
            if (clsPerson.isPersonExist(_PersonID))
            {
                MessageBox.Show("There is No Person with ID: "+ _PersonID , "Unfound" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                _Person = clsPerson.Find(_PersonID);
            }
            
        }

    }
}
