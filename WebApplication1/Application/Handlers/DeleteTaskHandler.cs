using MediatR;
using WebApplication1.Application.DTOs;
using WebApplication1.Infrastructure;
using WebApplication1.Infrastructure.Commands;

namespace WebApplication1.Application.Handlers
{
    public class DeleteTaskHandler : IRequestHandler<DeleteTaskCommand, bool>
    {

        private readonly ApplicationDBContext _dbContext;

        public DeleteTaskHandler(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var taskItem = await _dbContext.TaskItems.FindAsync(
                new object[] { request.Id }, cancellationToken);

            if (taskItem == null)
            {
                return false;
            }

            _dbContext.TaskItems.Remove(taskItem);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
 