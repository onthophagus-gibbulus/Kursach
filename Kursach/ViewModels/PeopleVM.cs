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
using static System.Net.Mime.MediaTypeNames;

namespace Kursach.ViewModels
{
    public class PeopleVM : BaseVM, INotifyPropertyChanged
    {
        private ApplicationContext db;
        public string Name { get; set; }
        public string Relation { get; set; }
        private string mode;
        public DateTime? BirthDate { get; set; }
        public ObservableCollection<Person> People { get; set; }
        private int selectedIndex = -1;
        public int SelectedIndex { get
            {
                return selectedIndex;
            }
            set 
            {
                if (value >= 0)
                {
                    IsEditButtonActive = true;
                    IsDeleteButtonActive = true;
                    Name = People[value].Name;
                    OnPropertyChanged("Name");
                    Relation = People[value].Relation;
                    OnPropertyChanged("Relation");
                    BirthDate = People[value].BirthDate;
                    OnPropertyChanged("BirthDate");
                }
                else
                {
                    IsEditButtonActive = false;
                    IsDeleteButtonActive = false;
                }
                selectedIndex = value;
                OnPropertyChanged("SelectedIndex");
            }
        }
        private bool isAddButtonActive = true;
        private bool isEditButtonActive = false;
        private bool isDeleteButtonActive = false;
        private bool isEditPanelActive = false;
        private bool isListActive = true;
        public bool IsAddButtonActive { get { return isAddButtonActive; } 
            set { 
                isAddButtonActive = value;
                OnPropertyChanged("IsAddButtonActive");
            } 
        }
        public bool IsEditButtonActive {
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
        public PeopleVM(ApplicationContext db) 
        {
            db.Database.EnsureCreated();
            db.People.Load();
            People = db.People.Local.ToObservableCollection();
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
                      SelectedIndex = -1;
                      mode = "Добавить";
                      Name = "";
                      Relation = "";
                      BirthDate = null; //Сделать, чтоб по дефолту ставилась текущая дата в DatePicker
                      OnPropertyChanged("Name");
                      OnPropertyChanged("Relation");
                      OnPropertyChanged("BirthDate");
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
        private RelayCommand saveEditedPersonCommand;
        public RelayCommand SaveEditedPersonCommand
        {
            get
            {
                return saveEditedPersonCommand ??
                  (saveEditedPersonCommand = new RelayCommand(obj =>
                  {
                      if (!string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Relation)
                      && BirthDate.HasValue)
                      {
                          if (mode.Equals("Добавить"))
                          {
                              int Id = People.Max(p => p.Id) + 1;
                              db.People.Add(new Person(Id, Name, Relation, (DateTime)BirthDate));
                              db.Holidays.Add(new Holiday(db.Holidays.Max(h => h.Id)+1, $"День рождения: {Name}", (DateTime)BirthDate, db.Categories.Find(1)));
                              IsEditPanelActive = false;
                              IsAddButtonActive = true;
                              IsListActive = true;
                              db.SaveChanges();
                          }
                          else if (mode.Equals("Изменить")) 
                          {
                              People[SelectedIndex].Name = Name;
                              People[SelectedIndex].Relation = Relation;
                              People[SelectedIndex].BirthDate = BirthDate;
                              db.SaveChanges();
                              //TestData.People[SelectedIndex] = person; //Реализвать нормальную индексацию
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
        private RelayCommand deletePersonCommand;
        public RelayCommand DeletePersonCommand
        {
            get
            {
                return deletePersonCommand ??
                  (deletePersonCommand = new RelayCommand(obj =>
                  {
                      // добавить оповещение пользователя об удалении
                      foreach (var holidaypresent in db.HolidayPresents)
                      {
                          if (holidaypresent.Person == People[SelectedIndex])
                          {
                              db.HolidayPresents.Remove(holidaypresent);
                          }
                      }
                      db.People.Remove(People[SelectedIndex]);
                      db.SaveChanges();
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
                      SelectedIndex = -1;
                      IsAddButtonActive = true;
                      IsEditPanelActive=false;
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
