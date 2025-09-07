using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SynergyNote.Models
{
    public class Note : INotifyPropertyChanged
    {
        private int _id;
        private string _eventType;
        private string _title;
        private string _content;
        private DateTime _eventTime;
        private DateTime _createdAt;
        private DateTime _updatedAt;

        public event PropertyChangedEventHandler PropertyChanged;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value, nameof(Id));
        }

        public string EventType
        {
            get => _eventType;
            set => SetProperty(ref _eventType, value, nameof(EventType));
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value, nameof(Title));
        }

        public string Content
        {
            get => _content;
            set => SetProperty(ref _content, value, nameof(Content));
        }

        public DateTime EventTime
        {
            get => _eventTime;
            set => SetProperty(ref _eventTime, value, nameof(EventTime));
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set => SetProperty(ref _createdAt, value, nameof(CreatedAt));
        }

        public DateTime UpdatedAt
        {
            get => _updatedAt;
            set => SetProperty(ref _updatedAt, value, nameof(UpdatedAt));
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(storage, value))
                return false;

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
