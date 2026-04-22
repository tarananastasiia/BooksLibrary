## BooksLibrary

A simple and extensible .NET class library for managing books with XML serialization, file handling, and in-memory operations.

---

## Features

- Add books to an in-memory collection
- Sort books by author and title
- Search books by title (case-insensitive)
- Serialize and deserialize books using XML
- Load books from XML bytes
- Save and load books using file abstraction
- Fully unit tested using MSTest + Moq
- Clean architecture with dependency injection

---

## XmlStructure

The data is stored in XML format using a root `Books` element:

```xml
<Books>
    <Book>
        <Title>Clean Code</Title>
        <Author>Robert Martin</Author>
        <NumberOfPages>450</NumberOfPages>
    </Book>
    <Book>
        <Title>Code Complete</Title>
        <Author>Steve McConnell</Author>
        <NumberOfPages>900</NumberOfPages>
    </Book>
</Books>