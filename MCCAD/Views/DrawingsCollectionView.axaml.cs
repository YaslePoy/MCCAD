using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCCAD.ViewModels;
using ReactiveUI.Avalonia;

namespace MCCAD.Views;

public partial class DrawingsCollectionView : ReactiveUserControl<DrawingsCollectionViewModel>
{
    public DrawingsCollectionView()
    {
        InitializeComponent();
    }
}