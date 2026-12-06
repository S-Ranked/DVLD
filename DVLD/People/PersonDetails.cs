// file: People\PersonDetails.cs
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
    public partial class PersonDetails : Form
    {
       

        public PersonDetails(int personID)
        {
            InitializeComponent();
            clsPerson person = clsPerson.FindPersonByID(personID);  
            ctrlPersonInfo1.SetPerson(person);
            ctrlPersonInfo1.PersonUpdated += OnSaveClicked;
        }
        private void OnSaveClicked(object sender, PersonSavedEventArgs e)
        {
            var updatedPerson = e.Person;
            ctrlPersonInfo1.SetPerson(updatedPerson);
        }


    }
}