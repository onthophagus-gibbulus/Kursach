using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Imaging;
using Kursach.Data;
using Kursach.Models;

namespace Kursach.ViewModels.Edits
{
    public class PresentsEditVM : BaseVM
    {
        public static PresentsEditVM EditVM { get; } = new PresentsEditVM();
        public event EventHandler PresentChanged;
        private ApplicationContext db = ApplicationContext.db;
        private Present present;
        public Present Present
        {
            get
            {
                return present;
            }
            set
            {
                present = value;
                if (present != null)
                {
                    Name = present.Name;
                    Description = present.Description;
                    Price = present.Price;
                }
                else
                {
                    Name = string.Empty;
                    Description = string.Empty;
                    Price = 0;
                }
            }
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        private PresentsEditVM()
        {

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
                          if (Present != null)
                          {
                              Present.Name = Name;
                              Present.Description = Description;
                              Present.Price = Price;
                          }
                          else
                          {
                              db.Presents.Add(new Present(db.Presents.Max(p => p.Id) + 1, Name, Description, Price));
                          }
                          db.SaveChanges();
                          PresentChanged.Invoke(true, EventArgs.Empty);
                      }
                  }));
            }
        }
    }
}
