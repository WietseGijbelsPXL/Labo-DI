using Todo.UI.Models;

namespace Todo.UI.Repositories
{
    public interface ITodoRepository
    {
        void Add(TodoItem todo);
        List<TodoItem> GetAll();
        void Remove(TodoItem todo);
    }
}