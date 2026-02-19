using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Database;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriorityValuesController : ControllerBase
    {
        private readonly TaskManagerContext _context;

        public PriorityValuesController(TaskManagerContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async System.Threading.Tasks.Task<ActionResult<IEnumerable<PriorityValue>>> GetPriorityValues()
        {
            return await _context.PriorityValues.ToListAsync();
        }

        [HttpGet("{id}")]
        public async System.Threading.Tasks.Task<ActionResult<PriorityValue>> GetPriorityValue(int id)
        {
            var priority = await _context.PriorityValues.FindAsync(id);
            return priority == null ? NotFound() : priority;
        }
    }
}
