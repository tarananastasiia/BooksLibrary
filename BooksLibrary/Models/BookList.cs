using System.Xml.Serialization;

namespace BooksLibrary.Models
{
    [XmlRoot("Books")]
    public class BookList
    {
        [XmlElement("Book")]
        public List<Book> Items { get; set; }
    }
}
