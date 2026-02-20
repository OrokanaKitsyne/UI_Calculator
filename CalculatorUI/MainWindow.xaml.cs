using System.Windows;
using System.Windows.Controls;

namespace CalculatorUI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Pages.CalculatorPage(SetStatus));
        }

        private void SetStatus(string text) => StatusText.Text = text;

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            Breadcrumbs.Text = "Главная > Калькулятор";
            MainFrame.Navigate(new Pages.CalculatorPage(SetStatus));
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            Breadcrumbs.Text = "Главная > История";
            MainFrame.Navigate(new Pages.HistoryPage());
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            Breadcrumbs.Text = "Главная > О программе";
            MainFrame.Navigate(new Pages.AboutPage());
        }
    }
}