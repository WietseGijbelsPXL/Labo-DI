using Bogus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.UI.Data;
using Todo.UI.Models;

namespace Todo.UI.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly List<TodoItem> _todos = new List<TodoItem>();

        public TodoRepository()
        {
            _todos = TodoDb.GetTodoItems(25);
        }

        public void Add(TodoItem todo)
        {
            _todos.Add(todo);
        }

        public void Remove(TodoItem todo)
        {
            _todos.Remove(todo);
        }

        public List<TodoItem> GetAll()
        {
            return _todos;
        }
    }
}
