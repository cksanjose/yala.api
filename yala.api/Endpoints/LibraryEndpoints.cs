using MediatR;
using yala.core.Commands;
using yala.core.Queries;

namespace yala.api.Endpoints
{
    public static class LibraryEndpoints
    {
        private const string Group = "library";
        private const string Root = $"/api/{Group}";

        /// <summary>
        /// Configure the library endpoints.
        /// </summary>
        /// <param name="app">WebApplication.</param>
        /// <returns>Input WebApplication.</returns>
        public static WebApplication AddLibraryEndpoints(this WebApplication app)
        {
            app.MapPost(
                    $"{Root}/search/{{query}}",
                    async (IMediator mediator, string query, CancellationToken cancellationToken) =>
                        await mediator.Send(new SearchCommand { SearchText = query }, cancellationToken))
                .WithTags(Group)
                .WithName("SearchLibrary")
                .WithDescription("Search the library.");

            app.MapGet(
                    $"{Root}/authors",
                    async (IMediator mediator, CancellationToken cancellationToken) =>
                        await mediator.Send(new GetAuthorsQuery(), cancellationToken))
                .WithTags(Group)
                .WithName("GetAuthors")
                .WithDescription("Get all authors.");

            app.MapPost(
                    $"{Root}/authors",
                    async (IMediator mediator, CreateAuthorCommand command, CancellationToken cancellationToken) =>
                        Results.Created($"{Root}/authors", await mediator.Send(command, cancellationToken)))
                .WithTags(Group)
                .WithName("CreateAuthor")
                .WithDescription("Create a new author.");

            app.MapGet(
                    $"{Root}/books",
                    async (IMediator mediator, CancellationToken cancellationToken) =>
                        await mediator.Send(new GetBooksQuery(), cancellationToken))
                .WithTags(Group)
                .WithName("GetBooks")
                .WithDescription("Get all books.");

            app.MapPost(
                    $"{Root}/books",
                    async (IMediator mediator, CreateBookCommand command, CancellationToken cancellationToken) =>
                        Results.Created($"{Root}/books", await mediator.Send(command, cancellationToken)))
                .WithTags(Group)
                .WithName("CreateBook")
                .WithDescription("Create a new book.");

            return app;
        }

    }
}
