using LibraryManagementSystemDotNetApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystemDotNetApi.Repository.Interface
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(string id);
        Task CreateAsync(Book book);
        Task UpdateAsync(string id, Book book);
        Task DeleteAsync(string id);
    }
}