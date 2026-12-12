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
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace Kursach.ViewModels
{
    public class PresentsVM : INotifyPropertyChanged
    {
        private ApplicationContext db;
        private string name;
        private string description;
        private double price;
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
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
                OnPropertyChanged("Description");
            }
        }
        public double Price
        {
            get
            {
                return price;
            }
            set
            {
                price = value;
                OnPropertyChanged("Price");
            }
        }
        public ObservableCollection<Present> Presents { get; set; }
        private string mode;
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
        private int selectedIndex = -1;
        public int SelectedIndex
        {
            get
            {
                return selectedIndex;
            }
            set
            {
                if (value >= 0)
                {
                    IsEditButtonActive = true;
                    IsDeleteButtonActive = true;
                    Name = Presents[value].Name;
                    Description = Presents[value].Description;
                    Price = Presents[value].Price;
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
        public PresentsVM(ApplicationContext db)
        {
            db.Database.EnsureCreated();
            db.Presents.Load();
            Presents = db.Presents.Local.ToObservableCollection();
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
                      Description = "";
                      Price = 0;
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
                      SelectedIndex = -1;
                      IsAddButtonActive = true;
                      IsEditPanelActive = false;
                  }));
            }
        }
        private RelayCommand saveEditedPresentCommand;
        public RelayCommand SaveEditedPresentCommand
        {
            get
            {
                return saveEditedPresentCommand ??
                  (saveEditedPresentCommand = new RelayCommand(obj =>
                  {
                      if (!string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Description) && Price >= 0)
                      {
                          if (mode.Equals("Добавить"))
                          {
                              int Id = Presents.Max(p => p.Id) + 1;
                              db.Presents.Add(new Present(Id, Name, Description, Price));
                              IsEditPanelActive = false;
                              IsAddButtonActive = true;
                              IsListActive = true;
                              db.SaveChanges();
                          }
                          else if (mode.Equals("Изменить"))
                          {
                              // сделать каскадное изменение
                              Present present = new Present(SelectedIndex + 1, Name, Description, Price);

                              Presents[SelectedIndex] = present;
                              db.SaveChanges();
                              IsEditPanelActive = false;
                              IsAddButtonActive = true;
                              IsEditButtonActive = false;
                              IsDeleteButtonActive = false;
                              IsListActive = true;
                          }
                      }
                      else
                      {
                          MessageBox.Show("Поля заполнены неправильно");
                      }
                  }));
            }
        }
        private RelayCommand deletePresentCommand;
        public RelayCommand DeletePresentCommand
        {
            get
            {
                return deletePresentCommand ??
                  (deletePresentCommand = new RelayCommand(obj =>
                  {
                      // добавить оповещение пользователя об удалении
                      foreach(var holidaypresent in db.HolidayPresents)
                      {
                          if(holidaypresent.Present == Presents[SelectedIndex])
                          {
                              db.HolidayPresents.Remove(holidaypresent);
                          }
                      }
                      db.Presents.Remove(Presents[SelectedIndex]);
                      db.SaveChanges();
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
