namespace ConsoleTodo
{
    internal class TodoManager
    {
        private readonly Todo[] _todos = [];
        public Todo[] Todos
        {
            get => [.. _todos.OrderBy(t => t.IsCompleted)];
            set;
        }
    }
}
