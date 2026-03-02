using PracticaUserControls.Models;
using PracticaUserControls.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaUserControls.Repositories
{
    public class MenuRepository : IMenuRepository
    {
        public List<MenuOption> GetMenuOptions()
        {
            return new List<MenuOption>
            {
                new MenuOption("Inicio", "/Assets/home.png"),
                new MenuOption("Proyectos", "/Assets/folder.png"),
                new MenuOption("Tareas", "/Assets/check.png"),
                new MenuOption("Reportes", "/Assets/chart.png"),
                new MenuOption("Calendario", "/Assets/calendar.png"),
                new MenuOption("Usuarios", "/Assets/user.png"),
                new MenuOption("Configuración", "/Assets/settings.png")
            };
        }
    }
}