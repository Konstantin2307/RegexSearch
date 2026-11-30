using System.Windows;
using RegexSearch.Core.Models;
using RegexSearch.Core.Services;

namespace RegexSearch.WPF
{
    public partial class MainWindow : Window
    {
        private readonly SearchService _service = new SearchService();

        public MainWindow()
        {
            InitializeComponent();
        }

        // Кнопка "Поиск через Regex"
        private void RegexButton_Click(object sender, RoutedEventArgs e)
        {
            var results = _service.SearchRegex(InputText.Text);
            ResultsGrid.ItemsSource = results;
            SummaryText.Text = $"Найдено совпадений: {results.Count}";
            StatusText.Text = "Режим: Regex";
        }

        // Кнопка "Поиск через автомат"
        private void AutomatonButton_Click(object sender, RoutedEventArgs e)
        {
            var results = _service.SearchAutomaton(InputText.Text);
            ResultsGrid.ItemsSource = results;
            SummaryText.Text = $"Найдено совпадений: {results.Count}";
            StatusText.Text = "Режим: Автомат";
        }

        // Кнопка "Сравнить алгоритмы"
        private void CompareButton_Click(object sender, RoutedEventArgs e)
        {
            var r1 = _service.SearchRegex(InputText.Text);
            var r2 = _service.SearchAutomaton(InputText.Text);

            if (r1.Count == r2.Count)
            {
                bool match = true;
                for (int i = 0; i < r1.Count; i++)
                {
                    if (r1[i].Value != r2[i].Value || r1[i].Position != r2[i].Position)
                    {
                        match = false; break;
                    }
                }
                StatusText.Text = match ? "Результаты совпадают!" : "Ошибка: результаты различаются!";
                StatusText.Foreground = match ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;
            }
            else
            {
                StatusText.Text = "Ошибка: количество не совпадает!";
                StatusText.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        // Кнопка "Очистить"
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputText.Clear();
            ResultsGrid.ItemsSource = null;
            SummaryText.Text = "Очищено.";
            StatusText.Text = "Программа готова к работе.";
            StatusText.Foreground = System.Windows.Media.Brushes.Green;
        }
    }
}