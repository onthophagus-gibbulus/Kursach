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
        public CalendarVM()
        {
            db.Database.EnsureCreated();
            db.HolidayPresents.Load();
            HolidayPresents = db.HolidayPresents.Local.ToObservableCollection();
            HolidayPresentsView = CollectionViewSource.GetDefaultView(HolidayPresents);
            HolidayPresentsView.Filter = FilterPredicate;
        }
        private bool FilterPredicate(object obj)
        {
            if (obj is not HolidayPresent present)
                return false;
            if (!SelectedCalendarDate.HasValue)
                return true;
            if (SelectedCalendarDate.HasValue && db.Holidays.Any(h=>h.Date == SelectedCalendarDate))
                return present.Holiday.Date.Equals(SelectedCalendarDate);
            return true;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
