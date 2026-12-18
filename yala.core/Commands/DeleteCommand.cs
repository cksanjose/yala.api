using MediatR;

namespace yala.core.Commands
{
    public class DeleteCommand : IRequest<bool>
    {
        public int CoverId { get; set; }
    }
}
