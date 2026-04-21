namespace Videoteca.Domain.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public User User { get; set; } = null!;
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}