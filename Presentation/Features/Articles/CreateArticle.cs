using Carter;
using FluentValidation;
using MediatR;
using Presentation.Database;
using Presentation.Entities;

namespace Presentation.Features.Articles;

public static class CreateArticle
{
    public class Command : IRequest<int>
    {
        public string Title { get; set; }
        public string Content  { get; set; }
        public List<string> Tags { get; set; } = new();
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Content).NotEmpty();
        }
    }

    internal sealed class Handler(AppDbContext dbContext, IValidator<Command> validator) : IRequestHandler<Command, int>
    {
        public async Task<int> Handle(Command request, CancellationToken cancellationToken)
        {
            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.ToString());
            }

            var article = new Article
            {
                Title = request.Title,
                Content = request.Content,
                Tags = request.Tags
            };
            
            dbContext.Articles.Add(article);
            await dbContext.SaveChangesAsync(cancellationToken);
            return article.Id;
        }
    } 
}

public class CreateArticleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/articles/create", async (CreateArticle.Command command, ISender sender) =>
        {
            try
            {
                var articleId = await (sender.Send(command));
                return Results.Ok(articleId);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return Results.BadRequest(e.Message);
            }
            
        });
    }
}
