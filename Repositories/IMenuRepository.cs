using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PracticaUserControls.Models;
using System.Collections.Generic;

namespace PracticaUserControls.Repositories
{
    public interface IMenuRepository
    {
        List<MenuOption> GetMenuOptions();
    }
}