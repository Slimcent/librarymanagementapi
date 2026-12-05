using Library.Entities.Entities.Interfaces;
using System;

namespace Library.Entities.Entities
{
    public class BorrowBook : ISoftDelete
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public Book Book { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public DateTime BorrowedOn { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}