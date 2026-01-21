using AppPrestamos2.ViewModels;

namespace AppPrestamos2.Views;

public partial class EmpleadoPage : ContentPage
{
	public EmpleadoPage(EmpleadoViewModel viewModel)
	{
		InitializeComponent();

		BindingContext = viewModel;
	}
}