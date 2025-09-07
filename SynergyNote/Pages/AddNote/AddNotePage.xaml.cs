using SynergyNote.Models;

namespace SynergyNote.Pages.AddNote
{
    public partial class AddNotePage : ContentPage
    {
        public static Note SelectedNote { get; set; }
        private AddNoteVM ViewModel;
        public AddNotePage()
        {
            InitializeComponent();
            ViewModel = new AddNoteVM(this);
            BindingContext = ViewModel;
        }
        public void Initialize()
        {
            EventTypePicker.SelectedItem = ViewModel.SelectedEventType;
            TitleEntry.Text = ViewModel.Title;
            ContentEditor.Text = ViewModel.Content;
            DeleteButton.IsVisible = true;
            DeleteButton.IsEnabled = true;
        }
    }

}
