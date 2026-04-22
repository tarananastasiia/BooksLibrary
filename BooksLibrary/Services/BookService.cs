using BooksLibrary.Interfaces;
using BooksLibrary.Models;
using System.Xml.Serialization;

namespace BooksLibrary.Services
{
    public class BookService
    {
        private readonly List<Book> _books;
        private readonly IFileService<BookList> _fileService;

        public BookService(IFileService<BookList> fileService)
        {
            _books = new List<Book>();
            _fileService = fileService;
        }

        public List<Book> LoadAllBooksFromBytes(byte[] fileBytes)
        {
            try
            {
                using var stream = new MemoryStream(fileBytes);

                var serializer = new XmlSerializer(typeof(BookList));

                var result = (BookList)serializer.Deserialize(stream);

                _books.Clear();
                _books.AddRange(result?.Items);

                return result?.Items ?? new List<Book>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new List<Book>();
            }
        }

        public bool AddBook(Book book)
        {
            try
            {
                _books.Add(book);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public List<Book> SortBooks()
        {
            return _books.OrderBy(x => x.Author).ThenBy(y => y.Title).ToList();
        }

        public List<Book> GetBooksByTitle(string title)
        {
            return _books.Where(x => x.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public byte[] GetXmlContent()
        {
            var bookList = new BookList
            {
                Items = _books
            };

            var serializer = new XmlSerializer(typeof(BookList));

            using var stream = new MemoryStream();
            serializer.Serialize(stream, bookList);

            return stream.ToArray();
        }

        public List<Book> LoadAllBooksFromFile(FileInfo file)
        {
            try
            {
                var loadedBooks = _fileService.Read(file).Items;

                _books.Clear();
                _books.AddRange(loadedBooks ?? Enumerable.Empty<Book>());

                return _books;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new List<Book>();
            }
        }

        public FileInfo SaveBooksToFile()
        {
            try
            {
                var list = new BookList
                {
                    Items = _books
                };

                var file = _fileService.Write(list);

                return file;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
                return new FileInfo(string.Empty);
            }
        }
    }
}
