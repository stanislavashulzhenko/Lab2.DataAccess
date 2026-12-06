using Lab2.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab2.DataAccess.Services
{
    public class LibraryRepositoryService : ILibraryRepository
    {
        private readonly LibraryDbContext _dbContext;

        public LibraryRepositoryService(LibraryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Library> GetAll()
        {
            return _dbContext.Libraries.ToList();
        }

        public Library? GetById(int id)
        {
            return _dbContext.Libraries
                .Include(l => l.Books)
                .ThenInclude(b => b.Publisher)
                .FirstOrDefault(l => l.Id == id);
        }

        public int Add(Library library)
        {
            _dbContext.Libraries.Add(library);
            _dbContext.SaveChanges();
            return library.Id;
        }

        public void Update(Library library)
        {
            var existing = _dbContext.Libraries.FirstOrDefault(l => l.Id == library.Id);
            if (existing == null)
            {
                return;
            }

            existing.Name = library.Name;
            existing.Address = library.Address;
            existing.Website = library.Website;

            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var library = GetById(id);
            if (library == null)
            {
                return;
            }

            _dbContext.Libraries.Remove(library);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Book> GetBooksByLibraryId(int libraryId)
        {
            var library = GetById(libraryId);
            return library?.Books.ToList() ?? new List<Book>();
        }

        public IEnumerable<Library> Search(LibrarySearchCriteria criteria)
        {
            var query = _dbContext.Libraries.AsQueryable();

            if (!string.IsNullOrWhiteSpace(criteria.Name))
            {
                query = query.Where(l => l.Name.Contains(criteria.Name));
            }

            if (!string.IsNullOrWhiteSpace(criteria.Address))
            {
                query = query.Where(l => l.Address.Contains(criteria.Address));
            }

            if (!string.IsNullOrWhiteSpace(criteria.Website))
            {
                query = query.Where(l => l.Website.Contains(criteria.Website));
            }

            if (criteria.Publisher != null)
            {
                var publisherId = criteria.Publisher.Id;
                query = query.Where(l => l.Books!.Any(b => b.Publisher!.Id == publisherId));
            }

            if (criteria.OnlyThickBooks)
            {
                query = query.Where(l => l.Books!.Any(b => b.PageCount > 500));
            }

            return query.ToList();
        }

    }   

}
