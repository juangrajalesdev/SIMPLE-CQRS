using MediatR;
using WebApplication1.Application.DTOs;

namespace WebApplication1.Infrastructure.Queries
{
    public record GetTaskByIdQuery (int Id) : IRequest<TaskItemDto>;
}
