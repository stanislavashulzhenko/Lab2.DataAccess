using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Lab2.DataAccess.Services;
using Lab4.WpfLibraries.ViewModels;
using System.Windows;

namespace Lab4.WpfLibraries 
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var dbContext = new LibraryDbContext();
            ILibraryRepository repository = new LibraryRepositoryService(dbContext);
            IPublisherRepository publisherRepository = new PublisherRepositoryService(dbContext);
            var viewModel = new LibraryListViewModel(repository, publisherRepository);


            var window = new MainWindow { DataContext = viewModel };
            window.Show();

            viewModel.LoadLibraries();
        }
    }
}
