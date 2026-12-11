using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Controls;
using Kursach.Data;
using Kursach.Models;
using Kursach.Views.Controls;

namespace Kursach.ViewModels
{
    public class MainVM : INotifyPropertyChanged
    {
        private UserControl selectedControl;
        public UserControl SelectedControl 
        { 
            get
            {
                return selectedControl;
            }
            set
            {
                selectedControl = value;
                OnPropertyChanged("SelectedControl");
            }
        }
        public MainVM() 
        {
            SelectedControl = new CalendarControl();
            using (ApplicationContext db = new ApplicationContext())
            {
            }
        }
        private RelayCommand selectPeopleCommand;
        public RelayCommand SelectPeopleCommand
        {
            get
            {
                return selectPeopleCommand ??
                  (selectPeopleCommand = new RelayCommand(obj =>
                  {
                      SelectedControl = new PeopleControl();
                  }));
            }
        }
        private RelayCommand selectHolidayCommand;
        public RelayCommand SelectHolidayCommand
        {
            get
            {
                return selectHolidayCommand ??
                  (selectHolidayCommand = new RelayCommand(obj =>
                  {
                      SelectedControl = new HolidayControl();
                  }));
            }
        }
        private RelayCommand selectPresentsCommand;
        public RelayCommand SelectPresentsCommand
        {
            get
            {
                return selectPresentsCommand ??
                  (selectPresentsCommand = new RelayCommand(obj =>
                  {
                      SelectedControl = new PresentsControl();
                  }));
            }
        }
        private RelayCommand selectCalendarCommand;
        public RelayCommand SelectCalendarCommand
        {
            get
            {
                return selectCalendarCommand ??
                  (selectCalendarCommand = new RelayCommand(obj =>
                  {
                      SelectedControl = new CalendarControl();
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
