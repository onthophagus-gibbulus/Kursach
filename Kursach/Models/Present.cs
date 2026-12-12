using System;
using System.Collections.Generic;
using System.Text;

namespace Kursach.Models
{
    public class Present
    {
        public Present(int id, string name, string description, double price) 
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
        }
        public Present() { }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public ICollection<HolidayPresent> HolidayPresents { get; set; } = new List<HolidayPresent>();
        public override string ToString()
        {
            return $"{Id}) Название: {Name}, Описание: {Description}, Цена: {Price}";
        }
    }
}
