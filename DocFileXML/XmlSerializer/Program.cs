using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;


namespace XmlSerializer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> l = new List<Book>
            {
                new Book{ISBN = "9831123212", Title = "A Programmer's Guide to ADO .Net using C#", Author = "Mahesh Chand", Price = 44.99f, YearPublished = 2002 },
                new Book{ISBN = "9781484234",Title = "Pro Entity Framework Core 1",Author = "Adam Freeman",Price = 44.99f,YearPublished = 2018}
            };

            SaveToXmlFile(l);
        }

        private static void SaveToXmlFile(List<Book> books)
        {
            var serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<Book>));
            using (var writer = new StreamWriter("books.xml"))
            {
                serializer.Serialize(writer, books, null);
                writer.Close();
            }

        }
    }
}
