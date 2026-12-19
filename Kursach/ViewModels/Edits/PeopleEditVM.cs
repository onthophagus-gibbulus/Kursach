using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using Kursach.Data;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursach.ViewModels.Edits
{
    public class PeopleEditVM : BaseVM
    {
        public static PeopleEditVM EditVM { get; } = new PeopleEditVM();
        public event EventHandler PeopleChanged;
        private ApplicationContext db = ApplicationContext.db;
        private Person person;
        public Person Person
        {
            get { return person; }
            set
            {
                person = value;
                if (person != null)
                {
                    Name = person.Name;
                    Relation = person.Relation;
                    BirthDate = person.BirthDate;
                }
                else
                {
                    Name = string.Empty;
                    Relation = string.Empty;
                    BirthDate = null;
                }
            }
        }
        public string Name { get; set; }
        public string Relation { get; set; }
        public DateTime? BirthDate { get; set; }
        private PeopleEditVM()
        {

        }
        private RelayCommand saveEditedPersonCommand;
        public RelayCommand SaveEditedPersonCommand
        {
            get
            {
                return saveEditedPersonCommand ??
                  (saveEditedPersonCommand = new RelayCommand(obj =>
                  {
                      if (!string.IsNullOrWhiteSpace(Name) && BirthDate.HasValue && !string.IsNullOrWhiteSpace(Relation) && BirthDate.Value < DateTime.Now)
                      {
                          if (Person != null && Person.BirthDate.HasValue)
                          {
                              if (!BirthDate.Value.Equals(Person.BirthDate) || !Person.Name.Equals(Name))
                              {
                                  foreach (var holiday in db.Holidays.Where(h => EF.Functions.Like(h.Name, $"День рождения: {Person.Name}")).
                                  Where(h => h.Date.Day == Person.BirthDate.Value.Day && h.Date.Month == Person.BirthDate.Value.Month))
                                  {
                                      TimeSpan timeSpan = BirthDate.Value - holiday.Date;
                                      holiday.Date = holiday.Date.Add(timeSpan);
                                      holiday.Name = $"День рождения: {Name}";
                                  }
                              }
                              Person.Name = Name;
                              Person.BirthDate = BirthDate.Value;
                              Person.Relation = Relation;
                          }
                          else
                          {
                              db.People.Add(new Person(db.People.Max(p => p.Id) + 1, Name, Relation, BirthDate.Value));
                              BirthDate = BirthDate.Value.AddYears(DateTime.Today.Year - BirthDate.Value.Year);
                              db.Holidays.Add(new Holiday(db.Holidays.Max(h => h.Id) + 1, $"День рождения: {Name}", BirthDate.Value, db.Categories.Find(1)));
                          }
                          db.SaveChanges();
                          PeopleChanged.Invoke(true, EventArgs.Empty);
                      }
                      else
                      {
                          MessageBox.Show("Ошибка введения данных");
                      }
                  }));
            }

        }
    }
}
