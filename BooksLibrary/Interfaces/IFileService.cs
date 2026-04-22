namespace BooksLibrary.Interfaces
{
    public interface IFileService<T>
    {
        T Read(FileInfo file);
        FileInfo Write(T data);
    }
}
