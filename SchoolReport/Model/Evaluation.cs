namespace SchoolReport.Model
{
    public class Evaluation
    {
        public Student Student { get; set; }    
        public double NoteClass { get; set; }
        public double NoteComposition { get; set; }
        public string Classroom { get; set; }
        public string Niveau { get; set; }
        public string Matiere { get; set; }
        public int Coef { get; set; }
        public string Rank { get; set; }
        public double NoteSem
        {
            get { return (NoteComposition + NoteClass) / 2; }
        }
        public double Moyenne
        {
            get { return NoteSem * Coef; }
        }
        public int Sur
        {
            get { return 20 * Coef; }
        }
        public string Appreciation
        {
            get {
                if (NoteSem < 5)
                    return "Mediocre";
                if (NoteSem < 9)
                    return "Insuffisant";
                if (NoteSem < 12)
                    return "Passable";
                if (NoteSem < 14)
                    return "Assez-bien";
                if (NoteSem < 17)
                    return "Bien";
                if (NoteSem < 20)
                    return "Très-bien";
                return "Excellent";
            }
        }
    }
}
