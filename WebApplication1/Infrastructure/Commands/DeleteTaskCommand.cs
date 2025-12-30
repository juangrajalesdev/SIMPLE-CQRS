using MediatR;

namespace WebApplication1.Infrastructure.Commands
{
    public record DeleteTaskCommand (int Id) : IRequest<bool>;
}
