using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using Kursach.Data;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursach.ViewModels.Edits
{
    public class HolidayPresentsEditVM : BaseVM
    {
        public static HolidayPresentsEditVM EditVM { get; } = new HolidayPresentsEditVM();
        private ApplicationContext db = ApplicationContext.db;
        public event EventHandler HolidayPresentChanged;
        private HolidayPresent holidayPresent;
        public HolidayPresent HolidayPresent
        {
            get { return holidayPresent; }
            set
            {
                holidayPresent = value;
                if (holidayPresent!=null)
                {
                    SelectedHoliday = holidayPresent.Holiday;
                    SelectedPresent = holidayPresent.Present;
                    SelectedPerson = holidayPresent.Person;
                }
                else
                {
                    SelectedHoliday = null;
                    SelectedPresent = null;
                    SelectedPerson = null;
                }
            }
        }
        public Person SelectedPerson { get; set; }
        public Present SelectedPresent { get; set; }
        public Holiday SelectedHoliday { get; set; }
        public List<Person> People { get; set; }
        public List<Present> Presents { get; set; }
        public List<Holiday> Holidays { get; set; }

        private HolidayPresentsEditVM()
        {
            People = db.People.Local.ToList();
            Presents = db.Presents.Local.ToList();
            Holidays = db.Holidays.Local.ToList();
        }
        private RelayCommand saveEditedHolidayPresentCommand;
        public RelayCommand SaveEditedHolidayPresentCommand
        {
            get
            {
                return saveEditedHolidayPresentCommand ??
                  (saveEditedHolidayPresentCommand = new RelayCommand(obj =>
                  {
                      if (SelectedHoliday != null && SelectedPresent != null && SelectedPerson != null)
                      {
                          if (HolidayPresent != null)
                          {
                              HolidayPresent.Holiday = SelectedHoliday;
                              HolidayPresent.Present = SelectedPresent;
                              HolidayPresent.Person = SelectedPerson;
                          }
                          else
                          {
                              db.HolidayPresents.Add(new HolidayPresent(db.HolidayPresents.Max(hp => hp.Id) + 1, SelectedHoliday, SelectedPerson, SelectedPresent));
                          }
                          db.SaveChanges();
                          HolidayPresentChanged.Invoke(true, EventArgs.Empty);
                      }
                  }));
            }
        }
    }
}
