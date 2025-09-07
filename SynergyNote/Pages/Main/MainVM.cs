using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using SynergyNote.Common;
using SynergyNote.Pages.AddNote;
using SynergyNote.DAO.Interfaces;
using SynergyNote.Models;

namespace SynergyNote.Pages.Main
{
    public class MainVM:BaseViewModel
    {
        public ICommand NavigateToAddNoteCommand { get; }

        INoteRepository noteRepo;

        public ObservableCollection<Note> Notes { get; set; }
        public ObservableCollection<string> EventTypes { get; set; }
        private string _filterEventType = " ";
        public string FilterEventType { get => _filterEventType; set { if (SetProperty(ref _filterEventType, value)) _ = SetFilteredNotes(); } }
        private MainPage Page;
        private bool _hasStartDate;
        public bool HasStartDate
        {
            get => _hasStartDate;
            set { if (SetProperty(ref _hasStartDate, value)) { Page.Initialize(); _ = SetFilteredNotes(); } }
        }
        private DateTime _startDate = DateTime.Now - TimeSpan.FromDays(1);
        public DateTime StartDate { get => _startDate; set { if (SetProperty(ref _startDate, value)) _ = SetFilteredNotes(); } }

        private bool _hasEndDate;
        public bool HasEndDate
        {
            get => _hasEndDate;
            set { if (SetProperty(ref _hasEndDate, value)) { Page.Initialize(); _ = SetFilteredNotes(); } }
        }
        private DateTime _endDate = DateTime.Now;
        public DateTime EndDate { get => _endDate; set { if (SetProperty(ref _endDate, value)) _ = SetFilteredNotes(); } }

        private string _textFilter;
        public string TextFilter { get => _textFilter; set { if (SetProperty(ref _textFilter, value)) _ = SetFilteredNotes(); } }
        public MainVM(MainPage page)
        {
            Page = page;

           
            NavigateToAddNoteCommand = new Command(async () => {
                AddNotePage.SelectedNote = null;
                await Shell.Current.GoToAsync(nameof(AddNotePage)); 
            });

            Notes = new ObservableCollection<Note>();
            EventTypes = new ObservableCollection<string>();
            EventTypes.Add(" ");
            foreach (string item in MainPage.NoteEvents) EventTypes.Add(item);
            noteRepo = Application.Current.Handler.MauiContext.Services.GetService<INoteRepository>();


            //Page.Initialize();
            //Task.Run(InitializeAsync);
        }
        public async Task SetFilteredNotes()
        {
           
            var notes = await noteRepo.GetFilteredNotes(FilterEventType, HasStartDate ? StartDate : null,
                 HasEndDate ? EndDate : null, TextFilter, 0, Parameters.NotesOnPage);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                Notes.Clear();
                foreach (var item in notes)
                    Notes.Add(item);

            });

        }
        //private async Task InitializeAsync()
        //{

        //    try
        //    {
        //        var eventTypes = await eventRepo.GetAllEventTypesAsync();
        //        eventTypes.Add(new EventType() { Id = 0, Name = "Все" });


        //        await MainThread.InvokeOnMainThreadAsync(() =>
        //        {
        //            foreach (var item in eventTypes)
        //                EventTypes.Add(item);

        //            FilterEventType = eventTypes.FirstOrDefault(t => t.Id == 0);

        //            Page.Initialize();
        //        });

        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}

    }
}
