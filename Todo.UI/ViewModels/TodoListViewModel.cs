using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Todo.UI.Models;
using Todo.UI.Services;

namespace Todo.UI.ViewModels
{
    public partial class TodoListViewModel : ObservableObject
    {
		[ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddTodoCommand))]
        private string _newTodoTitle;
        //public string NewTodoTitle
        //{
        //	get 
        //	{ 
        //		return _newTodoTitle; 
        //	}
        //	set 
        //	{ 
        //		_newTodoTitle = value;
        //		OnPropertyChanged();
        //	}
        //}

        [ObservableProperty]
        private ObservableCollection<TodoItem> _todoItems;
        private readonly TodoService _service;

        //public event PropertyChangedEventHandler? PropertyChanged;
        //protected void OnPropertyChanged([CallerMemberName] string name = null)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        //}

        public TodoListViewModel(TodoService service)
        {
            this._service = service;
        }

		//      public ICommand LoadDataCommand { get; set; }
		//      public ICommand AddTodoCommand { get; set; }
		//public ICommand DeleteTodoCommand { get; set; }

		[RelayCommand]
		private void LoadData()
		{
			this.TodoItems = new ObservableCollection<TodoItem>(_service.GetTodos());
		}

		private bool CanAddTodo()
		{
			if (this.NewTodoTitle is null || this.NewTodoTitle.Length < 10)
				return false;
			else
				return true;
		}
        [RelayCommand(CanExecute = nameof(CanAddTodo))]
        private void AddTodo()
		{
			//TODO: add item to TodoItems, use NewTodoTitle as Title for the new item
			//TODO: clear the NewTodoTitle
			_service.AddTodo(this.NewTodoTitle);
            this.NewTodoTitle = string.Empty;
        }

        [RelayCommand]
        private void DeleteTodo(TodoItem item)
		{
			//TODO: remove item from TodoItems
			_service.RemoveTodo(item);
		}
    }
}
