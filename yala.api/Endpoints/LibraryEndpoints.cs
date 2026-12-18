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
                    $"{Root}/book/{{id}}",
                    async (IMediator mediator, int id, CreateBookCommand command, CancellationToken cancellationToken) =>
                    {
                        command.CoverId = id;
                        var book = await mediator.Send(command, cancellationToken);
                        return Results.Created($"{Root}/book/{book.Id}", book);
                    })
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
                    $"{Root}/book/{{id}}",
                    async (IMediator mediator, int id, CancellationToken cancellationToken) =>
                        await mediator.Send(new GetBookQuery { CoverId = id }, cancellationToken))
                .WithTags(Group)
                .WithName("GetBook")
                .WithDescription("Get a book by its ID.");

            app.MapDelete(
                    $"{Root}/book/{{id}}",
                    async (IMediator mediator, int id, CancellationToken cancellationToken) =>
                        await mediator.Send(new DeleteCommand { CoverId = id }, cancellationToken))
                .WithTags(Group)
                .WithName("DeleteBook")
                .WithDescription("Delete a book by its ID.");

            app.MapPut(
                    $"{Root}/book/{{id}}",
                    async (IMediator mediator, int id, UpdateBookCommand command, CancellationToken cancellationToken) =>
                    {
                        command.CoverId = id;
                        return Results.Ok(await mediator.Send(command, cancellationToken));
                    })
                .WithTags(Group)
                .WithName("UpdateBook")
                .WithDescription("Update an existing book by its ID.");

            return app;
        }

    }
}
