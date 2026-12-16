using SchoolReport.Helpers;

namespace SchoolReport.Model
{
    public class Teacher : ObservableObject
    {
       // public int Id { get; set; } 
        public string FullName { get; set; }    
        public Niveau Niveau { get; set; }
    }
}
