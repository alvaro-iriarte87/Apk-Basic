using AppPrestamos2.ViewModels;

namespace AppPrestamos2
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();

            BindingContext = viewModel;
        }

    
    }

}
