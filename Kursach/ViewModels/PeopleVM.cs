using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using Kursach.Data;
using Kursach.Models;

namespace Kursach.ViewModels
{
    internal class PeopleVM : INotifyPropertyChanged
    {
        private bool isEditPanelActive = false;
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
        public string Name { get; set; }
        public string Relation { get; set; }
        public DateTime? BirthDate { get; set; }
        public ObservableCollection<Person> People { get; set; }
        public PeopleVM() 
        {
            People = TestData.People;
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
                          TestData.People.Add(new Person(4, Name, Relation, (DateTime)BirthDate));
                          IsEditPanelActive = false;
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
