using Microsoft.Maui.Controls;
using Alprogcitra1.ViewModels;

namespace Alprogcitra1
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
            BindingContext = new RegisterViewModel();
        }
    }
}