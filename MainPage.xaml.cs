using System;
using Microsoft.Maui.Controls;
using Alprogcitra1.ViewModels;

namespace Alprogcitra1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new LoginViewModel();
        }
    }
}