using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainForm
{
    public partial class frmMainForm : Form
    {
        public frmMainForm()
        {
            InitializeComponent();
        }

        private void frmMainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnPeople_Click(object sender, EventArgs e)
        {
            frmPeopleForm frmPeopleForm = new frmPeopleForm();
            frmPeopleForm.MdiParent = this;
            frmPeopleForm.Show();
        }

        private void btnApplications_Click(object sender, EventArgs e)
        {
            frmApplicationForm frmApplicationForm = new frmApplicationForm();
            frmApplicationForm.MdiParent = this;
            frmApplicationForm.Show();
        }

        private void btnDrivers_Click(object sender, EventArgs e)
        {
            frmDriversForm frmDriversForm = new frmDriversForm();
            frmDriversForm.MdiParent = this;
            frmDriversForm.Show();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            frmUsersForm frmUsersForm = new frmUsersForm();
            frmUsersForm.MdiParent = this;
            frmUsersForm.Show();
        }

        private void btnAccountSettings_Click(object sender, EventArgs e)
        {
            frmAccountSettingsForm frmAccountSettingsForm = new frmAccountSettingsForm();
            frmAccountSettingsForm.MdiParent = this;
            frmAccountSettingsForm.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
