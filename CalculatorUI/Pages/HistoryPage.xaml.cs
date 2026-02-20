using System.Windows.Controls;

namespace CalculatorUI.Pages
{
    public partial class HistoryPage : Page
    {
        public HistoryPage()
        {
            InitializeComponent();
            HistoryList.ItemsSource = CalculatorPage.GetHistory();
        }
    }
}