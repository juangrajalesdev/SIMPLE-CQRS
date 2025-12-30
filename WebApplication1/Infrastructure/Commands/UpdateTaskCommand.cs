using MediatR;
using WebApplication1.Application.DTOs;

namespace WebApplication1.Infrastructure.Commands
{
    public record UpdateTaskCommand(int Id, string Title,string Description,bool IsCompleted): IRequest<TaskItemDto>;
}
