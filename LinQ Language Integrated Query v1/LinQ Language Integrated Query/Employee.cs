using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinQ_Language_Integrated_Query
{
    class Customer
    {
        private int _ID;

        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private int _Salary;

        public int Salary
        {
            get { return _Salary; }
            set { _Salary = value; }
        }
    }

    class Book
    {
        private int _Id;

        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        private string _Title;

        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _Author;

        public string Author
        {
            get { return _Author; }
            set { _Author = value; }
        }

    }

    class Phones
    {
        private int _Number;

        public int Number
        {
            get { return _Number; }
            set { _Number = value; }
        }

        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
        }

    }

    class Employee
    {

        public Employee()
        {
            _Sons = new string[] { };
        }

        private string[] _Sons;

        public string[] Sons
        {
            get { return _Sons; }
            set { _Sons = value; }
        }

        private int _Number;

        public int Number
        {
            get { return _Number; }
            set { _Number = value; }
        }

        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _City;

        public string City
        {
            get { return _City; }
            set { _City = value; }
        }

        private int _Salary;

        public int Salary
        {
            get { return _Salary; }
            set { _Salary = value; }
        }

    }
}
