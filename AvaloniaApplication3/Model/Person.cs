using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication3.Model
{
    public class Person
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string FavouriteColor { get; set; }
        public Person(string name, string email, int age, string gender, string favouriteColor)
        {
            Name = name;
            Email = email;
            Age = age;
            Gender = gender;
            FavouriteColor = favouriteColor;
        }

        public override string ToString()
        {
            return $"{Name};{Email};{Age};{Gender};{FavouriteColor}";
        }
    }
}
