using System;
using System.Collections.Generic;
using System.Text;
using Todo.UI.Models;
using Todo.UI.Repositories;

namespace Todo.UI.Services
{
    public class TodoService
    {
        private readonly ITodoRepository _repository;

        public TodoService(ITodoRepository repository)
        {
            this._repository = repository;
        }

        public void AddTodo(string title)
        {
            TodoItem todo = new TodoItem
            {
                Title = title,
                IsCompleted = false
            };
            _repository.Add(todo);
        }

        public void RemoveTodo(TodoItem item)
        {
            _repository.Remove(item);
        }

        public List<TodoItem> GetTodos()
        {
            return _repository.GetAll();
        }
    }
}
