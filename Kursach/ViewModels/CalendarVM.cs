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
    // TODO исправить непонятное блокирование формы после использования календаря
    public class CalendarVM : BaseVM, INotifyPropertyChanged
    {
        private ApplicationContext db;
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
        private bool isEditButtonActive = false;
        private bool isDeleteButtonActive = false;
        public bool IsEditButtonActive
        {
            get
            {
                return isEditButtonActive;
            }
            set
            {
                isEditButtonActive = value;
                OnPropertyChanged("IsEditButtonActive");
            }
        }
        public bool IsDeleteButtonActive
        {
            get
            {
                return isDeleteButtonActive;
            }
            set
            {
                isDeleteButtonActive = value;
                OnPropertyChanged("IsDeleteButtonActive");
            }
        }
        private int selectedListIndex;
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
                    IsEditButtonActive = true;
                    IsDeleteButtonActive = true;
                }
                else
                {
                    IsEditButtonActive = false;
                    IsDeleteButtonActive = false;
                }
                OnPropertyChanged("SelectedListItem");
            }
        }
        public ICollectionView HolidayPresentsView { get; set; }
        public ObservableCollection<HolidayPresent> HolidayPresents { get; set; }
        public CalendarVM(ApplicationContext db)
        {
            db.Database.EnsureCreated();
            HolidayPresents = db.HolidayPresents.Local.ToObservableCollection();
            HolidayPresentsView = CollectionViewSource.GetDefaultView(HolidayPresents);
            HolidayPresentsView.Filter = FilterPredicate;
            this.db = db;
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
        private RelayCommand createAddWindow;
        public RelayCommand CreateAddWindow
        {
            get
            {
                return createAddWindow ??
                  (createAddWindow = new RelayCommand(obj =>
                  {
                      EditPresentsWindow window = new EditPresentsWindow(null, db);
                      if (window.ShowDialog() == true)
                      {
                          HolidayPresent holidayPresent = window.TempPresent;
                          holidayPresent.Id = HolidayPresents.Max(hp => hp.Id) + 1;
                          HolidayPresents.Add(holidayPresent);
                          db.SaveChanges();
                          SelectedListIndex = -1;
                      }    
                  }));
            }
        }
        private RelayCommand createEditWindow;
        public RelayCommand CreateEditWindow
        {
            get
            {
                return createEditWindow ??
                  (createEditWindow = new RelayCommand(obj =>
                  {
                      var selectedViewItem = HolidayPresentsView.Cast<HolidayPresent>().ElementAtOrDefault(SelectedListIndex);
                      if (selectedViewItem != null)
                      {
                          EditPresentsWindow window = new EditPresentsWindow(selectedViewItem, db);
                          if (window.ShowDialog() == true)
                          {
                              HolidayPresent holidayPresent = window.TempPresent;
                              int viewItemIndexInCollection = HolidayPresents.IndexOf(selectedViewItem);
                              HolidayPresents[viewItemIndexInCollection].Holiday = holidayPresent.Holiday;
                              HolidayPresents[viewItemIndexInCollection].Person = holidayPresent.Person;
                              HolidayPresents[viewItemIndexInCollection].Present = holidayPresent.Present;
                              db.SaveChanges();
                              HolidayPresentsView.Refresh();
                              SelectedListIndex = -1;
                          }
                      }
                  }));
            }
        }
        private RelayCommand deleteHolidayPresent;
        public RelayCommand DeleteHolidayPresent
        {
            get
            {
                return deleteHolidayPresent ??
                  (deleteHolidayPresent = new RelayCommand(obj =>
                  {
                      var selectedViewItem = HolidayPresentsView.Cast<HolidayPresent>().ElementAtOrDefault(SelectedListIndex);
                      if (selectedViewItem != null)
                      {
                          //if(HolidayPresents.Any(hp => hp.Equals(selectedViewItem)))
                          //{
                              db.HolidayPresents.Remove(selectedViewItem);
                              db.SaveChanges();
                              HolidayPresentsView.Refresh();
                              SelectedListIndex = -1;
                          //}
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
