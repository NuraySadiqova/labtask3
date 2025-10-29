using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabTask12
{
    internal class Book
    {
        public  string Name {  get; set; }
        public string Author {  get; set; }
        public Book(string name, string author)
        {
            Name = name;
            Author = author;
        }
    }
}
