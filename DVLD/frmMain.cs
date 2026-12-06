using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
          
        }
        private void pepoleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagePeople _ManagePeopleForm = new ManagePeople { MdiParent = this };
            _ManagePeopleForm.Show();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Manage_Users _ManageUsersForm = new frm_Manage_Users { MdiParent = this };
            _ManageUsersForm.Show();
        }
    }
}
