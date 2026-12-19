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
using static System.Net.Mime.MediaTypeNames;

namespace Kursach.ViewModels
{
    public class PeopleVM : BaseVM, INotifyPropertyChanged
    {
        private ApplicationContext db = ApplicationContext.db;
        public static PeopleVM VM { get; } = new PeopleVM();
        public event EventHandler ItemSelectEvent;
        public ObservableCollection<Person> People { get; set; }
        public ICollectionView PeopleView { get; set; }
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
                PeopleView.Refresh();
                OnPropertyChanged("FilterName");
            }
        }
        private string filterRelation;
        public string FilterRelation
        {
            get
            {
                return filterRelation;
            }
            set
            {
                filterRelation = value;
                PeopleView.Refresh();
                OnPropertyChanged("FilterRelation");
            }
        }
        private DateTime? filterDate;
        public DateTime? FilterDate
        {
            get { return filterDate; }
            set
            {
                filterDate = value;
                PeopleView.Refresh();
                OnPropertyChanged("FilterDate");
            }
        }
        private int selectedIndex = -1;
        public int SelectedIndex { get
            {
                return selectedIndex;
            }
            set
            {
                selectedIndex = value;
                if (value >= 0)
                {
                    ItemSelectEvent.Invoke(PeopleView.Cast<Person>().ElementAt(value), EventArgs.Empty);
                }
                OnPropertyChanged("SelectedIndex");
            }
        }
        private PeopleVM() 
        {
            db.Database.EnsureCreated();
            db.People.Load();
            People = db.People.Local.ToObservableCollection();
            PeopleView = CollectionViewSource.GetDefaultView(People);
            PeopleView.Filter = ApplyFilters;
        }
        private bool ApplyFilters(object obj)
        {
            if (obj is not Person person)
            {
                return false;
            }
            var predicates = new List<Func<Person, bool>>();
            if (FilterName != null)
                predicates.Add(x => x.Name.Contains(FilterName));
            if (FilterRelation != null)
                predicates.Add(x => x.Relation.Contains(FilterRelation));
            if (FilterDate.HasValue && People.Any(h => h.BirthDate.Equals(FilterDate)))
                predicates.Add(x => x.BirthDate.Equals(FilterDate));
            return predicates.All(p => p(person));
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
                      FilterRelation = string.Empty;
                      FilterDate = null;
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
