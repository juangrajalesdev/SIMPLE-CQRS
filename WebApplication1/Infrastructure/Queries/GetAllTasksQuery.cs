using MediatR;
using WebApplication1.Application.DTOs;

namespace WebApplication1.Infrastructure.Queries
{
    public record GetAllTasksQuery : IRequest <IEnumerable<TaskItemDto>>; 
}
