using DVLD_Buisness;
using DVLD_DataAccessLayer;
using System;
using System.Data;

namespace DVLD_BusinessLayer
{
    public class clsPerson
    {
        
        private enum enMode { AddNew = 1, Update = 2};
        private enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }
        }
        public byte Gendor { get; set; }
        public int NationalCountryID { get; set; }
        public clsCountry CountryInfo;
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        private string _ImagePath;

        public string ImagePath
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }


        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.Gendor = 0;
            this.DateOfBirth = DateTime.Now;
            this.Email = "";
            this.Phone = "";
            this.NationalCountryID = -1;
            this.NationalNo = "";
            this.ImagePath = "";
            string NationalityName = "";


            Mode = enMode.AddNew;
        }
        private clsPerson(int ID, string NationalNumber, string FirstName, string SecondName, string ThirdName, string LastName,
                          byte Gendor , int NationalCountryID, string Phone, string Email,string ImagePath, DateTime DateOfBirth)
        {
            this.PersonID = ID;
            this.NationalNo = NationalNumber;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.Gendor = Gendor;
            this.NationalCountryID = NationalCountryID;
            this.Phone = Phone;
            this.Email = Email;
            this.DateOfBirth = DateOfBirth;
            this.CountryInfo = clsCountry.Find(NationalCountryID);

            Mode = enMode.Update;
        }

        private bool _AddNewPerson()
        {
            //call DataAccess Layer 

            this.PersonID = clsPeopleDataAccessLayer.AddNewPerson(
                this.NationalNo,this.FirstName, this.SecondName, this.ThirdName,
                this.LastName,this.Gendor,this.NationalCountryID,this.Phone,this.Email,this.DateOfBirth,
                this.Address,this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            //call DataAccess Layer 

            return clsPeopleDataAccessLayer.UpdatePerson(
                 this.PersonID, this.FirstName, this.SecondName, this.ThirdName,
                this.LastName, this.NationalNo, this.DateOfBirth, this.Gendor, this.Address, this.Phone,
                this.Email,this.NationalCountryID,this.ImagePath);
        }

        public static clsPerson Find(int PersonID)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", NationalNo = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            byte Gendor = 0;

            bool IsFound = clsPeopleDataAccessLayer.GetPersonInfoByID
                                (
                                    PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                                    ref NationalNo,ref Address, ref Gendor, ref Phone, ref NationalityCountryID,
                                    ref Email, ref DateOfBirth, ref ImagePath

                                );

            if (IsFound)
                //we return new object of that person with the right data
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                            Gendor, NationalityCountryID, Phone, Email, ImagePath , DateOfBirth);
            else
                return null;
        }

        public static clsPerson Find(string NationalNumber)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", NationalNo = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now; int PersonID = -1;
            int NationalityCountryID = -1;
            byte Gendor = 0;

            bool IsFound = clsPeopleDataAccessLayer.GetPersonInfoByNationalNo
                                (
                                    ref NationalNumber, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                                    ref PersonID, ref Address, ref Gendor, ref Phone, ref NationalityCountryID,
                                    ref Email, ref DateOfBirth, ref ImagePath

                                );

            if (IsFound)
                //we return new object of that person with the right data
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                            Gendor, NationalityCountryID, Phone, Email, ImagePath, DateOfBirth);
            else
                return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePerson();

            }

            return false;
        }

        public static DataTable GetAllPeople()
        {
            return clsPeopleDataAccessLayer.GetAllPeople();
        }

        public static bool DeletePerson(int ID)
        {
            return clsPeopleDataAccessLayer.DeletePerson(ID);
        }

        public static bool isPersonExist(int ID)
        {
            return clsPeopleDataAccessLayer.IsPersonExist(ID);
        }

        public static bool isPersonExist(string NationlNo)
        {
            return clsPeopleDataAccessLayer.IsPersonExist(NationlNo);
        }


    }// class end
}
