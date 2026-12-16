using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SchoolReport.Model
{
    public class Bulletin
    {
        public ObservableCollection<Report> Report { get; set; }
        public double MaxMoyenne { get { return Report.Max(e => e.MoyennSemestriel); } }
        public double MinMoyenne { get { return Report.Min(e => e.MoyennSemestriel); } }
        public double SumMoyenne { get { return Report.Sum(e => Math.Round(e.TotalMoyenne / e.TotalCoef, 2, MidpointRounding.ToEven)); } }
        //public double AvgMoyenne { get { return SumMoyenne / Report.Count(); } }
        public double AvgMoyenne { get { return Math.Round(SumMoyenne / Report.Count(), 2,MidpointRounding.ToEven); } }
        public double NombreMoyenne { get { return Report.Count(e => e.MoyennSemestriel >= 10); } }
        
    }
}
