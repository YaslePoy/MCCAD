using System.Collections.Generic;
using System.Collections.ObjectModel;
using MCCAD.Models;
using ReactiveUI;

namespace MCCAD.ViewModels;

public class MainWindowViewModel : ViewModelBase, IScreen
{
    public RoutingState Router { get; private set; }

    public MainWindowViewModel()
    {
        Router = new RoutingState();
        Router.Navigate.Execute(new LoginViewModel(this));
    }

    public static string test_data = """
                                     [ "oval {\"Name\":\"Oval 1\",\"Height\":10,\"Width\":10,\"Top\":0,\"Bottom\":10,\"Left\":0,\"Right\":10,\"Position\":{\"X\":0,\"Y\":0}}", "polygon {\"Name\":\"Polygon 1\",\"Corners\":7,\"Radius\":32,\"Position\":{\"X\":0,\"Y\":0}}", "line {\"Name\":\"Line 1\",\"Angle\":45,\"Lenght\":10,\"Position\":{\"X\":0,\"Y\":0}}" ]
                                     """;

}

