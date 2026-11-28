using Kursach.Data;
using Kursach.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Kursach.ViewModels
{
    public class PresentsVM
    {
        public ObservableCollection<Present> Presents { get; set; }
        public PresentsVM()
        {
            Presents = TestData.Presents;
        }
    }
}
