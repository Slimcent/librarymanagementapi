namespace Library.Entities.Entities.DTO
{
    public class BookResponse
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public string Category { get; set; }
        public Author Author { get; set; }
    }
}
