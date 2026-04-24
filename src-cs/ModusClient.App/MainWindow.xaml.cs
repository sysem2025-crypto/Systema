using System.Windows;

using ModusClient.App.ViewModels;

namespace ModusClient.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
