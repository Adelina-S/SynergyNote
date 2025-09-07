using SynergyNote.Models;
using SynergyNote.Pages.AddNote;

namespace SynergyNote.Pages.Main
{
    public partial class MainPage : ContentPage
    {
        public static MainPage Instance { get; set; }
        public static List<string> NoteEvents = new List<string>() { "Собрание", "Совещание", "Конференция", "Прочее"};
        public MainVM ViewModel { get; set; }

        public MainPage()
        {
            InitializeComponent();
            ViewModel = new MainVM(this);
            BindingContext = ViewModel;

            Instance = this;
        }
        public void Initialize()
        {
            EventTypePicker.SelectedItem = ViewModel.FilterEventType;
            DatePickerStart.IsVisible = ViewModel.HasStartDate;
            DatePickerStart.IsEnabled = ViewModel.HasStartDate;
            DatePickerEnd.IsVisible = ViewModel.HasEndDate;
            DatePickerEnd.IsEnabled = ViewModel.HasEndDate;
        
        }
        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            var grid = sender as Grid;
            var note = grid.BindingContext as Note;
            AddNotePage.SelectedNote = note;
            await Shell.Current.GoToAsync(nameof(AddNotePage));
        }
    }

}
