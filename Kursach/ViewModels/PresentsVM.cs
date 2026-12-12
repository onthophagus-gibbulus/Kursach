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
                    Name = TestData.Presents[value].Name;
                    Description = TestData.Presents[value].Description;
                    Price = TestData.Presents[value].Price;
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
                              TestData.Presents.Add(new Present(Id, Name, Description, Price));
                              IsEditPanelActive = false;
                              IsAddButtonActive = true;
                              IsListActive = true;
                          }
                          else if (mode.Equals("Изменить"))
                          {
                              Present present = new Present(SelectedIndex + 1, Name, Description, Price);
                              foreach (HolidayPresent holidayPresent in TestData.HolidayPresents)
                              {
                                  if (holidayPresent.Present.Equals(TestData.Presents[SelectedIndex]))
                                  {
                                      holidayPresent.Present = present;
                                  }
                              }
                              TestData.Presents[SelectedIndex] = present; //Реализвать нормальную индексацию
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
                      if (!TestData.HolidayPresents.Any(hp => hp.Present.Equals(Presents[SelectedIndex])))
                      {
                          TestData.Presents.Remove(Presents[SelectedIndex]);
                          SelectedIndex = -1;
                      }
                      else
                      {
                          for (int i = TestData.HolidayPresents.Count - 1; i >= 0; i--)
                              if (TestData.HolidayPresents[i].Present.Equals(Presents[SelectedIndex]))
                                  TestData.HolidayPresents.RemoveAt(i);
                          TestData.Presents.Remove(Presents[SelectedIndex]);
                          SelectedIndex = -1;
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
