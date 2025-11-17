using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_15;

public partial class MainWindow : Window
{
    private int counter = 0;
    public MainWindow()
    {
        InitializeComponent();
        UpdateCounterText();

    }

    private void UpdateCounterText()
    {
        CounterText.Text = $"Счётчиик : {counter} ";
    }
    private void Button_Click(object sender, RoutedEventArgs e)
    {
        counter++;
        UpdateCounterText();
    }

    private void Button_Reset(object sender, RoutedEventArgs e)
    {
        counter = 0;
        UpdateCounterText();
    }
}