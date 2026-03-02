using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaUserControls.Models
{
    public class MenuOption
    {
        public string Title { get; set; }
        public string IconPath { get; set; }

        public MenuOption(string title, string iconPath)
        {
            Title = title;
            IconPath = iconPath;
        }
    }
}
