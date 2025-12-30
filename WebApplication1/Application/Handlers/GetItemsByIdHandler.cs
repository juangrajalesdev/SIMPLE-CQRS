using MediatR;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Application.DTOs;
using WebApplication1.Infrastructure;
using WebApplication1.Infrastructure.Queries;

namespace WebApplication1.Application.Handlers
{
    public class GetItemsByIdHandler : IRequestHandler<GetTaskByIdQuery, TaskItemDto>
    {
        private readonly ApplicationDBContext _dbContext;

        public GetItemsByIdHandler(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<TaskItemDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var taskItem = await _dbContext.TaskItems.FindAsync(
            new object[] { request.Id }, cancellationToken);

            if (taskItem == null)
            {
                return null;
            }

            return new TaskItemDto
            {
                id = taskItem.id,
                Title = taskItem.Title,
                Description = taskItem.Description,
                IsCompleted = taskItem.IsCompleted,
            };
        }
    }
}
