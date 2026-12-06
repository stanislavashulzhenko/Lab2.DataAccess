namespace Lab2.DataAccess
{
    public class LibrarySearchCriteria
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Website { get; set; }
        public Publisher? Publisher { get; set; }
        public bool OnlyThickBooks { get; set; }
    }
}