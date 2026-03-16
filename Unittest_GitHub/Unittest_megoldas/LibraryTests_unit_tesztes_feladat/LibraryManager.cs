namespace LibraryLibrary
{
    public class Book
    {
        public string? Isbn { get; set; }
        public string? Title { get; set; }
    }

    public class LibraryManager
    {
        private readonly System.Collections.Generic.List<Book> _books = new();

        public bool AddBook(Book? book)
        {
            if (book == null || string.IsNullOrEmpty(book.Isbn)) return false;
            if (_books.Exists(b => b.Isbn == book.Isbn)) return false;
            _books.Add(book);
            return true;
        }

        public bool RemoveBook(string? isbn)
        {
            if (string.IsNullOrEmpty(isbn)) return false;
            var book = _books.Find(b => b.Isbn == isbn);
            if (book == null) return false;
            _books.Remove(book);
            return true;
        }

        public int GetBookCount() => _books.Count;

        public Book? GetBookByIsbn(string? isbn)
        {
            if (string.IsNullOrEmpty(isbn)) return null;
            return _books.Find(b => b.Isbn == isbn);
        }

        public void ClearLibrary()
        {
            _books.Clear();
        }

        public System.Collections.Generic.IEnumerable<Book> SearchByTitle(string? query)
        {
            if (string.IsNullOrEmpty(query)) return System.Linq.Enumerable.Empty<Book>();
            return _books.FindAll(b => !string.IsNullOrEmpty(b.Title) && b.Title!.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public bool IsEmpty() => _books.Count == 0;

        public bool UpdateBookTitle(string isbn, string newTitle)
        {
            if (string.IsNullOrEmpty(isbn)) return false;
            var book = _books.Find(b => b.Isbn == isbn);
            if (book == null) return false;
            book.Title = newTitle;
            return true;
        }
        public System.Collections.Generic.List<Book> GetAllBooks() => new(_books);

        public Book? GetFirstBook() => _books.Count > 0 ? _books[0] : null;
    }
}
