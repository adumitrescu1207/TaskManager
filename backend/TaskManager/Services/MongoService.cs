using MongoDB.Driver;
using TaskManager.Models;
using Microsoft.Extensions.Configuration;
using TaskManager.Database;
using System.Linq;

namespace TaskManager.Services
{
    public class MongoTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int StatusId { get; set; }
        public int PriorityId { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class MongoUser
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class MongoValue
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class MongoService
    {
        private readonly IMongoCollection<MongoTask> _tasks;
        private readonly IMongoCollection<MongoUser> _users;
        private readonly IMongoCollection<MongoValue> _statuses;
        private readonly IMongoCollection<MongoValue> _priorities;

        public MongoService(IConfiguration config)
        {
            var conn = config["Mongo:Connection"] ?? "mongodb://localhost:27017";
            var dbName = config["Mongo:Database"] ?? "TaskManager";
            var client = new MongoClient(conn);
            var db = client.GetDatabase(dbName);
            _tasks = db.GetCollection<MongoTask>("tasks");
            _users = db.GetCollection<MongoUser>("users");
            _statuses = db.GetCollection<MongoValue>("statuses");
            _priorities = db.GetCollection<MongoValue>("priorities");
        }

        public async System.Threading.Tasks.Task InsertTaskAsync(TaskManager.Models.Task task)
        {
            var doc = new MongoTask
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                StatusId = task.StatusId,
                PriorityId = task.PriorityId,
                UserId = task.UserId,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate
            };
            await _tasks.InsertOneAsync(doc);
        }

        public async System.Threading.Tasks.Task InsertUserAsync(User user)
        {
            var doc = new MongoUser
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
            await _users.InsertOneAsync(doc);
        }

        public async System.Threading.Tasks.Task InsertStatusAsync(StatusValue status)
        {
            var doc = new MongoValue { Id = status.Id, Name = status.Name };
            await _statuses.InsertOneAsync(doc);
        }

        public async System.Threading.Tasks.Task InsertPriorityAsync(PriorityValue priority)
        {
            var doc = new MongoValue { Id = priority.Id, Name = priority.Name };
            await _priorities.InsertOneAsync(doc);
        }

        public async System.Threading.Tasks.Task SyncFromSqlAsync(TaskManagerContext ctx)
        {
            // sync users
            if ((await _users.CountDocumentsAsync(FilterDefinition<MongoUser>.Empty)) == 0)
            {
                var users = ctx.Users.ToList();
                if (users.Any()) await _users.InsertManyAsync(users.Select(u => new MongoUser { Id = u.Id, FirstName = u.FirstName, LastName = u.LastName, Username = u.Username, Email = u.Email, CreatedAt = u.CreatedAt }));
            }

            // sync statuses
            if ((await _statuses.CountDocumentsAsync(FilterDefinition<MongoValue>.Empty)) == 0)
            {
                var statuses = ctx.StatusValues.ToList();
                if (statuses.Any()) await _statuses.InsertManyAsync(statuses.Select(s => new MongoValue { Id = s.Id, Name = s.Name }));
            }

            // sync priorities
            if ((await _priorities.CountDocumentsAsync(FilterDefinition<MongoValue>.Empty)) == 0)
            {
                var priorities = ctx.PriorityValues.ToList();
                if (priorities.Any()) await _priorities.InsertManyAsync(priorities.Select(p => new MongoValue { Id = p.Id, Name = p.Name }));
            }

            // sync tasks
            if ((await _tasks.CountDocumentsAsync(FilterDefinition<MongoTask>.Empty)) == 0)
            {
                var tasks = ctx.Tasks.ToList();
                if (tasks.Any()) await _tasks.InsertManyAsync(tasks.Select(t => new MongoTask { Id = t.Id, Title = t.Title, Description = t.Description, StatusId = t.StatusId, PriorityId = t.PriorityId, UserId = t.UserId, CreatedAt = t.CreatedAt, DueDate = t.DueDate }));
            }
        }
    }
}
