namespace Videoteca.Web.Models
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Year { get; set; }
        public string Director { get; set; } = "";
        public int TotalStock { get; set; }
        public int AvailableStock { get; set; }
    }

    public class MovieForm
    {
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Year { get; set; } = 2024;
        public string Director { get; set; } = "";
        public int TotalStock { get; set; } = 1;
    }
}