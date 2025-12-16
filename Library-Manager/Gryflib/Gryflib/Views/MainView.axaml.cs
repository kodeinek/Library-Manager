using Avalonia.Controls;
using Gryflib.ViewModels;

namespace Gryflib.Views;

public partial class MainView : UserControl
{
    public MainView()
    {

        InitializeComponent();
        DataContext = new MainViewModel();

	}
}
