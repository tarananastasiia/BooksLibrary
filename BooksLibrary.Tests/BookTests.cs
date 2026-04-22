using BooksLibrary.Interfaces;
using BooksLibrary.Models;
using BooksLibrary.Services;
using Moq;
using System.Xml.Serialization;

namespace BooksLibrary.Tests
{
    [TestClass]
    public class BookServiceTests
    {
        private Mock<IFileService<BookList>> _fileServiceMock;
        private BookService _service;

        [TestInitialize]
        public void Setup()
        {
            _fileServiceMock = new Mock<IFileService<BookList>>();
            _service = new BookService(_fileServiceMock.Object);
        }

        private byte[] CreateXmlBytes(List<Book> books)
        {
            var bookList = new BookList { Items = books };

            var serializer = new XmlSerializer(typeof(BookList));

            using var stream = new MemoryStream();
            serializer.Serialize(stream, bookList);

            return stream.ToArray();
        }

        [TestMethod]
        public void LoadAllBooksFromFile_ShouldLoadBooksCorrectly()
        {
            var books = new List<Book>
            {
                new Book { Title = "A", Author = "Author1" },
                new Book { Title = "B", Author = "Author2" }
            };

            var bytes = CreateXmlBytes(books);
            var result = _service.LoadAllBooksFromBytes(bytes);

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("A", result[0].Title);
        }

        [TestMethod]
        public void AddBook_ShouldReturnTrue_AndAddBook()
        {
            var book = new Book { Title = "New Book", Author = "Author" };
            var result = _service.AddBook(book);

            Assert.IsTrue(result);

            var sorted = _service.SortBooks();
            Assert.AreEqual(1, sorted.Count);
        }

        [TestMethod]
        public void SortBooks_ShouldSortByAuthorThenTitle()
        {
            _service.AddBook(new Book { Title = "C", Author = "B" });
            _service.AddBook(new Book { Title = "A", Author = "A" });
            _service.AddBook(new Book { Title = "B", Author = "A" });

            var result = _service.SortBooks();

            Assert.AreEqual("A", result[0].Author);
            Assert.AreEqual("A", result[0].Title);

            Assert.AreEqual("A", result[1].Author);
            Assert.AreEqual("B", result[1].Title);

            Assert.AreEqual("B", result[2].Author);
            Assert.AreEqual("C", result[2].Title);
        }

        [TestMethod]
        public void GetBooksByTitle_ShouldReturnMatchingBooks()
        {
            _service.AddBook(new Book { Title = "Clean Code", Author = "Robert" });
            _service.AddBook(new Book { Title = "Code Complete", Author = "Steve" });

            var result = _service.GetBooksByTitle("code");

            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void SaveBooksToXmlBytes_ShouldReturnValidXml()
        {
            _service.AddBook(new Book { Title = "Test", Author = "Author" });

            var bytes = _service.GetXmlContent();

            var serializer = new XmlSerializer(typeof(BookList));

            using var stream = new MemoryStream(bytes);
            var result = (BookList)serializer.Deserialize(stream);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual("Test", result.Items[0].Title);
        }

        [TestMethod]
        public void LoadAllBooksFromFile_ShouldLoadBooksIntoMemory()
        {
            var file = new FileInfo("test.xml");

            var expectedBooks = new List<Book>
            {
                new Book { Title = "Book1", Author = "Author1" },
                new Book { Title = "Book2", Author = "Author2" }
            };

            _fileServiceMock
                .Setup(x => x.Read(file))
                .Returns(new BookList { Items = expectedBooks });

            var result = _service.LoadAllBooksFromFile(file);

            Assert.AreEqual(2, result.Count);
            CollectionAssert.AreEqual(expectedBooks, result);
        }

        [TestMethod]
        public void LoadAllBooksFromFile_ShouldReturnEmptyList_WhenItemsIsNull()
        {
            var file = new FileInfo("test.xml");

            _fileServiceMock
                .Setup(x => x.Read(file))
                .Returns(new BookList { Items = null });

            var result = _service.LoadAllBooksFromFile(file);

            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void SaveBooksToFile_ShouldCallWriteAndReturnFile()
        {
            var expectedFile = new FileInfo("output.xml");

            _fileServiceMock
                .Setup(x => x.Write(It.IsAny<BookList>()))
                .Returns(expectedFile);

            _service.AddBook(new Book { Title = "Test", Author = "Author" });

            var result = _service.SaveBooksToFile();

            Assert.AreEqual(expectedFile, result);

            _fileServiceMock.Verify(x =>
                x.Write(It.Is<BookList>(b => b.Items.Count == 1)),
                Times.Once);
        }

        [TestMethod]
        public void SaveBooksToFile_ShouldPassCorrectBooks()
        {
            BookList captured = null;

            _fileServiceMock
                .Setup(x => x.Write(It.IsAny<BookList>()))
                .Callback<BookList>((b) => captured = b)
                .Returns(new FileInfo("output.xml"));

            var book = new Book { Title = "DDD", Author = "Evans" };
            _service.AddBook(book);

            _service.SaveBooksToFile();

            Assert.IsNotNull(captured);
            Assert.AreEqual(1, captured.Items.Count);
            Assert.AreEqual("DDD", captured.Items[0].Title);
        }
    }
}
