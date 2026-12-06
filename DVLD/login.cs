using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DvldBusinessLayer;
namespace DVLD
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (clsUser.Login(txtUserName.Text, txtPassword.Text) != -1)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("User Name Or Password are Incorect");
            }
            StoreUserNameANDPasswordOnRememberMeCheckBox();
        }
        private void StoreUserNameANDPasswordOnRememberMeCheckBox()
        {
            string Path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
               "MyApplication",
               "LoginInfo.txt"
           );

            if (checkBoxRemember.Checked)
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));

                string Name = txtUserName.Text;
                string Password = txtPassword.Text;

                File.WriteAllLines(Path, new string[] { Name, Password });
            }
            else
            {
                if (File.Exists(Path))
                    File.Delete(Path);
            }

        }
        private void FillTextBoxOnRememberMeCheckBox()
        {
            string Path = System.IO.Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MyApplication",
                "LoginInfo.txt"
            );

            if (File.Exists(Path))
            {
                string[] C = File.ReadAllLines(Path);

                if (C.Length >= 2)
                {
                    txtUserName.Text = C[0];
                    txtPassword.Text = C[1];
                    checkBoxRemember.Checked = true;
                }
            }
        }
        private void login_Load(object sender, EventArgs e)
        {
           FillTextBoxOnRememberMeCheckBox();
        }
    }
}
