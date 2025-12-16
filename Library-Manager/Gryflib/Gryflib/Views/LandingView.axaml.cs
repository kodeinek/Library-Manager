using Avalonia.Controls;
using Gryflib.ViewModels;

namespace Gryflib.Views;

public partial class LandingView : UserControl
{
	public LandingView()
	{
		InitializeComponent();
		//DataContext = new LandingViewModel(new MainViewModel());
	}
}