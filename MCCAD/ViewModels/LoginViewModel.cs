using System;
using System.Linq;
using System.Windows.Input;
using MCCAD.Models;
using ReactiveUI;

namespace MCCAD.ViewModels;

public class LoginViewModel : ViewModelBase, IRoutableViewModel
{
    public LoginViewModel(IScreen hostScreen)
    {
        HostScreen = hostScreen;
    }

    public string? UrlPathSegment { get; } = Guid.NewGuid().ToString();
    public IScreen HostScreen { get; }
    public bool InvalidData { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }

    public ICommand TryAuth => ReactiveCommand.Create(() =>
    {
        if (CadDBContext.Instance.Users.FirstOrDefault(x => x.Login == Login && Password == x.Password) is { } user)
        {
            CadDBContext.User = user;
            switch (user.RoleId)
            {
                case 1:
                    HostScreen.Router.Navigate.Execute(new DrawingsCollectionViewModel(HostScreen));
                    break;
                case 2:
                    HostScreen.Router.Navigate.Execute(new TeamsViewModel(HostScreen));
                    break;
            }
        }
    });
}