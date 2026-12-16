using SchoolReport.DataAccess;
using SchoolReport.Helpers;
using SchoolReport.Model;
using SchoolReport.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;

namespace SchoolReport.ViewModel
{
    public class ReportViewModel : ObservableObject
    {
        private ReportRepository reportRepository;
        private List<Classroom> _classrooms = new List<Classroom>();
        private List<Niveau> _niveau = new List<Niveau>();
        private string _classroomSelectedValue;
        private string _niveauxSelectedValue;
        private List<Rank> ranks { get; set; }
        public double MaxValue { get; set; }
        private ICommand _loadReport;
        //private ICommand _printReport;
        private FrameworkElement _reportContent;
        private Teacher _teacherInfo;
        private School _schoolInfo;

        private ObservableCollection<Student> _students = new ObservableCollection<Student>();
        private List<Evaluation> _evaluations = new List<Evaluation>();
        private List<Evaluation> _evaluationsSemOne = new List<Evaluation>();//*************EVA S1///
        private ObservableCollection<Report> _reports = new ObservableCollection<Report>();
        //private ObservableCollection<Report> _finalReports = new ObservableCollection<Report>();
        /// <summary>
        /// Halt
        /// </summary>
        private ObservableCollection<Bulletin> _bulletins = new ObservableCollection<Bulletin>();

