using BooksLibrary.Interfaces;
using System.Xml;
using System.Xml.Serialization;

namespace BooksLibrary.Services
{
    public class XmlFileService<T> : IFileService<T>
    {
        private readonly XmlSerializer _serializer;

        public XmlFileService()
        {
            _serializer = new XmlSerializer(typeof(T));
        }

        public T Read(FileInfo file)
        {
            if (file == null || !file.Exists)
                throw new FileNotFoundException("File not found.", file?.FullName);

            using var stream = file.OpenRead();
            return (T)_serializer.Deserialize(stream)!;
        }

        public FileInfo Write(T data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            var filePath = GenerateFilePath();

            var settings = new XmlWriterSettings { Indent = true };

            using var writer = XmlWriter.Create(filePath, settings);
            _serializer.Serialize(writer, data);

            return new FileInfo(filePath);
        }

        private static string GenerateFilePath()
        {
            return Path.Combine(
                Directory.GetCurrentDirectory(),
                $"{typeof(T).Name}_{Guid.NewGuid():N}.xml");
        }
    }
}
