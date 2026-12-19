using Kursach.Data;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;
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

namespace Kursach.ViewModels
{
    public class PresentsVM : BaseVM, INotifyPropertyChanged
    {
        private ApplicationContext db = ApplicationContext.db;
        public static PresentsVM VM { get; } = new PresentsVM();
        public event EventHandler ItemSelectEvent;
        public ObservableCollection<Present> Presents { get; set; }
        public ICollectionView PresentsView { get; set; }
        private string filterName;
        public string FilterName
        {
            get
            {
                return filterName;
            }
            set
            {
                filterName = value;
                PresentsView.Refresh();
                OnPropertyChanged("FilterName");
            }
        }
        private double filterMinPrice = 0;
        public double FilterMinPrice
        {
            get
            {
                return filterMinPrice;
            }
            set
            {
                filterMinPrice = value;
                PresentsView.Refresh();
                OnPropertyChanged("FilterMinPrice");
            }
        }
        private double filterMaxPrice;
        public double FilterMaxPrice
        {
            get
            {
                return filterMaxPrice;
            }
            set
            {
                filterMaxPrice = value;
                if (!flag)
                {
                    PresentsView.Refresh();
                }
                OnPropertyChanged("FilterMaxPrice");
            }
        }
        private bool flag = true;
        private int selectedIndex = -1;
        public int SelectedIndex
        {
            get
            {
                return selectedIndex;
            }
            set
            {
                selectedIndex = value;
                if (value >= 0)
                {
                    ItemSelectEvent.Invoke(PresentsView.Cast<Present>().ElementAt(value), EventArgs.Empty);
                }
                OnPropertyChanged("SelectedIndex");
            }
        }
        private PresentsVM()
        {
            db.Database.EnsureCreated();
            db.Presents.Load();
            Presents = db.Presents.Local.ToObservableCollection();
            PresentsView = CollectionViewSource.GetDefaultView(Presents);
            FilterMaxPrice = db.Presents.Max(p => p.Price);
            flag = false;
            PresentsView.Filter = ApplyFilters;
        }
        private bool ApplyFilters(object obj)
        {
            if (obj is not Present present)
            {
                return false;
            }
            var predicates = new List<Func<Present, bool>>();
            if (FilterName != null)
                predicates.Add(x => x.Name.Contains(FilterName));
            if (FilterMinPrice >= 0 && FilterMinPrice <= FilterMaxPrice)
                predicates.Add(x => x.Price >= FilterMinPrice);
            if (FilterMaxPrice >= 0 && FilterMaxPrice >= FilterMinPrice)
                predicates.Add(x => x.Price <= FilterMaxPrice);
            return predicates.All(p => p(present));
        }
        private RelayCommand removeFilters;
        public RelayCommand RemoveFilters
        {
            get
            {
                return removeFilters ??
                  (removeFilters = new RelayCommand(obj =>
                  {
                      FilterName = string.Empty;
                      FilterMinPrice = 0;
                      FilterMaxPrice = db.Presents.Max(p => p.Price);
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
