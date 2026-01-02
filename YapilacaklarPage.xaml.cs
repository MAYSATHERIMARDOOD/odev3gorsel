using Newtonsoft.Json;
using odev3gorsel.Models;
using System.Collections.ObjectModel;

namespace odev3gorsel
{
    // Hata CS0102'yi önlemek için sınıfın adının ve namespace'in tek olduğundan emin olun
    public partial class YapilacaklarPage : ContentPage
    {
        public ObservableCollection<TodoItem> TodoList { get; set; } = new ObservableCollection<TodoItem>();

        public YapilacaklarPage()
        {
            InitializeComponent();
            LoadTodos();
            TodoCollection.ItemsSource = TodoList;
        }

        private void AddTodo_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TodoEntry.Text)) return;

            TodoList.Add(new TodoItem { TaskName = TodoEntry.Text });
            TodoEntry.Text = string.Empty;
            SaveTodos();
        }

        private void DeleteTodo_Clicked(object sender, EventArgs e)
        {
            var btn = sender as Button;
            var item = btn?.CommandParameter as TodoItem;

            if (item != null)
            {
                TodoList.Remove(item);
                SaveTodos();
            }
        }

        private void SaveTodos()
        {
            // ÖDEV: Verileri JSON olarak Preferences'a kaydeder
            string json = JsonConvert.SerializeObject(TodoList);
            Preferences.Set("todo_list_data", json);
        }

        private void LoadTodos()
        {
            string json = Preferences.Get("todo_list_data", string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                var items = JsonConvert.DeserializeObject<List<TodoItem>>(json);
                if (items != null)
                {
                    TodoList.Clear();
                    foreach (var item in items) TodoList.Add(item);
                }
            }
        }
    }
}