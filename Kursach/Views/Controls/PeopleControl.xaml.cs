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
using Kursach.Data;
using Kursach.ViewModels;

namespace Kursach
{
    /// <summary>
    /// Логика взаимодействия для PeopleControl.xaml
    /// </summary>
    public partial class PeopleControl : UserControl
    {
        public PeopleControl(ApplicationContext db)
        {
            PeopleVM peopleVM = new PeopleVM(db);
            InitializeComponent();
            DataContext = peopleVM;
        }
    }
}
