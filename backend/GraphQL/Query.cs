using HotChocolate;
using HotChocolate.Data;
using TodoApi.Data;
using TodoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.GraphQL
{
    public class Query
    {
        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<TaskItem> GetAllTasks([Service] TasksDbContext db) =>
            db.Tasks.AsNoTracking();
    }
}