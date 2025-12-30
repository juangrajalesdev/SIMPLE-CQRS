using MediatR;
using WebApplication1.Application.DTOs;

namespace WebApplication1.Infrastructure.Commands
{
    public record CreateTaskCommand (string Title, string Description) : IRequest<TaskItemDto>;
} 
