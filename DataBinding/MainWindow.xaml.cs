using System.Windows;
using DataBinding.Data;

namespace DataBinding
{
    public partial class MainWindow : Window
    {
        public List<Person> People = new List<Person> {
            new Person{Name = "Helel", Age = 18},
            new Person{Name = "Ray", Age = 18},
            new Person{Name = "Kris", Age = 18},
            new Person{Name = "Harper", Age = 17}
        };
        //Person person = new Person {
        //    Name = "Helel",
        //    Age = 18
        //};
        public MainWindow()
        {
            InitializeComponent();
            //this.DataContext = person;
            ListBoxNames.ItemsSource = People;
        }

        private void Button_Click(object sender, RoutedEventArgs e) {
            var selectedItems = ListBoxNames.SelectedItems;
            foreach (var item in selectedItems) {
                //MessageBox.Show(item.GetType().ToString());
                var person = (Person)item;
                MessageBox.Show(person.Name);
            }
        }

        //private void InfoButton_Click(object sender, RoutedEventArgs e) {
        //    MessageBox.Show($"{person.Name} is {person.Age} years old.");
        //}
    }
}