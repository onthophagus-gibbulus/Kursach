using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Controls;
using Kursach.Data;
using Kursach.Models;
using Kursach.Views.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace Kursach.ViewModels
{
    public class MainVM : INotifyPropertyChanged
    {
        
        internal ApplicationContext db = ApplicationContext.db;
        private BaseVM selectedVM;
        public BaseVM SelectedVM 
        { 
            get
            {
                return selectedVM;
            }
            set
            {
                selectedVM = value;
                OnPropertyChanged("SelectedVM");
            }
        }
        public MainVM() 
        {
            SelectedVM = new CalendarVM(db);
            db.Database.EnsureCreated();
            db.People.AddRange(TestData.People);
            db.Categories.AddRange(TestData.Categories);
            db.Presents.AddRange(TestData.Presents);
            db.Holidays.AddRange(TestData.Holidays);
            db.HolidayPresents.AddRange(TestData.HolidayPresents);
            db.SaveChanges();
        }
        private RelayCommand selectPeopleCommand;
        public RelayCommand SelectPeopleCommand
        {
            get
            {
                return selectPeopleCommand ??
                  (selectPeopleCommand = new RelayCommand(obj =>
                  {
                      SelectedVM = new PeopleVM(db);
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
                      SelectedVM = new HolidaysVM(db);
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
                      SelectedVM = new PresentsVM(db);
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
                      SelectedVM = new CalendarVM(db);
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
