using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolReport.Model
{
    public class Report
    {
        public int Id { get; set; }
        public Student Student { get; set; }
        public Classroom Classroom { get; set; }
        public Teacher Teacher { get; set; }
        public School School { get; set; }
        public Niveau Niveau { get; set; }
        public EvalutionSemestreOne EvalutionSemestreOne { get; set; }/// For S1
        public List<Evaluation> Evaluation { get; set; }
        public double TotalMoyenne
        {
            get { return Evaluation.Sum(e => e.Moyenne); }
        }
        public int TotalCoef
        {
            get { return Evaluation.Sum(e => e.Coef); }
        }
        public int TotalSur
        {
            get { return Evaluation.Sum(e => e.Sur); }
        }
        public double MoyennSemestriel
        {
            //get { return TotalMoyenne / TotalCoef; }
            get { return Math.Round(TotalMoyenne / TotalCoef, 2, MidpointRounding.ToEven); }
        }
        public double MoyenneAnnuel
        {
            get { return Math.Round((MoyennSemestriel + EvalutionSemestreOne.MoyennSemestriel) / 2, 2, MidpointRounding.ToEven); }
        }
        public double MaxMoyenne { get; set; }
        public double MinMoyenne { get; set; }
        public double AvgMoyenne { get; set; }
        public double TotalNombreMoyenne { get; set; }
        public Rank Rank { get; set; }
        public int DensRank { get; set; }
    }
}
