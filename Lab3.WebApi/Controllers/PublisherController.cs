using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublisherController : ControllerBase
    {
        private LibraryDbContext _db;
        public PublisherController()
        {
            _db = new LibraryDbContext();
        }

        [HttpGet]
        public Publisher[] GetPublishers()
        {
            return _db.Publishers.ToArray();
        }

        [HttpGet("{id}")]
        public ActionResult<Publisher> GetPublisher(int id)
        {
            var publisher = _db.Publishers.FirstOrDefault(p => p.Id == id);
            if (publisher == null)
                return NotFound();
            return publisher;
        }

        [HttpPost]
        public ActionResult Post([FromBody] Publisher publisher)
        {
            publisher.Books = new List<Book>();
            _db.Publishers.Add(publisher);
            _db.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult UpdatePublisher(int id, [FromBody] Publisher publisher)
        {
            var existing = _db.Publishers.FirstOrDefault(p => p.Id == id);
            if (existing == null)
                return NotFound();

            existing.Name = publisher.Name;
            existing.Address = publisher.Address;
            _db.SaveChanges();
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult DeletePublisher(int id)
        {
            var publisher = _db.Publishers
                .Include(p => p.Books)
                .FirstOrDefault(p => p.Id == id);
            if (publisher == null)
                return NotFound();

            _db.Publishers.Remove(publisher);
            _db.SaveChanges();
            return Ok();
        }

        [HttpGet("{id}/books")]
        public ActionResult<Book[]> GetPublisherBooks(int id)
        {
            if (!_db.Publishers.Any(p => p.Id == id))
                return NotFound();

            return _db.Books.Where(b => b.Publisher.Id == id).ToArray();
        }

        [HttpGet("search")]
        public Publisher[] SearchPublishers(string? name, string? address)
        {
            var query = _db.Publishers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(address))
                query = query.Where(p => p.Address.Contains(address));

            return query.ToArray();
        }
    }
}