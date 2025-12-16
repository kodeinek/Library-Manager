using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gryflib.Service;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Common;
using System.Linq;

namespace Gryflib.ViewModels;
//założenie, poprawne lub nie, ale klasy dziedzxieczące po ViewModelBase mają dostęp do tego co ma być globalne. 
public partial class ViewModelBase : ObservableObject
{

	public static Account CurrentAccount { get; set; } = new("guest", "guest", false);

	[ObservableProperty]
	private Pair loginState = new("Login", false);


	public void RefreshLoginState()
	{
		LoginState = CurrentAccount.Login == "guest"
			? new Pair("Login", false)
			: new Pair("Logout", true);
	}

	public static RequestHandler RQ { get; } = new();
	[ObservableProperty] private string? searchText;



	//
}/////////////////////////// ToDo new listing visibility based on login state