using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MedicalRecords
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadRecords();
        }

        private void LoadRecords()
        {
            AddRecord("Филюк Александр Иванович", "Лёгкий бронхит (без температуры)", "тёплое питьё, увлажнение воздуха.", important: false);
            AddRecord("Седько Иван Сергеевич", "Лёгкий гастрит", "щадящая диета, избегать острого и жирного.", important: false);
            AddRecord("Козлова Карина Алексеевна", "Фарингит", "тёплое питьё, избегать холодного воздуха.", important: true); 
            AddRecord("Королюк Фёдор Ярославович", "Конъюнктивит (лёгкая форма)", " гигиена глаз, не трогать руками.", important: false);
            AddRecord("Петров Кирилл Степанович", "Контактный дерматит", "исключить раздражитель, уход за кожей.", important: false);
        }

        private void AddRecord(string name, string diagnosis,  string meds, bool important)
        {
            Border card = new Border
            {
                Background = new SolidColorBrush(Colors.White),
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(0, 10, 0, 0),
                Padding = new Thickness(10),
                Opacity = 0
            };

            StackPanel panel = new StackPanel();

            TextBlock title = new TextBlock
            {
                Text = name,
                FontSize = 18,
                FontWeight = FontWeights.Bold
            };

            TextBlock diag = new TextBlock
            {
                Text = "Диагноз: " + diagnosis,
                Margin = new Thickness(0, 5, 0, 0)
            };

            Border details = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245)),
                Height = 0,
                Opacity = 0,
                Margin = new Thickness(0, 5, 0, 0),
                Child = new TextBlock
                {
                    Text = "Лечение: " + meds,
                    Margin = new Thickness(5)
                }
            };

            panel.Children.Add(title);
            panel.Children.Add(diag);
            panel.Children.Add(details);
            card.Child = panel;

            card.MouseLeftButtonDown += (s, e) =>
            {
                bool expanded = details.Height > 0;
                var sb = (Storyboard)Resources[expanded ? "CollapseDetails" : "ExpandDetails"];
                sb.Begin(details);
            };

            RecordsPanel.Children.Add(card);

            var appear = (Storyboard)Resources["RecordAppear"];
            appear.Begin(card);

            if (important)
            {
                var highlight = (Storyboard)Resources["HighlightImportant"];
                highlight.Begin(card);
            }
        }
    }
}
