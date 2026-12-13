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

            app.MapPost(
                    $"{Root}/book/{{isbn}}",
                    async (IMediator mediator, CreateBookCommand command, CancellationToken cancellationToken) =>
                        Results.Created($"{Root}/books", await mediator.Send(command, cancellationToken)))
                .WithTags(Group)
                .WithName("CreateBook")
                .WithDescription("Create a new book.");

            app.MapGet(
                    $"{Root}/books",
                    async (IMediator mediator, CancellationToken cancellationToken) =>
                        await mediator.Send(new GetBooksQuery(), cancellationToken))
                .WithTags(Group)
                .WithName("GetBooks")
                .WithDescription("Get all books.");

            app.MapGet(
                    $"{Root}/book/{{isbn}}",
                    async (IMediator mediator, string isbn, CancellationToken cancellationToken) =>
                        await mediator.Send(new GetBookQuery { Isbn = isbn }, cancellationToken))
                .WithTags(Group)
                .WithName("GetBook")
                .WithDescription("Get a book by its ISBN.");

            app.MapDelete(
                    $"{Root}/book/{{isbn}}",
                    async (IMediator mediator, string isbn, CancellationToken cancellationToken) =>
                        await mediator.Send(new DeleteCommand { Isbn = isbn }, cancellationToken))
                .WithTags(Group)
                .WithName("DeleteBook")
                .WithDescription("Delete a book by its ISBN.");

            app.MapPut(
                    $"{Root}/book/{{isbn}}",
                    async (IMediator mediator, string isbn, UpdateBookCommand command, CancellationToken cancellationToken) =>
                    {
                        command.Isbn = isbn;
                        return Results.Ok(await mediator.Send(command, cancellationToken));
                    })
                .WithTags(Group)
                .WithName("UpdateBook")
                .WithDescription("Update an existing book by its ISBN.");

            return app;
        }

    }
}
