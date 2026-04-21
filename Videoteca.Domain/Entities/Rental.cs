namespace Videoteca.Domain.Entities
{
    public class Rental
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int MovieId { get; set; }
        public DateTime RentedAt { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string Status { get; set; } = "Active";

        public Client Client { get; set; } = null!;
        public Movie Movie { get; set; } = null!;
        public Penalty? Penalty { get; set; }
    }
}