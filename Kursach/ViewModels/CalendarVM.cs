using Kursach.Data;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Data;
using System.Xml.Linq;

namespace Kursach.ViewModels
{
    // TODO исправить непонятное блокирование формы после использования календаря
    public class CalendarVM : BaseVM, INotifyPropertyChanged
    {
        private ApplicationContext db = ApplicationContext.db;
        public static CalendarVM VM { get; } = new CalendarVM();
        public event EventHandler ItemSelectEvent;
        private DateTime? selectedCalendarDate;

        public DateTime? SelectedCalendarDate { get
            {
                return selectedCalendarDate;
            }
            set 
            {
                selectedCalendarDate = value;
                HolidayPresentsView.Refresh();
                OnPropertyChanged("SelectedCalendarDate");
                bool flag = false;
                foreach(Holiday holiday in db.Holidays)
                {
                    if (holiday.Date == value)
                    {
                        SelectedViewDate = holiday.Name;
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    SelectedViewDate = "Праздник не выбран";
                }
            }
        }
        private Holiday? filterHoliday;
        public Holiday? FilterHoliday
        {
            get
            {
                return filterHoliday;
            }
            set
            {
                filterHoliday = value;
                HolidayPresentsView.Refresh();
                OnPropertyChanged("FilterHoliday");
            }
        }
        private Present? filterPresent;
        public Present? FilterPresent
        {
            get
            {
                return filterPresent;
            }
            set
            {
                filterPresent = value;
                HolidayPresentsView.Refresh();
                OnPropertyChanged("FilterPresent");
            }
        }
        private Person? filterPerson;
        public Person? FilterPerson
        {
            get
            {
                return filterPerson;
            }
            set
            {
                filterPerson = value;
                HolidayPresentsView.Refresh();
                OnPropertyChanged("FilterPerson");
            }
        }
        private string selectedViewDate = "Праздник не выбран";
        public string SelectedViewDate
        {
            get
            {
                return selectedViewDate;
            }
            set
            {
                selectedViewDate = value;
                OnPropertyChanged("SelectedViewDate");
            }
        }
        private int selectedListIndex = -1;
        public int SelectedListIndex
        {
            get
            {
                return selectedListIndex;
            }
            set
            {
                selectedListIndex = value;
                if (value >= 0)
                {
                    ItemSelectEvent.Invoke(HolidayPresentsView.Cast<HolidayPresent>().ElementAt(value), EventArgs.Empty);
                }
                OnPropertyChanged("SelectedListItem");
            }
        }
        public ICollectionView HolidayPresentsView { get; set; }
        public ObservableCollection<HolidayPresent> HolidayPresents { get; set; }
        public ObservableCollection<Holiday> Holidays { get; set; }
        public ObservableCollection<Present> Presents { get; set; }
        public ObservableCollection<Person> People { get; set; }
        private CalendarVM()
        {
            db.Database.EnsureCreated();
            db.HolidayPresents.Load();
            db.Holidays.Load();
            db.Presents.Load();
            db.People.Load();
            HolidayPresents = db.HolidayPresents.Local.ToObservableCollection();
            Holidays = db.Holidays.Local.ToObservableCollection();
            Presents = db.Presents.Local.ToObservableCollection();
            People = db.People.Local.ToObservableCollection();
            HolidayPresentsView = CollectionViewSource.GetDefaultView(HolidayPresents);
            HolidayPresentsView.Filter = FilterPredicate;
        }
        private bool FilterPredicate(object obj)
        {
            //if (obj is not HolidayPresent present)
            //    return false;
            //if (!SelectedCalendarDate.HasValue)
            //    return true;
            //if (SelectedCalendarDate.HasValue && db.Holidays.Any(h=>h.Date == SelectedCalendarDate))
            //    return present.Holiday.Date.Equals(SelectedCalendarDate);
            //return true;
            if (obj is not HolidayPresent holidaypresent)
            {
                return false;
            }
            var predicates = new List<Func<HolidayPresent, bool>>();
            if (FilterHoliday != null)
                predicates.Add(x => x.Holiday == FilterHoliday);
            if (FilterPresent != null)
                predicates.Add(x => x.Present == FilterPresent);
            if (FilterPerson != null)
                predicates.Add(x => x.Person == FilterPerson);
            if (SelectedCalendarDate.HasValue && db.Holidays.Any(h => h.Date.Equals(SelectedCalendarDate)))
                predicates.Add(x => x.Holiday.Date.Equals(SelectedCalendarDate));
            return predicates.All(p => p(holidaypresent));
        }
        private RelayCommand removeFilters;
        public RelayCommand RemoveFilters
        {
            get
            {
                return removeFilters ??
                  (removeFilters = new RelayCommand(obj =>
                  {
                      FilterHoliday = null;
                      FilterPerson = null;
                      FilterPresent = null;
                      SelectedCalendarDate = null;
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
