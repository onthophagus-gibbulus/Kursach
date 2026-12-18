using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using Kursach.Data;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursach.ViewModels
{
    public class HolidaysVM : BaseVM, INotifyPropertyChanged
    {
        public static HolidaysVM VM { get; } = new HolidaysVM();
        public event EventHandler ItemSelectEvent;
        private ApplicationContext db = ApplicationContext.db;
        private string name;
        private DateTime? selectedDate;
        private HolidayCategory? selectedCategory;
        private string mode;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public DateTime? SelectedDate
        {
            get { return selectedDate; }
            set
            {
                selectedDate = value;
                OnPropertyChanged("SelectedDate");
            }
        }
        public HolidayCategory? SelectedCategory
        {
            get
            {
                return selectedCategory;
            }
            set
            {
                selectedCategory = value;
                OnPropertyChanged("SelectedCategory");
            }
        }
        private DateTime? filterDate;
        private HolidayCategory? filterCategory;
        public DateTime? FilterDate
        {
            get { return filterDate; }
            set
            {
                filterDate = value;
                HolidaysView.Refresh();
                OnPropertyChanged("FilterDate");
            }
        }
        public HolidayCategory? FilterCategory
        {
            get
            {
                return filterCategory;
            }
            set
            {
                filterCategory = value;
                HolidaysView.Refresh();
                OnPropertyChanged("FilterCategory");
            }
        }
        private int selectedListIndex = -1;
        public int SelectedListIndex { 
            get 
            { 
                return selectedListIndex;
            }
            set
            {
                selectedListIndex = value;
                if (value >= 0)
                {
                    ItemSelectEvent.Invoke(HolidaysView.Cast<Holiday>().ElementAt(value), EventArgs.Empty);
                }
                OnPropertyChanged("SelectedListIndex");
            } 
        }
        public ObservableCollection<Holiday> Holidays { get; set; }
        public ICollectionView HolidaysView { get; set; }
        public List<HolidayCategory> Categories { get; set; }
        public HolidaysVM() 
        {
            db.Database.EnsureCreated();
            db.Holidays.Load();
            db.Categories.Load();
            Holidays = db.Holidays.Local.ToObservableCollection();
            HolidaysView = CollectionViewSource.GetDefaultView(Holidays);
            HolidaysView.Filter = ApplyFilters;
            Categories = db.Categories.Local.ToList();
        }
        private bool ApplyFilters(object obj)
        {
            if (obj is not Holiday holiday) 
            { 
                return false;
            }
            var predicates = new List<Func<Holiday, bool>>();
            if (FilterCategory != null)
                predicates.Add(x => x.Category == FilterCategory);
            if (FilterDate.HasValue && Holidays.Any(h => h.Date.Equals(FilterDate)))
                predicates.Add(x => x.Date.Equals(FilterDate));
            return predicates.All(p => p(holiday));
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
