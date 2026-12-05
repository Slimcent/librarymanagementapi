using AutoMapper;
using Library.Entities.Entities;
using Library.Entities.Entities.DTO;

namespace Library.API.Configuration
{
    public class MappingConfiguration : Profile
    {
        public MappingConfiguration()
        {
            // User mappings
            CreateMap<User, UserResponse>();
            CreateMap<RegisterUserRequest, User>();
            CreateMap<UpdateUserRequest, User>();
            CreateMap<User, UpdateUserRequest>();

            // Author mappings
            CreateMap<Author, AuthorResponse>()
                .ForMember(destination => destination.Username, options => options.MapFrom(source => source.User.UserName));

            // Book mappings
            CreateMap<CreateBookRequest, Book>();
            CreateMap<Book, BookSummaryResponse>();
            CreateMap<Book, BookResponse>();
            CreateMap<BookPostRequest, Book>();
            CreateMap<UpdateBookRequest, Book>();

            // Borrowing mappings
            CreateMap<BorrowBookRequest, BorrowBook>();
            CreateMap<BorrowBook, BorrowBookResponse>();
        }
    }
}