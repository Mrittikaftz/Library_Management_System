using LibraryManagementSystemDotNetApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystemDotNetApi.Service.Interface
{
    public interface IBookService
    {
        Task<List<Book>> GetBooksAsync();
        Task<Book> GetBookAsync(string id);
        Task AddBookAsync(Book book);
        Task UpdateBookAsync(string id, Book book);
        Task DeleteBookAsync(string id);
    }
}