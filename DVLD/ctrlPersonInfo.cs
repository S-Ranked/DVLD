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
    public partial class ctrlPersonInfo : UserControl
    {
        clsPerson _person;
        public ctrlPersonInfo()
        {
            InitializeComponent();
              
        }
        public void SetPerson(clsPerson person)
        {
           
            _person = person;
            LoadPerson();
        }
        private void LoadPerson()
        {
            if (_person == null)
                throw new ArgumentNullException(nameof(_person), "Person object cannot be null");

            labelPersonID.Text = _person.PersonID.ToString();
            labelName.Text = _person.FullName ?? "";
            labelAddress.Text = _person.Address ?? "";
            labelemail.Text = _person.Email ?? "";
            labelGender.Text = _person.MaleOrFemale ?? "";
            labelCountryName.Text = _person.NationalityCountryID > 0 ?
                clsCountry.GetCountryNameById(_person.NationalityCountryID) : "Unknown";
            labelNationalNo.Text = _person.NationalNo;

            if (_person.DateOfBirth != default(DateTime))
            {
                labelDateOfBirth.Text = _person.DateOfBirth.ToString("yyyy-MM-dd");
            }
            else
            {
                labelDateOfBirth.Text = "N/A";
            }

            labelPhone.Text = _person.Phone ?? "";

          
            if (!string.IsNullOrEmpty(_person.ImagePath))
            {
                pictureBox1.ImageLocation = _person.ImagePath;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }
        private void EditPersonlink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var frm = new frmAdd_Update_Person(_person.PersonID);
            frm.SaveClicked += Frm_SaveClicked;
            frm.ShowDialog(this);
        }
        public event EventHandler<PersonSavedEventArgs> PersonUpdated;
        private void Frm_SaveClicked(object sender, PersonSavedEventArgs e)
        {
            PersonUpdated?.Invoke(this, e);
        }

    }
}
