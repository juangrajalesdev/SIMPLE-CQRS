using MediatR;
using WebApplication1.Application.DTOs;
using WebApplication1.Domain;
using WebApplication1.Infrastructure;
using WebApplication1.Infrastructure.Commands;

namespace WebApplication1.Application.Handlers
{
    public class CreateTaskHandler
        : IRequestHandler<CreateTaskCommand, TaskItemDto>
    {
        private readonly ApplicationDBContext _dbContext;

        public CreateTaskHandler (ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TaskItemDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            var taskItem = new TaskItem
            {
                Title = request.Title,
                Description = request.Description
            };

            _dbContext.TaskItems.Add(taskItem);
            await _dbContext.SaveChangesAsync(cancellationToken);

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
