using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication3.Model;

namespace AvaloniaApplication3.Persistance
{
    public class TextDataAccess : IDataAccess
    {
        public async Task<Person> Load(string path)
        {
            Person p = null;
            using(StreamReader reader = new StreamReader(path))
            {
                try
                {
                    string line = await reader.ReadLineAsync();
                    string[] data = line.Split(';');
                    p = new Person(data[0], data[1], int.Parse(data[2]), data[3], data[4]);
                    
                }
                catch (Exception e)
                {
                    
                }
            }
            return p;
        }

        public async Task Save(string path, Person onePeople)
        {
            using(StreamWriter writer = new StreamWriter(path))
            {
                try
                {
                    string line = onePeople.ToString();
                    await writer.WriteLineAsync(line);
                }
                catch (Exception e)
                {

                }
            }
        }
    }
}
