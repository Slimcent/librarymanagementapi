using System;

namespace Library.Entities.Entities.DTO
{
    public class BookSummaryResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public DateTime PublishedOn { get; set; }
        public string ISBN { get; set; }
        public string Category { get; set; }
    }
}