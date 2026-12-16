using SchoolReport.Helpers;
using System;

namespace SchoolReport.Model
{
    public class Student : ObservableObject
    {
        private string _register;
        private string _reg;
        private string _firstName;
        private string _lastName;
        private string _fullName;
        private string _gender;
        private Niveau _niveau;
        private Classroom _classroom;
        private string _increase;
        /// End Fields <summary>
        /// End Fields
        public string Register
        {
            get { return _register; }
            set
            {
                if(value == _register) return;
                _register = value;
                OnPropertyChanged();
            }
        }
        //public int Register {
        //    get { return _register; }
        //    set
        //    {
        //        if(value == _register) return;
        //        _register = value;
        //        OnPropertyChanged();
        //    }
        //}
        public string FirstName {
            get { return _firstName; }
            set
            {
                if (value == _firstName) return;
                _firstName = value;
                OnPropertyChanged();
            }
        }
        public string LastName {
            get { return _lastName; }
            set
            {
                if (value == _lastName) return;
                _lastName = value;
                OnPropertyChanged();
            }
        }
        public string FullName {
            get { return _fullName; }
            set {
                if (value == _fullName) return;
                _fullName = value;
                OnPropertyChanged(); 
            }
            //get { return FirstName + " " + LastName; } 
        }
        public string Gender {
            get { return _gender; }
            set
            {
                if (value == _gender) return;
                _gender = value;
                OnPropertyChanged();
            }
        }
        public Niveau Niveau {
            get { return _niveau; }
            set
            {
                if (value == _niveau) return;
                _niveau = value;
                OnPropertyChanged();
            }
        }
        public Classroom Classroom {
            get { return _classroom; }
            set
            {
                if (value == _classroom) return;
                _classroom = value;
                OnPropertyChanged();
            }
        }
        public string Increase {
            get { return _increase; }
            set
            {
                if (value == _increase) return;
                _increase = value;
                OnPropertyChanged();
            }
        }

        public Student() { }
        public Student(string i_register)
        {
            Register = i_register;
        }
        //public override bool Equals(object obj)
        //      {
        //	return this.Register == ((Student)obj).Register;
        //}
        //public override int GetHashCode()
        //{
        //	int IDHashCode = this.Register.GetHashCode();
        //	return IDHashCode;
        //}
    }
}
