using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using Kursach.Data;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursach.ViewModels
{
    public class HolidaysVM : BaseVM, INotifyPropertyChanged
    {
        private ApplicationContext db;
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
        private int selectedListIndex = -1;
        public int SelectedListIndex { 
            get 
            { 
                return selectedListIndex;
            }
            set 
            {
                if (value >= 0)
                {
                    IsEditButtonActive = true;
                    IsDeleteButtonActive = true;
                    Name = Holidays[value].Name;
                    SelectedDate = Holidays[value].Date;
                    SelectedCategory = Holidays[value].Category;
                }
                else
                {
                    IsEditButtonActive = false;
                    IsDeleteButtonActive = false;
                }
                selectedListIndex = value;
                OnPropertyChanged("SelectedListIndex");
            } 
        }
        private bool isAddButtonActive = true;
        private bool isEditButtonActive = false;
        private bool isDeleteButtonActive = false;
        private bool isEditPanelActive = false;
        private bool isListActive = true;
        public bool IsAddButtonActive
        {
            get { return isAddButtonActive; }
            set
            {
                isAddButtonActive = value;
                OnPropertyChanged("IsAddButtonActive");
            }
        }
        public bool IsEditButtonActive
        {
            get { return isEditButtonActive; }
            set
            {
                isEditButtonActive = value;
                OnPropertyChanged("IsEditButtonActive");
            }
        }
        public bool IsDeleteButtonActive
        {
            get { return isDeleteButtonActive; }
            set
            {
                isDeleteButtonActive = value;
                OnPropertyChanged("IsDeleteButtonActive");
            }
        }
        public bool IsEditPanelActive
        {
            get
            {
                return isEditPanelActive;
            }
            set
            {
                isEditPanelActive = value;
                OnPropertyChanged("IsEditPanelActive");
            }
        }
        public bool IsListActive
        {
            get
            {
                return isListActive;
            }
            set
            {
                isListActive = value;
                OnPropertyChanged("IsListActive");
            }
        }
        public ObservableCollection<Holiday> Holidays { get; set; }
        public List<HolidayCategory> Categories { get; set; }
        public HolidaysVM(ApplicationContext db) 
        {
            db.Database.EnsureCreated();
            db.Holidays.Load();
            db.Categories.Load();
            Holidays = db.Holidays.Local.ToObservableCollection();
            Categories = db.Categories.Local.ToList();
            this.db = db;
        }
        private RelayCommand activateAddCommand;
        public RelayCommand ActivateAddCommand
        {
            get
            {
                return activateAddCommand ??
                  (activateAddCommand = new RelayCommand(obj =>
                  {
                      IsEditPanelActive = true;
                      IsListActive = false;
                      IsAddButtonActive = false;
                      SelectedListIndex = -1;
                      mode = "Добавить";
                      Name = "";
                      SelectedDate = null;
                      SelectedCategory = null;
                  }));
            }
        }
        private RelayCommand activateEditCommand;
        public RelayCommand ActivateEditCommand
        {
            get
            {
                return activateEditCommand ??
                  (activateEditCommand = new RelayCommand(obj =>
                  {
                      IsEditPanelActive = true;
                      mode = "Изменить";
                      IsDeleteButtonActive = false;
                      IsAddButtonActive = false;
                      IsEditButtonActive = false;
                      IsListActive = false;
                  }));
            }
        }
        private RelayCommand cancelEditCommand;
        public RelayCommand CancelEditCommand
        {
            get
            {
                return cancelEditCommand ??
                  (cancelEditCommand = new RelayCommand(obj =>
                  {
                      IsListActive = true;
                      SelectedListIndex = -1;
                      IsAddButtonActive = true;
                      IsEditPanelActive = false;
                  }));
            }
        }
        private RelayCommand deleteHolidayCommand;
        public RelayCommand DeleteHolidayCommand
        {
            get
            {
                return deleteHolidayCommand ??
                  (deleteHolidayCommand = new RelayCommand(obj =>
                  {
                      // добавить оповещение пользователя об удалении
                      foreach (var holidaypresent in db.HolidayPresents)
                      {
                          if (holidaypresent.Holiday == Holidays[SelectedListIndex])
                          {
                              db.HolidayPresents.Remove(holidaypresent);
                          }
                      }
                      db.Holidays.Remove(Holidays[SelectedListIndex]);
                      db.SaveChanges();
                  }));
            }
        }
        private RelayCommand saveEditedHolidayCommand;
        public RelayCommand SaveEditedHolidayCommand
        {
            get
            {
                return saveEditedHolidayCommand ??
                  (saveEditedHolidayCommand = new RelayCommand(obj =>
                  {
                      if (!string.IsNullOrWhiteSpace(Name) && SelectedDate.HasValue && SelectedCategory != null)
                      {
                          if (mode.Equals("Добавить"))
                          {
                              int Id = Holidays.Max(p => p.Id) + 1;
                              db.Holidays.Add(new Holiday(Id, Name, (DateTime)SelectedDate, SelectedCategory));
                              //TestData.Holidays.Add(new Holiday(Id, Name, (DateTime)SelectedDate, SelectedCategory));
                              IsEditPanelActive = false;
                              IsAddButtonActive = true;
                              IsListActive = true;
                              db.SaveChanges();
                          }
                          else if (mode.Equals("Изменить"))
                          {
                              Holidays[SelectedListIndex].Name = Name;
                              Holidays[SelectedListIndex].Date = (DateTime)SelectedDate;
                              Holidays[SelectedListIndex].Category = SelectedCategory;

                              db.SaveChanges();
                              IsEditPanelActive = false;
                              IsAddButtonActive = true;
                              IsEditButtonActive = false;
                              IsDeleteButtonActive = false;
                              IsListActive = true;
                          }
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
