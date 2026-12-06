using DvldBusinessLayer;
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
    public partial class frm_Manage_Users : Form
    {
        public frm_Manage_Users()
        {
            InitializeComponent();
        }

        private void DeleteUser_Click(object sender, EventArgs e)
        {

        }
        private void AddNewUser_Click(object sender, EventArgs e)
        {

        }
        private void UpdateUser_Click(object sender, EventArgs e)
        {

        }
        public void GetAllUsers()
        {
            DVGUsersManagemt.DataSource = clsUser.GetAllUsers();
        }
        private void frm_Manage_Users_Load(object sender, EventArgs e)
        {
            GetAllUsers();
            txtSearch.Visible = false;
        }
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DVGUsersManagemt.SelectedRows.Count == 0) return;

            int id = (int)DVGUsersManagemt.SelectedRows[0].Cells["PersonID"].Value;

            using (var frm = new PersonDetails(id))
                frm.ShowDialog();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            CBFilterBy_SelectedIndexChanged(sender,e);
        }
        private void CBFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filterColumn;

            switch (CBFilterBy.Text)
            {
                case "UserID  ": filterColumn = "UserID  "; break;
                case "PersonID": filterColumn = "PersonID"; break;
                case "UserName": filterColumn = "UserName"; break;
                case "IsActive": filterColumn = "IsActive"; break;
                default: filterColumn = null; break;
            }

            if (filterColumn == null)
            {
                txtSearch.Visible = false;
                GetAllUsers();
                return;
            }

            txtSearch.Visible = true;
            DVGUsersManagemt.DataSource = clsUser.FilterUsers(filterColumn, txtSearch.Text);
        }
        

        private void DVGUsersManagemt_CellMouseDown_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                DVGUsersManagemt.ClearSelection();
                DVGUsersManagemt.Rows[e.RowIndex].Selected = true;
                DVGUsersManagemt.CurrentCell = DVGUsersManagemt.Rows[e.RowIndex].Cells[0];
            }

        }
    }
}
