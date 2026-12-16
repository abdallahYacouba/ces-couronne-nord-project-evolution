using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolReport.Model
{
    public class Niveau
    {
        public string DisplayName { get; set; }
        public int Total { get; set; }
        public int TotalFemale { get; set; }
        public int TotalMale { get; set; }
        public Classroom Classroom { get; set; }
        public List<Discipline> Discipline { get; set; } = new List<Discipline>();  
        public Niveau(){ }
        public Niveau(string i_displayName)
        {
            DisplayName = i_displayName;
        }  
        public Niveau(string i_displayName, List<Discipline> i_discipline)
        {
            DisplayName = i_displayName;
            Discipline = i_discipline;
        }
    }
}
