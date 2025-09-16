using TodoApi.Data;
using TodoApi.Models;
using HotChocolate.Subscriptions;

namespace TodoApi.GraphQL
{
    public record CreateTaskInput(string Title, string? Description);
    public record UpdateTaskStatusInput(Guid Id, TaskStatus Status);

    public class Mutation
    {
        public async Task<TaskItem> CreateTask(CreateTaskInput input, [Service] TasksDbContext db, [Service] ITopicEventSender eventSender)
        {
            var t = new TaskItem { Title = input.Title, Description = input.Description, Status = TaskStatus.Pending };
            db.Tasks.Add(t);
            await db.SaveChangesAsync();
            await eventSender.SendAsync(nameof(Subscription.TaskUpdated), t);
            return t;
        }

        public async Task<TaskItem?> UpdateTaskStatus(UpdateTaskStatusInput input, [Service] TasksDbContext db, [Service] ITopicEventSender eventSender)
        {
            var t = await db.Tasks.FindAsync(input.Id);
            if (t == null) return null;
            t.Status = input.Status;
            await db.SaveChangesAsync();
            await eventSender.SendAsync(nameof(Subscription.TaskUpdated), t);
            return t;
        }
    }
}
