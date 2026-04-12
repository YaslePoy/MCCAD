using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MCCAD.ViewModels;
using ReactiveUI.Avalonia;

namespace MCCAD.Views;

public partial class LoginView : ReactiveUserControl<LoginViewModel>
{
    private const double Button_VISIBLE = 30;

    public LoginView()
    {
        InitializeComponent();
    }

    private void UpdateLoginVisibility(object? sender, TextChangedEventArgs e)
    {
        LoginButton.Height = string.IsNullOrWhiteSpace(LoginText.Text) ||
                             string.IsNullOrWhiteSpace(PasswordText.Text) || PasswordText.Text.Length < 6
            ? 0
            : Button_VISIBLE;
    }
}