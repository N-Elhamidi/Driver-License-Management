using DVLD_DataAccess;
using System;
using System.Data;


namespace DVLD_Business
{
    public class clsUser
    {
        public enum enMode  {Add=1,Update};

        private enMode _Mode;

        public int UserID { get; set;  }
        public string Username { get; set; }
        public int PersonID { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public clsPerson PersonInfo { get; set; }

        public clsUser()
        {
            this._Mode = enMode.Add;
            this.UserID = -1;
            this.PersonID = -1;
            this.Username = "";
            this.Password = "";
            this.IsActive = false;
        }

        private clsUser(int UserID,int PersonID, string Username,string Password,bool IsActive)
        {
            this._Mode = enMode.Update;
            this.UserID = UserID;
            this.PersonID =PersonID;
            this.Username =Username;
            this.Password = Password;
            this.IsActive = IsActive;
            PersonInfo = clsPerson.Find(PersonID);
        }

        private bool _AddNewUser()
        {
           this.UserID = clsUserData.AddNewUser(this.PersonID,this.Username,this.Password,this.IsActive);

            return this.UserID != -1;
           
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.Username,this.Password, this.IsActive);
        }

        public bool Save()
        {
            switch (this._Mode)
            {
                case enMode.Add:
                {
                        if (this._AddNewUser())
                        {
                            this._Mode = enMode.Update;
                            this.PersonInfo = clsPerson.Find(this.PersonID);
                            return true;
                        }
                        return false;
                }
                case enMode.Update:
                {
                        return this._UpdateUser();
                }

            }

            return false;
        }

        public bool ChangePassword(string NewPassword)
        {
            if(this._Mode!=enMode.Update)
            {
                return false;
            }
            if(clsUserData.ChangePassword(this.Username, NewPassword))
            {
                this.Password = NewPassword;
                return true;
            }

            return false;

        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static clsUser FindUser(int UserID)
        {
            int PersonID = -1;
            string Username = "";
            string Password = "";
            bool IsActive = false;

            if (clsUserData.FindUserByUserID(UserID,ref PersonID,ref Username,ref Password,ref IsActive))
            {
                return new clsUser(UserID,PersonID,Username,Password,IsActive);
            }

            return null;
        }

        public static clsUser FindUser(string Username)
        {
            int PersonID = -1;
            int UserID = -1;
            string Password = "";
            bool IsActive = false;

            if (clsUserData.FindUserByUsername(Username,ref UserID,ref PersonID,ref Password,ref IsActive))
            {
                return new clsUser(UserID, PersonID, Username, Password, IsActive);
            }

            return null;
        }

        public static clsUser FindUserByUsernameAndPassword(string Username, string Password)
        {
            int PersonID = -1;
            int UserID = -1;
            bool IsActive = false;

            if(clsUserData.FindUserByUsernameAndPassword(Username,Password,ref UserID,ref PersonID,ref IsActive))
            {
                return new clsUser(UserID, PersonID, Username, Password, IsActive);
            }

            return null;
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static bool DeleteUser(string Username)
        {
            return clsUserData.DeleteUser(Username);
        }

        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }

        public static bool IsUserExist(string Username)
        {
            return clsUserData.IsUserExist(Username);
        }

        public static bool IsUserExistByPersonID(int PersonID)
        {
            return clsUserData.IsUserExistByPersonID(PersonID);
        }

    }
}
