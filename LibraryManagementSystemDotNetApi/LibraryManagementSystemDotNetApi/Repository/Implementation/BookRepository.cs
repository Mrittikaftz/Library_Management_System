using LibraryManagementSystemDotNetApi.Models;
using LibraryManagementSystemDotNetApi.Repository.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystemDotNetApi.Repository.Implementation
{
    public class BookRepository : IBookRepository
    {
        private readonly IMongoCollection<Book> _books;

        public BookRepository(IOptions<MongoSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _books = database.GetCollection<Book>("Books");
        }

        public Task<List<Book>> GetAllAsync() {
            var Book= _books.Find(_ => true).ToListAsync();
            return Book;
        }
       
        public async Task<Book> GetByIdAsync(string id) => await _books.Find(b => b.Id == id).FirstOrDefaultAsync();
      
        public async Task CreateAsync(Book book) => await _books.InsertOneAsync(book);
        public async Task UpdateAsync(string id, Book book) => await _books.ReplaceOneAsync(b => b.Id == id, book);
        public async Task DeleteAsync(string id) => await _books.DeleteOneAsync(b => b.Id == id);
        
    }
}
