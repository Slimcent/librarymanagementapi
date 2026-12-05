using System;

namespace Library.Entities.Entities.DTO
{
    public class BorrowBookRequest
    {
        public Guid BookId { get; set; }
        public string UserId { get; set; }
        public DateTime BorrowedOn { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
    }
}