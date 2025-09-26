using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Traning_2._0.Models;
using Traning_2._0.ViewModel;

namespace Traning_2._0.Windows
{
    /// <summary>
    /// Логика взаимодействия для AthleteAdd.xaml
    /// </summary>
    public partial class AthleteAdd : Window
    {
        
        public AthleteAdd(Athlete athlete)
        {
            var vm = new AthleteAddVM();
            vm.NewAthlete = athlete;
            vm.SetClose(() => this.Close());

            DataContext = vm;
            ((AthleteAddVM)this.DataContext).SetClose(Close);
            InitializeComponent();
        }

        
    }
}
