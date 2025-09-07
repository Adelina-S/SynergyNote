using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using SynergyNote.Common;
using SynergyNote.Models;
using SynergyNote.DAO.Interfaces;
using SynergyNote.Pages.Main;

namespace SynergyNote.Pages.AddNote
{
    public class AddNoteVM : BaseViewModel
    {
        public ICommand NavigateBackCommand { get; }
        public ICommand ConfirmCommand { get; }
        public ICommand DeleteCommand { get; }
        private bool _isDeleteEnabled;
        public bool IsDeleteEnabled { get => _isDeleteEnabled; set=>SetProperty(ref _isDeleteEnabled, value); }
        public ObservableCollection<string> EventTypes { get; set; }
       public string SelectedEventType { get; set; }
        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
        private DateTime _selectedDate = DateTime.Now;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set => SetProperty(ref _selectedDate, value);
        }
        private TimeSpan _selectedTime = DateTime.Now.TimeOfDay;
        public TimeSpan SelectedTime
        {
            get => _selectedTime;
            set => SetProperty(ref _selectedTime, value);
        }
        private string _content;
        public string Content
        {
            get => _content;
            set => SetProperty(ref _content, value);
        }
        INoteRepository noteRepo;
        

        AddNotePage Page;
        public AddNoteVM(AddNotePage page)
        {
            Page = page;

            NavigateBackCommand = new Command(async () => await Shell.Current.GoToAsync("///MainPage"));
            DeleteCommand = new Command(async () => await DeleteNote());
            
            EventTypes = new ObservableCollection<string>();
            foreach (string item in MainPage.NoteEvents)
                EventTypes.Add(item);
            noteRepo = Application.Current.Handler.MauiContext.Services.GetService<INoteRepository>();

            //Page.Initialize();
            //Task.Run(InitializeAsync);

            if (AddNotePage.SelectedNote != null)
            {
                InitializeNote(AddNotePage.SelectedNote);
                ConfirmCommand = new Command(async () => await UpdateNote());
                IsDeleteEnabled= true;
            }
            else
                ConfirmCommand = new Command(async () => await CreateNote());
        }
        public async Task DeleteNote()
        {
            await noteRepo.DeleteNoteAsync(AddNotePage.SelectedNote.Id);
            NavigateBackCommand.Execute(null);
            await MainPage.Instance.ViewModel.SetFilteredNotes();
        }
        public void InitializeNote(Note selectedNote)
        {
            SelectedEventType = selectedNote.EventType;
            SelectedDate = selectedNote.EventTime.Date;
            SelectedTime = selectedNote.EventTime.TimeOfDay;
            Title= selectedNote.Title;
            Content = selectedNote.Content;

           
        }
        private async Task UpdateNote()
        {
            Note note = AddNotePage.SelectedNote;
            note.EventType = SelectedEventType;
            note.Title = Title;
            note.Content = Content;
            note.EventTime = SelectedDate.Date + SelectedTime;
            await noteRepo.UpdateNoteAsync(note);
            NavigateBackCommand.Execute(null);
            await MainPage.Instance.ViewModel.SetFilteredNotes();
        }
        private async Task CreateNote()
        {
            Note note = new Note()
            {
                Title = _title,
                Content = _content,
                EventType = SelectedEventType,
                EventTime = SelectedDate.Date + SelectedTime,
            };
            note = await noteRepo.CreateNoteAsync(note);
            //var notes = await noteRepo.GetAllNotesAsync();
            NavigateBackCommand.Execute(null);
            await MainPage.Instance.ViewModel.SetFilteredNotes();
        }
        //private async Task InitializeAsync()
        //{

        //    try
        //    {
        //        var eventTypes = await eventRepo.GetAllEventTypesAsync();
        //        //var newCollection = new ObservableCollection<EventType>(eventTypes);
        //        await MainThread.InvokeOnMainThreadAsync(() =>
        //        {
        //            foreach (var item in eventTypes)
        //                EventTypes.Add(item);
        //        });
        //        SelectedDate = DateTime.Now;

        //        Page.Initialize();
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}
    }
}