        public List<Classroom> Classrooms
        {
            get { return _classrooms; }
            set { _classrooms = value; OnPropertyChanged(); }
        }
        public List<Niveau> Niveaux
        {
            get { return _niveau; }
            set { _niveau = value; OnPropertyChanged(); }
        }
        public string ClassroomSelectedValue
        {
            get { return _classroomSelectedValue; }
            set { _classroomSelectedValue = value; OnPropertyChanged(); }
        }
        public string NiveauxSelectedValue
        {
            get { return _niveauxSelectedValue; }
            set { _niveauxSelectedValue = value; OnPropertyChanged(); }
        }
        public ICommand LoadReport
        {
            get
            {
                if(_loadReport == null)
                {
                    _loadReport = new RelayCommand(param => ShowReportLoad(param), param => CanShowReportLoad());
                }
                return _loadReport;
            }
        }
        public FrameworkElement ReportContent
        {
            get { return _reportContent; }
            set 
            {
                if (value == _reportContent) return;
                _reportContent = value;
                OnPropertyChanged();
            }
        }
        public Teacher TeacherInfo
        {
            get { return _teacherInfo; }
            set 
            {
                if (value == _teacherInfo) return;
                _teacherInfo = value;
                OnPropertyChanged();
            }
        }
        public School SchoolInfo
        {
            get { return _schoolInfo; }
            set 
            { 
                if(value == _schoolInfo) return; 
                _schoolInfo = value; 
                OnPropertyChanged();
            }
        }
        public List<Evaluation> Evaluations
        {
            get { return _evaluations; }
            set { _evaluations = value; OnPropertyChanged(); }
        }
        public List<Evaluation> EvaluationsSemOne
		{
            get { return _evaluationsSemOne; }
            set { _evaluationsSemOne = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Report> Reports
        {
            get { return _reports; }
            set { _reports = value; OnPropertyChanged(); }
        }        
        public ObservableCollection<Bulletin> Bulletins
        {
            get { return _bulletins; }
            set { _bulletins = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Student> Students
        {
            get { return _students; }
            set { _students = value; OnPropertyChanged(); }
        }
        public ReportViewModel()
        {
            reportRepository = new ReportRepository();
            Classrooms = new List<Classroom>(reportRepository.GetClassroom());
            Niveaux = new List<Niveau>(reportRepository.GetNiveau());
            //LoadData();
        }

        /// <summary>
        /// Halt
        /// </summary>
        /// <param name="i_niveau"></param>
        /// <param name="i_class"></param>
        /// <returns></returns>
        private List<Rank> GetRank(string i_niveau, string i_class)
        {
            var query = new ObservableCollection<Report>(LoadData1(i_niveau, i_class));
            ranks = new List<Rank>();
            foreach (var item in query)
            {
                Rank rank = new Rank()
                {
                    Register = item.Student.Register,
                    Moy = item.MoyennSemestriel
                };
                ranks.Add(rank);
            }
            return ranks;
        }
        private ObservableCollection<Report> LoadData1(string i_niveau, string i_class)
        {
            TeacherInfo = reportRepository.GetTeacherFromClassroom(i_niveau, i_class);
            Students = new ObservableCollection<Student>(reportRepository.GetStudentFromClassroom(i_niveau, i_class));

       
            Reports = new ObservableCollection<Report>();
            foreach (var item in Students)
            {
                Evaluations = new List<Evaluation>(reportRepository.GetEvaluationByStudentId(item.Register, i_niveau, i_class));
                //tt = GetRank(item.Register, i_niveau, i_class);
                Report r = new Report()
                {
                    //Id = i,
                    Student = new Student()
                    {
                        Register = item.Register,
                        FirstName = item.FirstName,
                        LastName = item.LastName,
                        Increase = item.Increase
                    },
                    Niveau = new Niveau()
                    {
                        DisplayName = item.Niveau.DisplayName,
                        Classroom = new Classroom()
                        {
                            DisplayName = item.Classroom.DisplayName,
                        },
                        Total = Students.Count(),
                        TotalMale = Students.Where(e => e.Gender.Equals("M")).Count(),
                        TotalFemale = Students.Where(e => e.Gender.Equals("F")).Count(),
                    },
                    Teacher = TeacherInfo,
                    Evaluation = Evaluations,
                };
                Reports.Add(r);
            }

            return Reports;
        }
        private ObservableCollection<Bulletin> GetMax(string i_niveau, string i_class)
        {
            var da = new ObservableCollection<Report>(LoadData1(i_niveau, i_class));
            
            Bulletins = new ObservableCollection<Bulletin>();
            foreach (var item in da)
            {
                Bulletin b = new Bulletin()
                {
                    Report = da,
                };
                Bulletins.Add(b);
            }
            return Bulletins;
        }
        
        private void LoadData(string i_niveau, string i_class)
        {
            TeacherInfo = reportRepository.GetTeacherFromClassroom(i_niveau, i_class);
            SchoolInfo = reportRepository.GetSchoolInformation();
            Students = new ObservableCollection<Student>(reportRepository.GetStudentFromClassroom(i_niveau, i_class));
            ///RANKING
            var query = new List<Rank>(GetRank(i_niveau, i_class));
            var q = from s in query orderby s.Register descending select new
                    {
                        Register = s.Register,
                        Moyenne = s.Moy,
                        Rank = (from o in ranks where o.Moy > s.Moy select o).Count() + 1
                    };

            List<Rank> rk = new List<Rank>();
            foreach (var item in q)
            {
                Rank r = new Rank()
                {
                    Register = item.Register,
                    Moy = item.Moyenne,
                    DenseRank = item.Rank
                };
                rk.Add(r);
            }
            ///END RANKING

            ObservableCollection<Bulletin> da = new ObservableCollection<Bulletin>(GetMax(i_niveau, i_class));
            double i = 0;
            double j = 0;
            double k = 0;
            double l = 0;
            foreach (Bulletin b in da)
            {
                i = b.MaxMoyenne;
                j = b.MinMoyenne;
                k = b.AvgMoyenne;
                l = b.NombreMoyenne;
            }           

            //MessageBox.Show(i_niveau + "  ok " + i_class + "__" + Students.Count());
            Reports = new ObservableCollection<Report>();
            int ii = 0;
            foreach (var item in Students)
            {
                Evaluations = new List<Evaluation>(reportRepository.GetEvaluationByStudentId(item.Register, i_niveau, i_class));
				EvaluationsSemOne = new List<Evaluation>(reportRepository.GetEvaluationByStudentIdS1(item.Register, i_niveau, i_class));

                int kk = 0;
                foreach (var it in rk)
                {
                    if (it.Register == item.Register)
                    {
                        kk = it.DenseRank;
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }
                Report r = new Report()
                {
                    Id = ii,
                    Student = new Student()
                    {
                        Register = item.Register,
                        FirstName = item.FirstName,
                        LastName = item.LastName,
                        Increase = item.Increase,
                        FullName = item.FullName,
                    },
                    Niveau = new Niveau()
                    {
                        DisplayName = item.Niveau.DisplayName,
                        Classroom = new Classroom()
                        {
                            DisplayName = item.Classroom.DisplayName,
                        },
                        Total = Students.Count(),
                        TotalMale = Students.Where(e => e.Gender.Equals("M")).Count(),
                        TotalFemale = Students.Where(e => e.Gender.Equals("F")).Count(),
                    },
                    Teacher = TeacherInfo,
                    School = SchoolInfo,
                    //Use for S1
                    EvalutionSemestreOne = new EvalutionSemestreOne()
                    {
                        Evaluation = EvaluationsSemOne,
                    },
                    Evaluation = Evaluations,
                    MaxMoyenne = i,
                    MinMoyenne = j,
                    AvgMoyenne = k,
                    TotalNombreMoyenne = l,
                    DensRank = kk
                };
                Reports.Add(r);
                ii++;
            }
        }
        private void ShowReportLoad(object obj)
        {
            LoadData(NiveauxSelectedValue,ClassroomSelectedValue);
            //loadReport();
            DocumentViewer gr = obj as DocumentViewer;
            FixedDocument fxd = new FixedDocument();
            foreach (var item in Reports)
            {
                var iii = from i in Reports where i.Id.Equals(item.Id) select i;
                testestest grid = new testestest();
                FixedPage fxp = new FixedPage() { DataContext = iii };
                fxp.Children.Add(grid);
                PageContent pc = new PageContent();

                ((IAddChild)pc).AddChild(fxp);
                fxd.Pages.Add(pc);
            }
            gr.Document= fxd;
        }
        private bool CanShowReportLoad()
        {
            if(string.IsNullOrEmpty(NiveauxSelectedValue)) 
                return false;
            if(string.IsNullOrEmpty(ClassroomSelectedValue))
                return false;
            return true;
        }
        
    }
}
