namespace Videoteca.Domain.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Director { get; set; } = string.Empty;
        public int TotalStock { get; set; }
        public int AvailableStock { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}