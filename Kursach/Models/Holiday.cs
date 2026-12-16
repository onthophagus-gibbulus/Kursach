using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Kursach.Models
{
    public class Holiday : INotifyPropertyChanged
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
        private string name;
        private DateTime date;
        private HolidayCategory? category;
        public string Name
        {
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
        public DateTime Date
        {
            get
            {
                return date;
            }
            set
            {
                date = value;
                OnPropertyChanged("Date");
            }
        }
        public HolidayCategory? Category
        {
            get
            {
                return category;
            }
            set
            {
                category = value;
                OnPropertyChanged("Category");
            }
        }
        public ICollection<HolidayPresent> HolidayPresents { get; set; } = new List<HolidayPresent>();
        public override string ToString()
        {
            return $"{Id}) Название: {Name}, Дата проведения: {Date}, Категория: {Category}";
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
