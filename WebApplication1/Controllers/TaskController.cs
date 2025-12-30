using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.DTOs;
using WebApplication1.Infrastructure.Commands;
using WebApplication1.Infrastructure.Queries;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly IMediator mediatR;

        public TaskController(IMediator mediatR)
        {
            this.mediatR = mediatR;
        }


        [HttpGet]
        public async Task<IEnumerable<TaskItemDto>> GetAll()
        {
            return await mediatR.Send(new GetAllTasksQuery());
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<TaskItemDto>> GetById(int id)
        {
            var query = new GetTaskByIdQuery(id);
            var taskItem = await mediatR.Send(query);

            if (taskItem == null) return NotFound();

            return Ok(taskItem);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItemDto>> Create(CreateTaskCommand command)
        {
            var taskItem = await mediatR.Send(command);
            return CreatedAtAction(nameof(GetById), new { taskItem.id},taskItem);
        }
    }
}
