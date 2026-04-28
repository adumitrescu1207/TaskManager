using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Database;
using TaskEntity = TaskManager.Models.Task; // alias pentru Task
using TaskManager.Models;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskManagerContext _context;
        private readonly TaskManager.Services.MongoService _mongo;

        public TasksController(TaskManagerContext context, TaskManager.Services.MongoService mongo)
        {
            _context = context;
            _mongo = mongo;
        }

        [HttpGet]
        public async System.Threading.Tasks.Task<ActionResult<IEnumerable<TaskEntity>>> GetTasks()
        {
            return await _context.Tasks
                .Include(t => t.User)
                .Include(t => t.StatusValue)
                .Include(t => t.PriorityValue)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async System.Threading.Tasks.Task<ActionResult<TaskEntity>> GetTask(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.User)
                .Include(t => t.StatusValue)
                .Include(t => t.PriorityValue)
                .FirstOrDefaultAsync(t => t.Id == id);

            return task == null ? NotFound() : task;
        }

        public class CreateTaskDto
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public int StatusId { get; set; }
            public int PriorityId { get; set; }
            public int UserId { get; set; }
            public DateTime? DueDate { get; set; }
        }

        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult<TaskEntity>> CreateTask(CreateTaskDto dto)
        {
            var task = new TaskEntity
            {
                Title = dto.Title,
                Description = dto.Description,
                StatusId = dto.StatusId,
                PriorityId = dto.PriorityId,
                UserId = dto.UserId,
                DueDate = dto.DueDate
            };


            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // also persist a copy to MongoDB (polyglot persistence)
            try
            {
                await _mongo.InsertTaskAsync(task);
            }
            catch
            {
                // do not block primary SQL save; log if needed
            }

            // load navigation properties for response
            await _context.Entry(task).Reference(t => t.User).LoadAsync();
            await _context.Entry(task).Reference(t => t.StatusValue).LoadAsync();
            await _context.Entry(task).Reference(t => t.PriorityValue).LoadAsync();

            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async System.Threading.Tasks.Task<IActionResult> UpdateTask(int id, TaskEntity task)
        {
            if (id != task.Id) return BadRequest();
            _context.Entry(task).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async System.Threading.Tasks.Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
