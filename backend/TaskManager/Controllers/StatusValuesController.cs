using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Database;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusValuesController : ControllerBase
    {
        private readonly TaskManagerContext _context;

        public StatusValuesController(TaskManagerContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async System.Threading.Tasks.Task<ActionResult<IEnumerable<StatusValue>>> GetStatusValues()
        {
            return await _context.StatusValues.ToListAsync();
        }

        [HttpGet("{id}")]
        public async System.Threading.Tasks.Task<ActionResult<StatusValue>> GetStatusValue(int id)
        {
            var status = await _context.StatusValues.FindAsync(id);
            return status == null ? NotFound() : status;
        }
    }
}
