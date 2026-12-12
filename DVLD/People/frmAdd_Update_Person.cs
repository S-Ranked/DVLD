using DVLD.Properties;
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
using DVLD;
using System.IO;
namespace DVLD
{
    public partial class frmAdd_Update_Person : Form
    {
        public enum ImageState
        {
            None,
            Changed,
            Removed
        }
        private ImageState _ImageState = ImageState.None;
        private string _PendingImagePath = string.Empty;
        private string _PeopleImagesPath = "C:\\DVLD-People-Image";
        
        private clsPerson _person;
        public frmAdd_Update_Person()
        {
            InitializeComponent();
            DateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            DateOfBirth.MinDate = DateTime.Today.AddYears(-80);
            _person = new clsPerson();
        }
        public frmAdd_Update_Person(int personID)
        {
            InitializeComponent();
            DateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            DateOfBirth.MinDate = DateTime.Today.AddYears(-80);
            _person = clsPerson.FindPersonByID(personID);
            textNational.Text = _person.NationalNo;
            textFirst.Text = _person.FirstName;
            textSecond.Text = _person.SecondName;
            textThird.Text = _person.ThirdName;
            textLast.Text = _person.LastName;
            DateOfBirth.Value = _person.DateOfBirth;
            if (_person.Gender == 0)
                RbtnMale.Checked = true;
            else
                RbtnFemale.Checked = true;
            txtAddress.Text = _person.Address;
            textPhone.Text = _person.Phone;
            textEmail.Text = _person.Email;
            pictureBox1.ImageLocation = _person.ImagePath;
        
          
        }
        public event EventHandler<PersonSavedEventArgs> SaveClicked;
        public static event EventHandler ButtonSaveClicked;
        private void RefreshImage()
        {
            if (_person == null || pictureBox1 == null) return;

            if (_ImageState == ImageState.Changed)
                pictureBox1.ImageLocation = _PendingImagePath;
            else if (_ImageState == ImageState.Removed || string.IsNullOrEmpty(_person.ImagePath))
                pictureBox1.Image = RbtnMale.Checked ? Properties.Resources.Male : Properties.Resources.Female;
            else
                pictureBox1.ImageLocation = _person.ImagePath;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string OldImagePath = _person.ImagePath;
            string copiedPath = null;

            if (_ImageState == ImageState.Changed)
            {


                if (!string.IsNullOrEmpty(_PendingImagePath))
                {
                    Directory.CreateDirectory(_PeopleImagesPath);
                    string fileName = Guid.NewGuid() + Path.GetExtension(_PendingImagePath);
                    copiedPath = Path.Combine(_PeopleImagesPath, fileName);
                    try
                    {
                        File.Copy(_PendingImagePath, copiedPath);
                    }
                    catch (IOException ex)   
                    {
                        MessageBox.Show("Could not copy the image: " + ex.Message);
                        return;
                    }
                    _person.ImagePath = copiedPath;
                }
            }
            else if (_ImageState == ImageState.Removed)
            {
                _person.ImagePath = string.Empty;
            }

            _person.NationalNo = textNational.Text;
            _person.FirstName = textFirst.Text;
            _person.SecondName = textSecond.Text;
            _person.ThirdName = textThird.Text;
            _person.LastName = textLast.Text;
            _person.DateOfBirth = DateOfBirth.Value;
            if (RbtnMale.Checked)
                _person.Gender = 0;
            else
                _person.Gender = 1;
            _person.Address = txtAddress.Text;
            _person.Phone = textPhone.Text;
            _person.Email = textEmail.Text;
            _person.NationalityCountryID = (int)cbCountry.SelectedValue;

            if (_person.Save())
            {
               
                if (_ImageState != ImageState.None && !string.IsNullOrEmpty(OldImagePath) && OldImagePath.StartsWith(_PeopleImagesPath))
                {
                        try
                        {
                         File.Delete(OldImagePath);
                        }
                        catch (IOException ex)
                        {
                            MessageBox.Show("Directory Not Found: " + ex.Message);
                            return;
                        }
                    
                }
                
                _ImageState = ImageState.None;
                _PendingImagePath = string.Empty;

                ButtonSaveClicked?.Invoke(this, EventArgs.Empty);
                SaveClicked?.Invoke(this, new PersonSavedEventArgs(_person));

                MessageBox.Show("saved");
            }
            else
            {
                if (copiedPath != null)
                    File.Delete(copiedPath);
                MessageBox.Show("failed");
            }
        }
        private void AddEditPerson_Load(object sender, EventArgs e)
        {
            RefreshImage();
            cbCountry.DataSource = clsPerson.GetAllCountries();
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryID";
            if (_person.PersonID == -1)
                cbCountry.SelectedValue = clsPerson.GetDefaultCountry("Jordan");
            else
                cbCountry.SelectedValue = _person.NationalityCountryID;

            DateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            DateOfBirth.MinDate = DateTime.Today.AddYears(-80);


        }
        private void RbtnMale_CheckedChanged(object sender, EventArgs e)
        {
            RefreshImage();
        }
        private void RbtnFemale_CheckedChanged(object sender, EventArgs e)
        {
            RefreshImage();
        }
        private void lblSetImage_LinkClicked(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.Title = "Set Image";
            openFileDialog1.Filter = "Image Files (*.png;*.jpg;*.gif;*.bmp)|*.png;*.jpg;*.gif;*.bmp|All Files (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                _PendingImagePath = openFileDialog1.FileName;
                _ImageState = ImageState.Changed;
                RefreshImage();
            }
        }
        private void lblRemove_LinkClicked(object sender, EventArgs e)
        {
            _PendingImagePath = string.Empty;
            _ImageState = ImageState.Removed;
            RefreshImage();

        }

        private void OnNationalNoValidating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textNational.Text) || clsPerson.IsNationalNoExists(textNational.Text, _person.PersonID))
            {
                errorProvider1.SetError(textNational, "National Number is required");
                e.Cancel = true;
            }


        }
        private void OnFirstNameValidating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textFirst.Text))
            {
                errorProvider1.SetError(textFirst, "First Name should have a value");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(textFirst, "");
            }

            
        }
        private void OnSecondNameValidating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textSecond.Text))
            {
                errorProvider1.SetError(textSecond, "Second Name should have a value");
                e.Cancel = true;
            }

            
        }
        private void OnLastNameValidating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textLast.Text))
            {
                errorProvider1.SetError(textLast, "Last Name should have a value");
                e.Cancel = true;
            }

            
        }
        private void OnPhoneValidating(object sender, CancelEventArgs e)
        {
            if (!clsPerson.IsNumber(textPhone.Text))
            {
                errorProvider1.SetError(textPhone, "This phone number has Letters");
                e.Cancel = true;
            }

        }

        
    }
}








