//using System;
//using System.Collections.Generic;
//using System.Text;

namespace Lab2.DataAccess.Interfaces
{
    public interface ILibraryRepository
    {
        IEnumerable<Library> GetAll();
        Library? GetById(int id);
        int Add(Library library);
        void Update(Library library);
        void Delete(int id);
        IEnumerable<Book> GetBooksByLibraryId(int libraryId);

        // indiv


        IEnumerable<Library> Search(LibrarySearchCriteria criteria);
    }
}
