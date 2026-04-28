using System;
using System.Collections.Generic;
using System.Text;

namespace SectionBQuestion2.Helpers
{
    internal class CitizenProfile
    {
        public string FullName { get; set; }
        public string IdNumber { get; set; }
        public int Age { get; set; }
        public string CitizenshipStatus { get; set; }
        public CitizenProfile() { }

        public CitizenProfile(string fullName, string idNumber, int age, string citizenshipStatus)
        {
            FullName = fullName;
            IdNumber = idNumber;
            Age = age;
            CitizenshipStatus = citizenshipStatus;
        }
    }
}
