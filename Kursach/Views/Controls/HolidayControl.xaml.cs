using Kursach.Data;
using Kursach.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kursach.Views.Controls
{
    /// <summary>
    /// Логика взаимодействия для HolidayControl.xaml
    /// </summary>
    public partial class HolidayControl : UserControl
    {
        public HolidayControl()
        {
            //HolidaysVM holidaysVM = new HolidaysVM(ApplicationContext.db);
            InitializeComponent();
            //this.DataContext = holidaysVM;
        }
    }
}
