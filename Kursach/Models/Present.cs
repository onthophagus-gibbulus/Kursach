using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Kursach.Models
{
    public class Present : INotifyPropertyChanged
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
        public string name;
        public string description;
        public double price;
        public string Name { 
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
        public string Description {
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
        public ICollection<HolidayPresent> HolidayPresents { get; set; } = new List<HolidayPresent>();
        public override string ToString()
        {
            return $"{Id}) Название: {Name}, Описание: {Description}, Цена: {Price}";
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
