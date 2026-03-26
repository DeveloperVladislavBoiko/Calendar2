using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Calendar
{
    public class Data : INotifyPropertyChanged
    {
        private TimeOnly _time;
        private string _nameEvent;
        private string _opisanie;
        private string _additionalInformation;
        private string _itog;
        private DateTime _date ;
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(); }
        }

        public TimeOnly TimeString
        {
            get => _time;
            set { _time = value; OnPropertyChanged(); }
        }

        public string NameEventString
        {
            get => _nameEvent;
            set { _nameEvent = value; OnPropertyChanged(); }
        }

        public string Opisanie
        {
            get => _opisanie;
            set { _opisanie = value; OnPropertyChanged(); }
        }

        public string ItogString
        {
            get => _itog;
            set { _itog = value; OnPropertyChanged(); }
        }

        public string AdditionalInformationString
        {
            get => _additionalInformation;
            set { _additionalInformation = value; OnPropertyChanged(); }
        }

        public Data()
        {
            _time = new TimeOnly(0,0);
            _nameEvent = "";
            _opisanie = "";
            _additionalInformation = "";
            _itog = "";
            _date = DateTime.Today;
        }

        public override string ToString()
        {
            return TimeString+ " - "+NameEventString;
        }
    }
}
