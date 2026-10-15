
using Lab2.DataAccess;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Lab2.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new LibraryDbContext();

            var library = db.Libraries
                .Include(l => l.Books)
                .ThenInclude(b => b.Publisher)
                .FirstOrDefault(l => l.Name.StartsWith("R"));

            if (library != null)
            {
                WriteLine(library.Name);

                foreach (var book in library.Books)
                {
                    WriteLine(book.Name + " " + book.Author + " " + book.PageCount + " " + book.Publisher.Name);
                }
            }

            var libraries = db.Libraries
                .Where(l => l.Address.Contains("4"));

            foreach (var lib in libraries)
            {
                WriteLine(lib.Name + " " + lib.Address);
            }


            // ADD record

            //var library2 = new Library
            //{
            //    Name = "Riga Central Library",
            //    Address = "Brivibas iela 49",
            //     Website = "www.rigacentralibrary.lv"
            //};

            //db.Add(library2);
            //db.SaveChanges();

            //var library2 = new Library
            //{
            //    Name = "Tallinn Central Library",
            //    Address = "Estonia pst 8",
            //    Website = "www.tallinncentrallibrary.ee"
            //};

            //db.Add(library2);
            //db.SaveChanges();

            //var library2 = new Library
            //{
            //    Name = "Helsinki Central Library",
            //    Address = "Toolonlahdenkatu 4",
            //    Website = "www.helsinkicentrallibrary.fi"
            //};

            //db.Add(library2);
            //db.SaveChanges();


            // DELETE record

            //var libraryToDelete = db.Libraries
            //    .FirstOrDefault(l => l.Id == 1);

            //if (libraryToDelete != null)
            //{
            //    db.Remove(libraryToDelete);
            //    db.SaveChanges();
            //}


            // UPDATE record

            //var libraryToUpdate = db.Libraries
            //    .FirstOrDefault(l => l.Id == 1);

            //if (libraryToUpdate != null)
            //{
            //    libraryToUpdate.Address = "Brivibas iela 14";
            //    db.SaveChanges();
            //}

        }

        static void WriteLine(string s)
        {
            System.Console.WriteLine(s);
        }
    }
}
