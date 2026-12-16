using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolReport.Model
{
	public class EvalutionSemestreOne
	{
		public List<Evaluation> Evaluation { get; set; }
		public double TotalMoyenne
		{
			get { return Evaluation.Sum(e => e.Moyenne); }
		}
		public int TotalCoef
		{
			get { return Evaluation.Sum(e => e.Coef); }
		}
		//public int TotalSur
		//{
		//	get { return Evaluation.Sum(e => e.Sur); }
		//}
		public double MoyennSemestriel
		{
			//get { return TotalMoyenne / TotalCoef; }
			get { return Math.Round(TotalMoyenne / TotalCoef, 2, MidpointRounding.ToEven); }
		}
	}
}
