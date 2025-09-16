using TodoApi.Models;
using HotChocolate;

namespace TodoApi.GraphQL
{
    public class Subscription
    {
        [Subscribe]
        [Topic]
        public TaskItem TaskUpdated([EventMessage] TaskItem task) => task;
    }
}
