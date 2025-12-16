using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication3.Model
{
    public class PersonEventArgs
    {
        public Person person { get; private set; }
        public PersonEventArgs(Person person)
        {
            this.person = person;
        }
    }
}
