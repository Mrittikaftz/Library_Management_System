using LibraryManagementSystemDotNetApi.Models;
using LibraryManagementSystemDotNetApi.Repository.Interface;
using LibraryManagementSystemDotNetApi.Service.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystemDotNetApi.Service.Implementation
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Book>> GetBooksAsync() => _repository.GetAllAsync();
        public Task<Book> GetBookAsync(string id) => _repository.GetByIdAsync(id);
        public Task AddBookAsync(Book book) => _repository.CreateAsync(book);
        public Task UpdateBookAsync(string id, Book book) => _repository.UpdateAsync(id, book);
        public Task DeleteBookAsync(string id) => _repository.DeleteAsync(id);
    }
}
