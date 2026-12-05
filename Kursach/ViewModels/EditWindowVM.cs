using Kursach.Data;
using Kursach.Models;
using Kursach.Views.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Kursach.ViewModels
{
    public class EditWindowVM
    {
        public ObservableCollection<Holiday> Holidays { get; set; }
        public ObservableCollection<Person> People { get; set; }
        public ObservableCollection<Present> Presents { get; set; }
        public EditWindowVM()
        {
            Holidays = TestData.Holidays;
            People = TestData.People;
            Presents = TestData.Presents;
        }
        private RelayCommand cancelEditCommand;
        public RelayCommand CancelEditCommand
        {
            get
            {
                return cancelEditCommand ??
                  (cancelEditCommand = new RelayCommand(obj =>
                  {

                  }));
            }
        }
    }
}
