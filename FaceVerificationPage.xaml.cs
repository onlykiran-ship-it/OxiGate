using Microsoft.Maui.Controls;
using Alprogcitra1.ViewModels;

namespace Alprogcitra1
{
    public partial class FaceVerificationPage : ContentPage
    {
        public FaceVerificationPage(string username, string role)
        {
            InitializeComponent();
            var viewModel = new FaceVerificationViewModel();
            viewModel.Initialize(username, role);
            BindingContext = viewModel;
        }
    }
}