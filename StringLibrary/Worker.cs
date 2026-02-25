using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanLibrary
{
    public class Worker : Person
    {
        public string Department { get; set; }
        public string Position { get; set; }

        public Worker(int age, string gender, double height, double weight,
                      string nationality, string religion,
                      string profession, string passportData,
                      string department, string position)
            : base(age, gender, height, weight,
                   nationality, religion,
                   profession, passportData)
        {
            Department = department;
            Position = position;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $", Department: {Department}, Position: {Position}";
        }
    }
}
