using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanLibrary
{
    public class Student : Person
    {
        public string RecordBookNumber { get; set; }
        public string Group { get; set; }

        public Student(int age, string gender, double height, double weight,
                       string nationality, string religion,
                       string profession, string passportData,
                       string recordBookNumber, string group)
            : base(age, gender, height, weight,
                   nationality, religion,
                   profession, passportData)
        {
            RecordBookNumber = recordBookNumber;
            Group = group;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $", Zalikova: {RecordBookNumber}, Group: {Group}";
        }
    }
}
