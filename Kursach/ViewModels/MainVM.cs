using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Controls;
using System.Windows.Data;
using Kursach.Data;
using Kursach.Models;
using Kursach.ViewModels.Edits;
using Kursach.Views.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace Kursach.ViewModels
{
    public class MainVM : INotifyPropertyChanged
    {
        public static object TempObject { get; set; } = null;
        private bool isCreateButtonEnabled = true;
        private bool isUpdateButtonEnabled = false;
        private bool isDeleteButtonEnabled = false;
        private bool isViewListButtonEnabled = false;
        public bool IsCreateButtonEnabled
        {
            get
            {
                return isCreateButtonEnabled;
            }
            set
            {
                isCreateButtonEnabled = value;
                OnPropertyChanged("IsCreateButtonEnabled");
            }
        }
        public bool IsUpdateButtonEnabled
        {
            get
            {
                return isUpdateButtonEnabled;
            }
            set
            {
                isUpdateButtonEnabled = value;
                OnPropertyChanged("IsUpdateButtonEnabled");
            }
        }
        public bool IsDeleteButtonEnabled
        {
            get
            {
                return isDeleteButtonEnabled;
            }
            set
            {
                isDeleteButtonEnabled = value;
                OnPropertyChanged("IsDeleteButtonEnabled");
            }
        }
        public bool IsViewListButtonEnabled
        {
            get
            {
                return isViewListButtonEnabled;
            }
            set
            {
                isViewListButtonEnabled = value;
                OnPropertyChanged("IsViewListButtonEnabled");
            }
        }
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
        ICollectionView HolidaysView { get; set; }
        ICollectionView PresentsView { get; set; }
        ICollectionView PeopleView { get; set; }
        public MainVM()
        {
            if (db.Database.EnsureCreated())
            {
                db.People.AddRange(TestData.People);
                db.Categories.AddRange(TestData.Categories);
                db.Presents.AddRange(TestData.Presents);
                db.Holidays.AddRange(TestData.Holidays);
                db.HolidayPresents.AddRange(TestData.HolidayPresents);
                db.SaveChanges();
            }
            HolidaysView = CollectionViewSource.GetDefaultView(db.Holidays.Local.ToObservableCollection());
            PresentsView = CollectionViewSource.GetDefaultView(db.Presents.Local.ToObservableCollection());
            PeopleView = CollectionViewSource.GetDefaultView(db.People.Local.ToObservableCollection());
            PeopleVM.VM.ItemSelectEvent += TakeItem;
            HolidaysVM.VM.ItemSelectEvent += TakeItem;
            PresentsVM.VM.ItemSelectEvent += TakeItem;
            CalendarVM.VM.ItemSelectEvent += TakeItem;
            HolidaysEditVM.EditVM.HolidaysChanged += HideEditView;
            PeopleEditVM.EditVM.PeopleChanged += HideEditView;
            PresentsEditVM.EditVM.PresentChanged += HideEditView;
            HolidayPresentsEditVM.EditVM.HolidayPresentChanged += HideEditView;
            SelectedVM = CalendarVM.VM;
            UpdateDates();
        }
        private RelayCommand selectPeopleCommand;
        public RelayCommand SelectPeopleCommand
        {
            get
            {
                return selectPeopleCommand ??
                  (selectPeopleCommand = new RelayCommand(obj =>
                  {
                      TempObject = null;
                      SelectedVM = PeopleVM.VM;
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
                      //HolidaysVM holidaysVM = new HolidaysVM();
                      //HolidaysVM.VM.ItemSelectEvent += TakeItem;

                      TempObject = null;
                      SelectedVM = HolidaysVM.VM;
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
                      TempObject = null;
                      SelectedVM = PresentsVM.VM;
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
                      HolidaysView.Filter = null;
                      PresentsView.Filter = null;
                      PeopleView.Filter = null;
                      TempObject = null;
                      SelectedVM = CalendarVM.VM;
                  }));
            }
        }
        private RelayCommand addObjectCommand;
        public RelayCommand AddObjectCommand
        {
            get
            {
                return addObjectCommand ??
                  (addObjectCommand = new RelayCommand(obj =>
                  {
                      if (SelectedVM != null)
                      {
                          if (SelectedVM is PeopleVM)
                          {
                              PeopleEditVM.EditVM.Person = null;
                              SelectedVM = PeopleEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                          else if (SelectedVM is CalendarVM)
                          {
                              HolidayPresentsEditVM.EditVM.HolidayPresent = null;
                              SelectedVM = HolidayPresentsEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                          else if (SelectedVM is PresentsVM)
                          {
                              PresentsEditVM.EditVM.Present = null;
                              SelectedVM = PresentsEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                          else if (SelectedVM is HolidaysVM)
                          {
                              HolidaysEditVM.EditVM.Holiday = null;
                              SelectedVM = HolidaysEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                      }
                  }));
            }
        }
        private RelayCommand viewListCommand;
        public RelayCommand ViewListCommand
        {
            get
            {
                return viewListCommand ??
                  (viewListCommand = new RelayCommand(obj =>
                  {
                      if (SelectedVM != null)
                      {
                          if (SelectedVM is PeopleEditVM)
                          {
                              SelectedVM = PeopleVM.VM;
                              IsViewListButtonEnabled = false;
                          }
                          else if (SelectedVM is HolidayPresentsEditVM)
                          {
                              SelectedVM = CalendarVM.VM;
                              IsViewListButtonEnabled = false;
                          }
                          else if (SelectedVM is PresentsEditVM)
                          {
                              SelectedVM = PresentsVM.VM;
                              IsViewListButtonEnabled = false;
                          }
                          else if (SelectedVM is HolidaysEditVM)
                          {
                              SelectedVM = HolidaysVM.VM;
                              IsViewListButtonEnabled = false;
                          }
                      }
                      TempObject = null;
                      IsUpdateButtonEnabled = false;
                      IsDeleteButtonEnabled = false;
                  }));
            }
        }
        private RelayCommand editObjectCommand;
        public RelayCommand EditObjectCommand
        {
            get
            {
                return editObjectCommand ??
                  (editObjectCommand = new RelayCommand(obj =>
                  {
                      if (SelectedVM != null)
                      {
                          if (SelectedVM is PeopleVM && TempObject is Person person)
                          {
                              PeopleEditVM.EditVM.Person = person;
                              SelectedVM = PeopleEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                          else if (SelectedVM is CalendarVM && TempObject is HolidayPresent holidayPresent)
                          {
                              HolidayPresentsEditVM.EditVM.HolidayPresent = holidayPresent;
                              SelectedVM = HolidayPresentsEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                          else if (SelectedVM is PresentsVM && TempObject is Present present)
                          {
                              PresentsEditVM.EditVM.Present = present;
                              SelectedVM = PresentsEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                          else if (SelectedVM is HolidaysVM && TempObject is Holiday holiday)
                          {
                              //HolidaysEditVM editVM = new HolidaysEditVM(holiday);
                              //HolidaysEditVM.EditVM.HolidaysChanged += HideEditView;
                              HolidaysEditVM.EditVM.Holiday = holiday;
                              SelectedVM = HolidaysEditVM.EditVM;
                              IsViewListButtonEnabled = true;
                          }
                      }
                  }));
            }
        }
        private RelayCommand deleteObjectCommand;
        public RelayCommand DeleteObjectCommand
        {
            get
            {
                return deleteObjectCommand ??
                  (deleteObjectCommand = new RelayCommand(obj =>
                  {
                      if (TempObject is Holiday holiday)
                      {
                          // добавить оповещение пользователя об удалении
                          foreach (var holidaypresent in db.HolidayPresents)
                          {
                              if (holidaypresent.Holiday == holiday)
                              {
                                  db.HolidayPresents.Remove(holidaypresent);
                              }
                          }
                          db.Holidays.Remove(holiday);
                      }
                      else if (TempObject is Person person)
                      {
                          foreach (var holidaypresent in db.HolidayPresents)
                          {
                              if (holidaypresent.Person == person)
                                  db.HolidayPresents.Remove(holidaypresent);
                          }
                          db.People.Remove(person);
                      }
                      else if (TempObject is Present present)
                      {
                          foreach (var holidaypresent in db.HolidayPresents)
                              if (holidaypresent.Present == present)
                                  db.HolidayPresents.Remove(holidaypresent);
                          db.Presents.Remove(present);
                      }
                      else if (TempObject is HolidayPresent holidayPresent)
                      {
                          db.HolidayPresents.Remove(holidayPresent);
                      }
                      TempObject = null;
                      IsUpdateButtonEnabled = false;
                      IsDeleteButtonEnabled = false;
                      db.SaveChanges();
                      HolidaysView.Refresh();
                  }));
            }
        }
        public void TakeItem(object sender, EventArgs e)
        {
            TempObject = sender;
            if (TempObject != null)
            {
                IsUpdateButtonEnabled = true;
                IsDeleteButtonEnabled = true;
            }
            else
            {
                IsUpdateButtonEnabled = false;
                IsDeleteButtonEnabled = false;
            }
        }
        public void HideEditView(object sender, EventArgs e)
        {
            if (sender != null && sender is bool b)
            {
                if (b == true)
                {
                    if (SelectedVM is PeopleEditVM)
                    {
                        SelectedVM = PeopleVM.VM;
                        IsViewListButtonEnabled = false;
                    }
                    else if (SelectedVM is HolidayPresentsEditVM)
                    {
                        SelectedVM = CalendarVM.VM;
                        IsViewListButtonEnabled = false;
                    }
                    else if (SelectedVM is PresentsEditVM)
                    {
                        PresentsVM.VM.FilterMaxPrice = db.Presents.Max(p => p.Price);
                        SelectedVM = PresentsVM.VM;
                        IsViewListButtonEnabled = false;
                    }
                    else if (SelectedVM is HolidaysEditVM)
                    {
                        SelectedVM = HolidaysVM.VM;
                        IsViewListButtonEnabled = false;
                    }
                }
            }
            TempObject = null;
            IsUpdateButtonEnabled = false;
            IsDeleteButtonEnabled = false;
        }
        public void UpdateDates()
        {
            foreach (var holiday in db.Holidays)
            {
                if (holiday.Date < DateTime.Today)
                {
                    if (holiday.Category != null)
                    {
                        if (holiday.Category.Equals(db.Categories.FirstOrDefault(c => c.Name == "Ежегодный")))
                        {
                            holiday.Date = holiday.Date.AddYears(DateTime.Today.Year - holiday.Date.Year);
                        }
                        else if (holiday.Category.Equals(db.Categories.FirstOrDefault(c => c.Name == "Одноразовый")))
                        {
                            db.Holidays.Remove(holiday);
                        }
                    }
                }
            }
            db.SaveChanges();
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
