using System;
using System.Collections.Generic;
using System.Text;
using Kursach.Data;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursach.ViewModels.Edits
{
    public class HolidaysEditVM : BaseVM
    {
        public static HolidaysEditVM EditVM { get; } = new HolidaysEditVM();
        public event EventHandler HolidaysChanged;
        private ApplicationContext db = ApplicationContext.db;
        private Holiday holiday;
        public Holiday Holiday { 
            get { return holiday; } 
            set { 
                holiday = value;
                if (holiday != null)
                {
                    Name = holiday.Name;
                    SelectedDate = holiday.Date;
                    SelectedCategory = holiday.Category;
                }
                else
                {
                    Name = string.Empty;
                    SelectedCategory = null;
                    SelectedDate = null;
                }
            } 
        }
        public string Name { get; set; }
        public DateTime? SelectedDate { get; set; }
        public HolidayCategory? SelectedCategory { get; set; }
        public List<HolidayCategory> Categories { get; set; }
        private HolidaysEditVM()
        {
            db.Categories.Load();
            Categories = db.Categories.Local.ToList();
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
                          if (Holiday != null)
                          {
                              Holiday.Name = Name;
                              Holiday.Date = SelectedDate.Value;
                              Holiday.Category = SelectedCategory;
                          }
                          else
                          {
                              db.Holidays.Add(new Holiday(db.Holidays.Max(h => h.Id) + 1, Name, SelectedDate.Value, SelectedCategory));
                          }
                          db.SaveChanges();
                          HolidaysChanged.Invoke(true, EventArgs.Empty);
                      }
                  }));
            }
        }
    }
}
