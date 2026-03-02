using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        ObservableCollection<TodoTask> tasks = new ObservableCollection<TodoTask>();
        private readonly LiteDBService _db;
        public MainPage(LiteDBService db)
        {
            InitializeComponent();
            todoListView.ItemsSource = tasks;
            _db = db;
            LoadData();
        }

        private void LoadData()
        {
            tasks.Clear();
            var savedTasks = _db.GetTasks();
            foreach (var task in savedTasks)
            {
                tasks.Add(task);
            }
        }
        private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            var checkbox = sender as CheckBox;
            var task = checkbox?.BindingContext as TodoTask;

            if (task != null)
            {
                task.Isdone = e.Value;
                _db.UpdateTask(task);
            }
        }
        private void addBtn_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(todoEntry.Text))
            {
                var task = new TodoTask
                {
                    Title = todoEntry.Text,
                    Isdone = false
                };

                _db.AddTask(task);
                LoadData();
               todoEntry.Text = string.Empty;
            }
        }

        private void deleteBtn_Clicked(object sender, EventArgs e)
        {
            var doneTasks = tasks.Where(t => t.Isdone).ToList();

            foreach (var task in doneTasks)
            {
                _db.DeleteTask(task.Id);
            }

            LoadData();
        }
    }
}
