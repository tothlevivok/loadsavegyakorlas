using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication3.Model;

namespace AvaloniaApplication3.Persistance
{
    public  interface IDataAccess
    {
        Task Save(string path, Person onePeople);
        Task<Person> Load(string path);
    }
}
