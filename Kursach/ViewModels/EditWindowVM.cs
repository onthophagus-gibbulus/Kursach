using Kursach.Data;
using Kursach.Models;
using Kursach.Views.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Kursach.ViewModels
{
    public class EditWindowVM : INotifyPropertyChanged
    {
        public event EventHandler Dialog;
        private Holiday selectedHoliday;
        private Person selectedPerson;
        private Present selectedPresent;
        public Holiday SelectedHoliday {  
            get 
            { 
                return selectedHoliday; 
            } 
            set
            {
                selectedHoliday = value;
                OnPropertyChanged("SelectedHoliday");
            }
        }
        public Person SelectedPerson
        {
            get
            {
                return selectedPerson;
            }
            set
            {
                selectedPerson = value;
                OnPropertyChanged("SelectedPerson");
            }
        }
        public Present SelectedPresent
        {
            get
            {
                return selectedPresent;
            }
            set
            {
                selectedPresent = value;
                OnPropertyChanged("SelectedPresent");
            }
        }
        public HolidayPresent TempPresent { get; set; }
        public ObservableCollection<Holiday> Holidays { get; set; }
        public ObservableCollection<Person> People { get; set; }
        public ObservableCollection<Present> Presents { get; set; }
        public EditWindowVM()
        {
            Holidays = TestData.Holidays;
            People = TestData.People;
            Presents = TestData.Presents;
        }
        private RelayCommand cancelEditCommand;
        public RelayCommand CancelEditCommand
        {
            get
            {
                return cancelEditCommand ??
                  (cancelEditCommand = new RelayCommand(obj =>
                  {
                      Dialog.Invoke(null, EventArgs.Empty);
                  }));
            }
        }
        private RelayCommand saveEditCommand;
        public RelayCommand SaveEditCommand
        {
            get
            {
                return saveEditCommand ??
                  (saveEditCommand = new RelayCommand(obj =>
                  {
                      if (SelectedHoliday != null && SelectedPerson != null && SelectedPresent != null)
                      {
                          TempPresent = new HolidayPresent(0, SelectedHoliday, SelectedPerson, SelectedPresent);
                          Dialog.Invoke(TempPresent, EventArgs.Empty);
                      }
                  }));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
