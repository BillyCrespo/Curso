using GraphQLExample.GraphQL._4.Inputs;
using GraphQLExample.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLExample.GraphQL._3.Mutations;

public class BookMutation
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public BookMutation(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public Book AddBook(AddBookInput input)
    {
        try {
            using var context = _contextFactory.CreateDbContext();
            var book = new Book
            {
                Title = input.Title,
                Author = input.Author,
                Pages = input.Pages
            };
            context.Books.Add(book);
            context.SaveChanges();
            return book;
        }
        catch (Exception ex)
        {
            throw;
        }
        
    }

    public Book EditBook(EditBookInput input)
    {
        using var context = _contextFactory.CreateDbContext();
        var book = context.Books.Find(input.Id);
        if (book != null)
        {
            book.Title = input.Title;
            book.Author = input.Author;
            book.Pages = input.Pages;
            context.SaveChanges();
        }
        return book;
    }
}
