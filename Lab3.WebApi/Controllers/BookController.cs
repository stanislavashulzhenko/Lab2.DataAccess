using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WebApi.Controllers
{        
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : Controller
    {

        private LibraryDbContext _db;
        public BookController()
        {
            _db = new LibraryDbContext();
        }

        [HttpGet]
        public Book[] GetBooks()
        {
            return _db.Books
                .Include(b => b.Library)
                .Include(b => b.Publisher)
                .ToArray();
        }

        [HttpGet("{id}")]
        public Book GetBook(int id)
        {
            var data = _db.Books.FirstOrDefault(b => b.Id == id);
            return data;
        }

        [HttpPost]
        public void Post([FromBody] Book book)
        {
            _db.Books.Add(book);
            try
            {
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message, ex);
            }
        }

        [HttpDelete("{id}")]
        public void DeleteBook(int id)
        {
            var book = _db.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _db.Books.Remove(book);
                _db.SaveChanges();
            }
        }

        [HttpPut("{id}")]
        public void UpdateBook(int id, [FromBody] Book book)
        {
            var existing = _db.Books.FirstOrDefault(b => b.Id == id);
            if (existing != null)
            {
                existing.Name = book.Name;
                existing.Author = book.Author;
                existing.PageCount = book.PageCount;
                _db.SaveChanges();
            }
        }

        [HttpGet("search")]
        public Book[] SearchBooks(string? name, string? author, int? minPages, int? maxPages)
        {
            var query = _db.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(b => b.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b => b.Author.Contains(author));
            if (minPages != null)
                query = query.Where(b => b.PageCount >= minPages);
            if (maxPages != null)
                query = query.Where(b => b.PageCount <= maxPages);

            return query.ToArray();
        }
    }
}
