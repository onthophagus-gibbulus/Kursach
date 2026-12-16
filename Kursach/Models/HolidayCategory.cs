using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Markup;

namespace Kursach.Models
{
    public class HolidayCategory : INotifyPropertyChanged
    {
        public HolidayCategory(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public HolidayCategory() { }
        public int Id { get; set; }
        private string name;
        public string Name { get 
            { 
                return name;
            } 
            set
            {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();
        public override string ToString()
        {
            return Name;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
