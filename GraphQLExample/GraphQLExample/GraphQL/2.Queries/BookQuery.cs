using GraphQLExample.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLExample.GraphQL._2.Queries;

public class BookQuery
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public BookQuery(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }


    private readonly List<Book> _books = new()
        {
            new Book { Id = 1, Title = "C# in Depth", Author = "Jon Skeet", Pages = 900 },
            new Book { Id = 2, Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", Pages = 1312 },
            new Book { Id = 3, Title = "Clean Code", Author = "Robert C. Martin", Pages = 464 }
        };



    [GraphQLName("getBooks")]

    public List<Book> GetBooks()
    {
        var context = _contextFactory.CreateDbContext();
        return context.Books.ToList();
    }

    [GraphQLName("getBook")]
    public Book GetBook(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        return context.Books.FirstOrDefault(b => b.Id == id);
    }


}
