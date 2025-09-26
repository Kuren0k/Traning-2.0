using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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
using Traning_2._0.Data;
using Traning_2._0.Models;
using Traning_2._0.Windows;

namespace Traning_2._0
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        Training20Context db;
        private Athlete insertAthlete = new Athlete();
        private List<Athlete> athletes;

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        
        public List<Athlete> Athletes
        {
            get => athletes;
            set
            {
                athletes = value;
                Signal();
            }
        }
        public Athlete InsertAthlete
        {
            get => insertAthlete;
            set
            {
                insertAthlete = value;
                Signal();
            }
        }

        private void SelectAthletes()
        {
            if (db != null)
            {
                var query = db.Athletes
                            .Include(s => s.Category)
                            .Include(s => s.SkillLevel);
                Athletes = query.ToList();
            }
            else
            {
                MessageBox.Show("Ошибка загрузки бд");
            }
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddAthlete_Click(object sender, RoutedEventArgs e)
        {
            new AthleteAdd(new Athlete()).ShowDialog();
            SelectAthletes();
        }

        private void DeleteAthlete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Точно????", "Заголовок", MessageBoxButton.YesNoCancel) == MessageBoxResult.Yes)
            {
                var athlete = (sender as Button).CommandParameter as Athlete;

                db.Athletes.Remove(athlete);
                db.SaveChanges();

                SelectAthletes();
            }
        }

        
    }
}