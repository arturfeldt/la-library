using la_library.DB;
using la_library.Models;
using Microsoft.EntityFrameworkCore;

namespace la_library.Services;

public class BooksManager
{
    public BooksManager(IDbContextFactory<AppDbContext>  dbContextFactory)
    {
        _dbContextFactory =  dbContextFactory;
        _tokenSource = new CancellationTokenSource();
    }

    public async Task<IEnumerable<Book>> GetBooksAsync(CancellationToken token = default)
    {
        CancellationToken localToken = CancellationTokenSource.CreateLinkedTokenSource(token, _tokenSource.Token).Token;
        AppDbContext dbContext = await _dbContextFactory.CreateDbContextAsync(localToken);
        
        return dbContext.Books;
    }
    
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly CancellationTokenSource _tokenSource;
}
