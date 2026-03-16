using Xunit;
using LibraryLibrary;

namespace Library.Tests
{
    public class LibraryTests
    {
        private LibraryManager _manager;

        public LibraryTests() { _manager = new LibraryManager(); }

        [Fact] 
        public void AddBook_ValidBook_ReturnsTrue()
        {
            Assert.True(_manager.AddBook(new Book { Isbn = "123", Title = "Test" }));
        }
        [Fact]
        public void AddBook_NullBook_ReturnsFalse()
        {
            Assert.False(_manager.AddBook(null));
        }

        [Fact] 
        public void RemoveBook_ExistingIsbn_ReturnsTrue()
        {
            _manager.AddBook(new Book { Isbn = "123" });
            Assert.True(_manager.RemoveBook("123"));
        }
        [Fact]
        public void RemoveBook_NonExisting_ReturnsFalse()
        {
            Assert.False(_manager.RemoveBook("999"));
        }
        [Fact]
        public void RemoveBook_EmptyIsbn_ReturnsFalse()
        {
            Assert.False(_manager.RemoveBook(""));
        }

        [Fact] 
        public void GetBookCount_InitiallyZero()
        {
            Assert.Equal(0, _manager.GetBookCount());
        }
        [Fact]
        public void GetBookByIsbn_ExistingIsbn_ReturnsBook()
        {
            var manager = new LibraryManager();
            manager.AddBook(new Book { Isbn = "123", Title = "Cim" });
            Assert.NotNull(manager.GetBookByIsbn("123"));
        }

        [Fact]
        public void ClearLibrary_RemovesAllBooks()
        {
            var manager = new LibraryManager();
            manager.AddBook(new Book { Isbn = "1", Title = "T1" });
            manager.ClearLibrary();
            Assert.Equal(0, manager.GetBookCount());
        }

        [Fact]
        public void SearchByTitle_FindsMatches()
        {
            var manager = new LibraryManager();
            manager.AddBook(new Book { Isbn = "1", Title = "Proba" });
            var results = manager.SearchByTitle("Prob");
            Assert.Single(results);
        }

        [Fact]
        public void IsEmpty_ReturnsTrueWhenNoBooks()
        {
            var manager = new LibraryManager();
            Assert.True(manager.IsEmpty());
        }

        [Fact]
        public void UpdateBookTitle_ExistingBook_UpdatesTitle()
        {
            var manager = new LibraryManager();
            manager.AddBook(new Book { Isbn = "1", Title = "Regi" });
            var res = manager.UpdateBookTitle("1", "Uj");
            Assert.Equal("Uj", manager.GetBookByIsbn("1").Title);
        }
    }
}
