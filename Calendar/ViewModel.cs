using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows.Input;

namespace Calendar
{
    public class ViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public ObservableCollection<Data> AllEvents { get; }
        public ObservableCollection<Data> DayEvents { get; }

        private Data selectedEvent;
        public Data SelectedEvent
        {
            get => selectedEvent;
            set { selectedEvent = value; OnPropertyChanged(); }
        }

        private DateTime? selectedDate;
        public DateTime? SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
                UpdateDayEvents();
            }
        }

        private const string FileName = "data.json";

        public ViewModel()
        {
            AllEvents = new ObservableCollection<Data>();
            DayEvents = new ObservableCollection<Data>();

            AddCommand = new RelayCommand(AddEvent, CanAddEvent);
            SaveCommand = new RelayCommand(SaveData);
            DeleteCommand = new RelayCommand(DeleteEvent, CanDeleteEvent);

            LoadData();
        }

        private void UpdateDayEvents()
        {
            DayEvents.Clear();
            if (selectedDate.HasValue)
            {
                foreach (var ev in AllEvents)
                {
                    if (ev.Date.Date == selectedDate.Value.Date)
                        DayEvents.Add(ev);
                }
            }
        }

        private bool CanAddEvent(object parameter) => selectedDate.HasValue;

        private void AddEvent(object parameter)
        {
            var newEvent = new Data { Date = selectedDate.Value.Date };
            AllEvents.Add(newEvent);
            DayEvents.Add(newEvent);
            SelectedEvent = newEvent;
            SaveData(parameter);
        }

        private bool CanDeleteEvent(object parameter) => selectedEvent != null;

        private void DeleteEvent(object parameter)
        {
            if (selectedEvent != null)
            {
                AllEvents.Remove(selectedEvent);
                DayEvents.Remove(selectedEvent);
                selectedEvent = null;
                SaveData(parameter);
            }
        }

        private void SaveData(object parameter)
        {
            string json = JsonSerializer.Serialize(AllEvents, new JsonSerializerOptions());
            File.WriteAllText(FileName, json, Encoding.UTF8);
            UpdateDayEvents();
        }

        private void LoadData() ////////////////////////// этот метод взял готовый но разобрал 
        {
            if (!File.Exists(FileName)) return;

            string json = File.ReadAllText(FileName, Encoding.UTF8);
            var loaded = JsonSerializer.Deserialize<ObservableCollection<Data>>(json);

            if (loaded != null)
            {
                AllEvents.Clear();
                foreach (var item in loaded)
                    AllEvents.Add(item);
                UpdateDayEvents();
            }
        }
    }
}