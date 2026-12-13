using MediatR;
using yala.core.Models;

namespace yala.core.Commands
{
    public class CreateAuthorCommand : IRequest<Author>
    {
        public string Name { get; set; } = string.Empty;
    }
}
