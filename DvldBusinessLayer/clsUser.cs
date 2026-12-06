using DvldDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DvldBusinessLayer
{
    public class clsUser
    {
        private enum enMode { Update = 0, AddNew = 1 };
        private enMode Mode = enMode.Update;
        public clsPerson PersonInfo { get; set; } 
        public int UserID { get; set; }
        public string UserName { get; set; } 
        public bool IsActive { get; set; } 

        clsUser()
        {
            this.PersonInfo = null;
            this.UserID = -1;
            this.UserName = " ";
            this.IsActive = false;
            Mode = enMode.AddNew;
        }
        clsUser(clsPerson Person,int UserId,string Username,bool Isactive)
        {
            PersonInfo = Person;
            UserID = UserId;
            UserName = Username;
            IsActive = Isactive;
        }
        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
        public static int Login(string username, string password)
        {
            return clsUserData.GetValidUserID(username, password);
        }
        public static DataTable FilterUsers(string ColumnName, string filterBy)
        {
           return clsUserData.FilterUser(ColumnName,filterBy);
        }

    }
}
