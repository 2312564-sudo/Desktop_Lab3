using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XmlSerializer
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public float Price { get; set; }
        public int YearPublished { get; set; }

        // Constructor mặc định (bắt buộc cho XML Serialization)
        public Book() { }
    }
}
