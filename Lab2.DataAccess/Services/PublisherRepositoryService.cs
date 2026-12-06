using Lab2.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2.DataAccess.Services
{
    public class PublisherRepositoryService : IPublisherRepository
    {
        private readonly LibraryDbContext _dbContext;

        public PublisherRepositoryService(LibraryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Publisher> GetAll()
        {
            return _dbContext.Publishers.OrderBy(p => p.Name).ToList();
        }
    }
}