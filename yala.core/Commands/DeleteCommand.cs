using MediatR;

namespace yala.core.Commands
{
    public class DeleteCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }
}
