using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCCAD.ViewModels;
using ReactiveUI.Avalonia;

namespace MCCAD.Views;

public partial class TeamsView : ReactiveUserControl<TeamsViewModel>
{
    public TeamsView()
    {
        InitializeComponent();
    }

    private void SelectingItemsControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        
    }
}