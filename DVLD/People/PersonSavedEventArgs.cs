using DvldBusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD
{
    public class PersonSavedEventArgs : EventArgs
    {
        public clsPerson Person { get; }   

        public PersonSavedEventArgs(clsPerson person)
        {
            Person = person;
        }
    }
}
