using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanLibrary
{
    public class Person
    {
        public int Age { get; set; }
        public string Gender { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public string Nationality { get; set; }
        public string Religion { get; set; }
        public string Profession { get; set; }
        public string PassportData { get; set; }

        public Person(int age, string gender, double height, double weight,
                      string nationality, string religion,
                      string profession, string passportData)
        {
            Age = age;
            Gender = gender;
            Height = height;
            Weight = weight;
            Nationality = nationality;
            Religion = religion;
            Profession = profession;
            PassportData = passportData;
        }

        public double CalculateBMI()
        {
            return Weight / (Height * Height);
        }

        public virtual string GetInfo()
        {
            return $"Age: {Age}, Gender: {Gender}, Height: {Height}, Weight: {Weight}, " +
                   $"Nationality: {Nationality}, Religion: {Religion}, " +
                   $"Profession: {Profession}, Passport: {PassportData}";
        }
    }
}
