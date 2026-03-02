using CommunityToolkit.Mvvm.ComponentModel;
using PracticaUserControls.Models;
using PracticaUserControls.Repositories;
using System.Collections.ObjectModel;

namespace PracticaUserControls.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IMenuRepository _repo;

        [ObservableProperty]
        private ObservableCollection<MenuOption> menuOptions
            = new ObservableCollection<MenuOption>();

        public MainViewModel()
        {
            _repo = new MenuRepository();

            var options = _repo.GetMenuOptions();

            foreach (var item in options)
            {
                MenuOptions.Add(item);
            }
        }
    }
}