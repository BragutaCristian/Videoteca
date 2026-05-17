namespace Videoteca.Application.DTOs
{
    public class RentalDto
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string MovieTitle { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public DateTime RentedAt { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal? PenaltyAmount { get; set; }
    }

    public class CreateRentalDto
    {
        public int ClientId { get; set; }
        public int MovieId { get; set; }
        public int RentalDays { get; set; } = 7;
    }
}