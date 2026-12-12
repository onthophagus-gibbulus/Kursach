using System;
using System.Collections.Generic;
using System.Text;

namespace Kursach.Models
{
    public class Holiday
    {
        public Holiday(int id, string name, DateTime date, HolidayCategory category) 
        {
            Id = id;
            Name = name;
            Date = date;
            Category = category;
        }
        public Holiday() { }
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public HolidayCategory? Category { get; set; }
        public ICollection<HolidayPresent> HolidayPresents { get; set; } = new List<HolidayPresent>();
        public override string ToString()
        {
            return $"{Id}) Название: {Name}, Дата проведения: {Date}, Категория: {Category}";
        }
    }
}
