using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Windows.Input;
using DynamicData;
using MCCAD.Models;
using ReactiveUI;

namespace MCCAD.ViewModels;

public class TeamsViewModel : ViewModelBase, IRoutableViewModel
{
    private string _searchString = "";

    public TeamsViewModel(IScreen hostScreen)
    {
        HostScreen = hostScreen;
        teams = CadDBContext.Instance.Teams.Where(i => i.CreatorId == CadDBContext.User.Id).ToList();
        Teams.AddRange(teams);
    }

    private List<Team> teams;
    public ObservableCollection<Team> Teams { get; set; } = [];
    public string? UrlPathSegment { get; } = Guid.NewGuid().ToString();
    public IScreen HostScreen { get; }
    public ICommand Exit => ReactiveCommand.Create(() => HostScreen.Router.NavigateBack.Execute());

    public string SearchString
    {
        get => _searchString;
        set
        {
            _searchString = value;
            Teams.Clear();
            Teams.AddRange(string.IsNullOrWhiteSpace(_searchString)
                ? teams
                : teams.Where(i => i.Name.Contains(SearchString, StringComparison.CurrentCultureIgnoreCase)));
        }
    }
}