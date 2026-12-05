using Kursach.Data;
using Kursach.Models;
using Kursach.Views.Windows;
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
    // TODO исправить непонятное блокирование формы после фильтрации
    public class CalendarVM : INotifyPropertyChanged
    {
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
                foreach(Holiday holiday in TestData.Holidays)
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
        public ICollectionView HolidayPresentsView { get; set; }
        public ObservableCollection<HolidayPresent> HolidayPresents { get; set; }
        public CalendarVM()
        {
            HolidayPresents = TestData.HolidayPresents;
            HolidayPresentsView = CollectionViewSource.GetDefaultView(HolidayPresents);
            HolidayPresentsView.Filter = FilterPredicate;
        }
        private bool FilterPredicate(object obj)
        {
            if (obj is not HolidayPresent present)
                return false;
            if (!SelectedCalendarDate.HasValue)
                return true;
            if (SelectedCalendarDate.HasValue && TestData.Holidays.Any(h=>h.Date == SelectedCalendarDate))
                return present.Holiday.Date.Equals(SelectedCalendarDate);
            return true;
        }
        private RelayCommand createEditWindow;
        public RelayCommand CreateEditWindow
        {
            get
            {
                return createEditWindow ??
                  (createEditWindow = new RelayCommand(obj =>
                  {
                      EditPresentsWindow window = new EditPresentsWindow();
                      if (window.ShowDialog() == true)
                      {
                          TestData.HolidayPresents.Add(window.TempPresent);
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
