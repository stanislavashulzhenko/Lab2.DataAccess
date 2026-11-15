using Lab2.DataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private LibraryDbContext _db;
        public LibraryController()
        {
            _db = new LibraryDbContext();
        }

        [HttpGet]
        public Library[] GetLibraries()
        {
            return _db.Libraries.ToArray();
        }

        [HttpGet("{id}")]
        public Library GetLibrary(int id)
        {
            var data = _db.Libraries.FirstOrDefault(l => l.Id == id);
            return data;
        }

        [HttpPost]
        public void Post([FromBody] Library library)
        {
            _db.Libraries.Add(library);
            _db.SaveChanges();
        }

        [HttpDelete("{id}")]
        public void DeleteLibrary(int id)
        {
            var library = _db.Libraries.FirstOrDefault(l => l.Id == id);
            if (library != null)
            {
                _db.Libraries.Remove(library);
                _db.SaveChanges();
            }
        }

        [HttpPut("{id}")]
        public void UpdateLibrary(int id, [FromBody] Library library)
        {
            var existing = _db.Libraries.FirstOrDefault(l => l.Id == id);
            if (existing != null)
            {
                existing.Name = library.Name;
                existing.Address = library.Address;
                existing.Website = library.Website;
                _db.SaveChanges();
            }
        }

        [HttpGet("{id}/books")]
        public ActionResult<Book[]> GetLibraryBooks(int id)
        {
            if (!_db.Libraries.Any(l => l.Id == id))
                return NotFound();

            return _db.Books.Where(b => b.Library.Id == id).ToArray();
        }

        [HttpGet("search")]
        public Library[] SearchLibraries(string? name, string? address)
        {
            var query = _db.Libraries.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(l => l.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(address))
                query = query.Where(l => l.Address.Contains(address));

            return query.ToArray();
        }

    }
}
