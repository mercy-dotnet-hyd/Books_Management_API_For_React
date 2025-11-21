using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Books_Management_API_For_React.Models
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
    }
}
