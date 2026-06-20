using OnlineBookStore.Interfaces;
using OnlineBookStore.Models;

namespace OnlineBookStore.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IEnumerable<Book>> GetAllBooks()
        {
            return await _bookRepository.GetAllBooks();
        }

        public async Task<Book?> GetBookById(int id)
        {
            return await _bookRepository.GetBookById(id);
        }

        public async Task AddBook(Book book)
        {
            await _bookRepository.AddBook(book);
        }

        public async Task UpdateBook(int id, Book book)
        {
            var existingBook = await _bookRepository.GetBookById(id);

            if (existingBook == null)
            {
                throw new Exception("Book Not Found");
            }

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.Stock = book.Stock;

            await _bookRepository.UpdateBook(existingBook);
        }

        public async Task DeleteBook(int id)
        {
            var book = await _bookRepository.GetBookById(id);

            if (book == null)
            {
                throw new Exception("Book Not Found");
            }

            await _bookRepository.DeleteBook(book);
        }
    }
}