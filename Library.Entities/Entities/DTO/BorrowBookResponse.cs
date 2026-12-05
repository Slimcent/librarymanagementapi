using System;

namespace Library.Entities.Entities.DTO
{
    public class BorrowBookResponse
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public string UserId { get; set; }
        public DateTime BorrowedOn { get; set; }
        public DateTime DueDate { get; set; }
    }
}