using System;
using System.Collections.Generic;
using System.Text;

namespace Kursach.Models
{
    public class Person
    {
        public Person(int id, string name, string relation, DateTime birthDate) 
        { 
            Id = id;
            Name = name;
            Relation = relation;
            BirthDate = birthDate;
        }
        public Person() { }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Relation { get; set;  }
        public DateTime? BirthDate { get; set; }
        public ICollection<HolidayPresent> HolidayPresents { get; set; } = new List<HolidayPresent>();
        public override string ToString()
        {
            return $"{Id}) Имя: {Name}; Отношение: {Relation}; Дата рождения: {BirthDate}";
        }
    }
}
