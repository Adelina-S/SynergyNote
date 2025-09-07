using SynergyNote.Pages.AddNote;
using SynergyNote.Pages.Main;

namespace SynergyNote
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(AddNotePage), typeof(AddNotePage));

            MainPage = new AppShell();
        }
    }
}
