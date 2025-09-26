using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Traning_2._0.Data;
using Traning_2._0.Models;

namespace Traning_2._0.ViewModel
{
    internal class AthleteAddVM : BaseVM
    {
        Training20Context db;
        private Athlete newAthlete = new();

        public Athlete NewAthlete
        {
            get => newAthlete;
            set
            {
                newAthlete = value;
                Signal();
            }
        }

        public List<Category> CategorysList { get; set; }
        public List<SkillLevel> SkillLevelsList { get; set; }

        public CommandVM InsertAthlete { get; set; }

        public AthleteAddVM()
        {
            db = new Training20Context();
            CategorysList = db.Categories.ToList();
            SkillLevelsList = db.SkillLevels.ToList();

            InsertAthlete = new CommandVM(() =>
            {
                NewAthlete.CategoryId = NewAthlete.Category.Id;
                NewAthlete.SkillLevelId = NewAthlete.SkillLevel.Id;
                if (NewAthlete.Id == 0)
                {
                    db.Athletes.Add(NewAthlete);
                    db.SaveChanges();
                }
                else
                {
                    db.Athletes.Update(NewAthlete);
                    db.SaveChanges();
                }
                close?.Invoke();
            },
                () =>
                NewAthlete.Category != null &&
                NewAthlete.SkillLevel != null &&
                NewAthlete.DateOfBirth != DateTime.Now &&
                NewAthlete.FirstName != null &&
                NewAthlete.LastName != null);

        }
        public void SetZone(Athlete selectedAthlete)
        {
            NewAthlete = selectedAthlete;
        }

        Action close;
        internal void SetClose(Action close)
        {
            this.close = close;
        }
    }
}
