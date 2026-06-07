using Avalonia.Controls;
using Bakalari.ViewModels;

namespace Bakalari.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(); 
    }
}