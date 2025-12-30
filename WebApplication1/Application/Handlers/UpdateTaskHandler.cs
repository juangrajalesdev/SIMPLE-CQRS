using MediatR;
using WebApplication1.Application.DTOs;
using WebApplication1.Domain;
using WebApplication1.Infrastructure;
using WebApplication1.Infrastructure.Commands;

namespace WebApplication1.Application.Handlers
{
    public class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand, TaskItemDto>
    {

        private readonly ApplicationDBContext _dbContext;

        public UpdateTaskHandler(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task<TaskItemDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var taskItem = await _dbContext.TaskItems.FindAsync(
                new object[] { request.Id }, cancellationToken);

            if (taskItem == null) {
                return null;
            }

            taskItem.Title = request.Title;
            taskItem.Description = request.Description;
            taskItem.IsCompleted = request.IsCompleted;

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
