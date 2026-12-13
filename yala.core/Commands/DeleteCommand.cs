using MediatR;

namespace yala.core.Commands
{
    public class DeleteCommand : IRequest<bool>
    {
        public string Isbn { get; set; } = string.Empty;
    }
}
