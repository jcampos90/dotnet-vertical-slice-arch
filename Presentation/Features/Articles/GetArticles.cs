using Carter;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Presentation.Database;
using Presentation.Entities;

namespace Presentation.Features.Articles;

public static class GetArticles
{
    public class Query : IRequest<List<Response>>
    {
        
    }
    
    public class Response
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        
    }

    internal sealed class Handler(AppDbContext dbContext) : IRequestHandler<Query, List<Response>>
    {
        public async Task<List<Response>> Handle(Query request, CancellationToken cancellationToken)
        {
            var articles = await dbContext
                .Articles
                .Select(x => new Response
                {
                    Id = x.Id,
                    Title = x.Title,
                    Content = x.Content
                })
                .ToListAsync(cancellationToken);

            return articles;
        }
    }
    
    
}

public class GetArticleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("api/articles", async(ISender sender) =>
        {
            try
            {
                var query = new GetArticles.Query();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return Results.BadRequest(e.Message);
            }
        });
        
    }
}