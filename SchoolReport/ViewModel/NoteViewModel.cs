using Microsoft.Win32;
using SchoolReport.DataAccess;
using SchoolReport.Helpers;
using SchoolReport.Model;
using System;
using System.Collections.Generic;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Excel;
using System.Windows;
using System.Windows.Input;
using System.Linq;
using System.Runtime.InteropServices;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.CSharp.RuntimeBinder;

namespace SchoolReport.ViewModel
{
    public class NoteViewModel : ObservableObject
    {
        private ReportRepository reportRepository;
        private ObservableCollection<Discipline> _disciplines;
        private ObservableCollection<Classroom> _classrooms;
        private ObservableCollection<Niveau> _niveau;
        private ICommand _importData;
        private ICommand _noteViewer;
        private ICommand _importStudentData;
        private ICommand _importTeacherData;
        private ICommand _closeBanner;
        private ObservableCollection<Evaluation> _evaluation = new ObservableCollection<Evaluation>();
        private ObservableCollection<Evaluation> _evaluationEdition = new ObservableCollection<Evaluation>();
        private ObservableCollection<Student> _studentListFromXlsx = new ObservableCollection<Student>();
        private ObservableCollection<Teacher> _teacherListFromXlsx = new ObservableCollection<Teacher>();
        private ObservableCollection<Student> _doublonStudent = new ObservableCollection<Student>();
        private ObservableCollection<Student> _getAllStudentFromDb;
        private ObservableCollection<Teacher> _getAllTeacherFromDb;
        private ObservableCollection<Evaluation> _getAllEvaluationFromDb;
        private ObservableCollection<Card> _cards;
        private string _disciplineSelectedValue;
        private string _classroomSelectedValue;
        private string _niveauxSelectedValue;
        private string _exceptionMessage;
        private int _progresValue;
        private int _progresValueText;
        private Visibility _bannerVisibility;
        private Card _card;
        private ICommand _addDataToDatabase;
        private ICommand _deleteRowFromList;
        private ICommand _deleteCoursFromDb;
        private ICommand _reimportTeacherData;
        private Student _selectedItem;

        //public event Action<string> Sendmessage = delegate { };
        public Student SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                if (_selectedItem == value) return;
                _selectedItem = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Discipline> Disciplines
        {
            get { return _disciplines; }
            set { _disciplines = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Classroom> Classrooms
        {
            get { return _classrooms; }
            set { _classrooms = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Niveau> Niveaux
        {
            get { return _niveau; }
            set { _niveau = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Student> GetAllStudentFromDb
        {
            get { return _getAllStudentFromDb; }
            set { _getAllStudentFromDb = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Student> DoublonStudent
        {
            get { return _doublonStudent; }
            set { 
                _doublonStudent = value; 
                OnPropertyChanged(); 
            }
        }
        public ICommand ImportData
        {
            get
            {
                if (_importData == null)
                {
                    _importData = new RelayCommand(param => ShowImportDialogue(), param => CanShowImportDialog());
                }
                return _importData;
            }
        }
        public ICommand NoteViewer
        {
            get
            {
                if (_noteViewer == null)
                {
                    _noteViewer = new RelayCommand(param => ShowNote(), param => CanShowNote());
                }
                return _noteViewer;
            }
        }
        public ICommand ReimportTeacherData
        {
            get
            {
                if (_reimportTeacherData == null)
                {
                    _reimportTeacherData = new RelayCommand(param => Reimport(), param => true);
                }
                return _reimportTeacherData;
            }
        }
        private void Reimport()
        {
            GetAllTeacherFromDb.Clear();
            TeacherListFromXlsx.Clear();
            reportRepository.DeleteTeacher();
        }
        public ICommand ImportStudentData
        {
            get
            {
                if (_importStudentData == null)
                {
                    _importStudentData = new RelayCommand(param => ShowImportStudDialog(), param => true);
                }
                return _importStudentData;
            }
        }
        public ICommand ImportTeacherData
        {
            get
            {
                if (_importTeacherData == null)
                {
                    _importTeacherData = new RelayCommand(param => ShowImportTeachDialog(), param => true);
                }
                return _importTeacherData;
            }
        }
        public ICommand CloseBanner
        {
            get
            {
                if (_closeBanner == null)
                {
                    _closeBanner = new RelayCommand(param => ChangeBannerStatus(), param => true);
                }
                return _closeBanner;
            }
        }
        public ObservableCollection<Evaluation> Evaluations
        {
            get { return _evaluation; }
            set { _evaluation = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Evaluation> EvaluationEdition
        {
            get { return _evaluationEdition; }
            set { _evaluationEdition = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Student> StudentListFromXlsx
        {
            get { return _studentListFromXlsx; }
            set { 
                _studentListFromXlsx = value;
                OnPropertyChanged(); 
            }
        }
        public ObservableCollection<Teacher> TeacherListFromXlsx
        {
            get { return _teacherListFromXlsx; }
            set { _teacherListFromXlsx = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Teacher> GetAllTeacherFromDb
        {
            get { return _getAllTeacherFromDb; }
            set { _getAllTeacherFromDb = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Evaluation> GetAllEvaluationFromDb
        {
            get { return _getAllEvaluationFromDb; }
            set { _getAllEvaluationFromDb = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Card> Cards
        {
            get { return _cards; }
            set { _cards = value; OnPropertyChanged(); }
        }
        public Card Card
        {
            get { return _card; }
            set { _card = value; OnPropertyChanged(); }
        }
        public ICommand AddDataToDatabase
        {
            get
            {
                if (_addDataToDatabase == null)
                {
                    _addDataToDatabase = new RelayCommand(param => AddCoursInDb(param), param => true);
                }
                return _addDataToDatabase;
            }
        }
        public ICommand DeleteCoursFromDb
        {
            get
            {
                if (_deleteCoursFromDb == null)
                {
                    _deleteCoursFromDb = new RelayCommand(param => DeleteCoursInDb(param), param => true);
                }
                return _deleteCoursFromDb;
            }
        }
        private void DeleteCoursInDb(object param)
        {
            Evaluation ev = param as Evaluation;
            reportRepository.DeleteCoursFromDatabase(NiveauxSelectedValue, ClassroomSelectedValue,ev.Matiere);
            int index = EvaluationEdition.IndexOf(param as Evaluation);
            if (index > -1 && index <= EvaluationEdition.Count())
            {
                ev = EvaluationEdition[index];
                EvaluationEdition.RemoveAt(index);
            }
            Evaluations.Clear();
            //MessageBox.Show(ev.Matiere+ "__" + ClassroomSelectedValue + "__" + NiveauxSelectedValue);
        }
        private bool CanShowNote()
        {
            if(string.IsNullOrEmpty(ClassroomSelectedValue))
                return false;
            if(string.IsNullOrEmpty(NiveauxSelectedValue))
                return false;
            return true;
        }
        public ICommand DeleteRowFromList
        {
            get
            {
                if (_deleteRowFromList == null)
                {
                    _deleteRowFromList = new RelayCommand(param => DeleteCoursInList(param), param => true);
                }
                return _deleteRowFromList;
            }
        }
        public string DisciplineSelectedValue
        {
            get { return _disciplineSelectedValue; }
            set { _disciplineSelectedValue = value; OnPropertyChanged(); }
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
        public string ExceptionMessage
        {
            get { return _exceptionMessage; }
            set { _exceptionMessage = value; OnPropertyChanged(); }
        }
        public int ProgresValue
        {
            get { return _progresValue; }
            set
            {
                if(_progresValue == value) 
                    return;
                _progresValue = value;
                OnPropertyChanged();
            }
        }
        public int ProgresValueText
        {
            get { return _progresValueText; }
            set
            {
                if(_progresValueText == value) 
                    return;
                _progresValueText = value;
                OnPropertyChanged("Counter");
            }
        }
        public Visibility BannerVisibility
        {
            get { return _bannerVisibility; }
            set
            {
                if (_bannerVisibility == value)
                    return;
                _bannerVisibility = value; 
                OnPropertyChanged("BannerVisibility"); 
            }
        }
        private void ChangeBannerStatus()
        {
            BannerVisibility = Visibility.Collapsed;
        }
        private void ShowImportDialogue()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = false;
            ofd.Filter = "Excel File(*.xlsx)|*.xlsx|All files (*.*)|*.*";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            bool? reponse = ofd.ShowDialog();
            if(reponse == true)
            {
                string filess = ofd.FileName;
                FileInfo fileInfo1 = new FileInfo(filess);
                string path = fileInfo1.FullName;
                AddTolistOfCard(path);
            }
        }
        private bool CanShowImportDialog()
        {
            if (string.IsNullOrEmpty(NiveauxSelectedValue))
                return false;
            if (string.IsNullOrEmpty(ClassroomSelectedValue))
                return false;
            if (string.IsNullOrEmpty(DisciplineSelectedValue))
                return false;
            return true;
        }
        private void AddTolistOfCard(string path)
        {
            Card = new Card() { DescriptionCours = DisciplineSelectedValue, DisplayNameLevel = NiveauxSelectedValue, DisplayClassroom = ClassroomSelectedValue, FilePath = path };
            Cards.Add(Card);
        }
        private void ShowImportStudDialog()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = false;
            ofd.Filter = "Excel File(*.xlsx)|*.xlsx|All files (*.*)|*.*";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            bool? reponse = ofd.ShowDialog();
            if (reponse == true)
            {
                string filess = ofd.FileName;
                FileInfo fileInfo1 = new FileInfo(filess);
                string path = fileInfo1.FullName;
                //MessageBox.Show(filess);
               // DoublonStudent.Clear();
				readStudentXlsx(path);
              // Sendmessage(path);
            }
        }
        private void ShowImportTeachDialog()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = false;
            ofd.Filter = "Excel File(*.xlsx)|*.xlsx|All files (*.*)|*.*";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            bool? reponse = ofd.ShowDialog();
            if (reponse == true)
            {
                string filess = ofd.FileName;
                FileInfo fileInfo1 = new FileInfo(filess);
                string path = fileInfo1.FullName;
                //BannerVisibility = Visibility.Visible;
                //ExceptionMessage = "Patienter...";
                //MessageBox.Show(path);
                readTeacherXlsx(path);
            }
        }
        private void readXlsx(Card card)
        {
            Excel.Application excelApp = new Excel.Application();
            Workbook excelBook = excelApp.Workbooks.Open(card.FilePath);
            _Worksheet excelSheet = excelBook.Sheets[1];
            Excel.Range excelRange = excelSheet.UsedRange;

            
            int rows = excelRange.Rows.Count;
            int cols = excelRange.Columns.Count;
            try 
            { 
                for (int i = 2; i <= rows; i++)
                {
                    if (excelRange.Cells[i, 1] != null && excelRange.Cells[i, 1].Value2 != null)
                    {
                        Evaluation eva = new Evaluation()
                        {
                            Student = new Student(excelRange.Cells[i, 1].Value2.ToString()),
                            NoteClass = Convert.ToDouble(excelRange.Cells[i, 3].Value2.ToString()),
                            NoteComposition = Convert.ToDouble(excelRange.Cells[i, 4].Value2.ToString()),
                            Niveau = card.DisplayNameLevel,
                            Classroom = card.DisplayClassroom,
                            Matiere = ConduiteConverter(card.DescriptionCours),
                            Coef = reportRepository.GetCoefficient(card.DisplayNameLevel, card.DisplayClassroom)
                        };
                        Evaluations.Add(eva);
                    }
                }
            }
            catch (Exception)
            {
                BannerVisibility = Visibility.Visible;
                ExceptionMessage = "Une des cellule du fichier importer est null";
                Evaluations.Clear();
            }
            excelApp.Quit();
            Marshal.ReleaseComObject(excelApp);

            if (reportRepository.CheckCoursForClassAndLevel(card.DisplayNameLevel, card.DisplayClassroom, card.DescriptionCours))
            {
                BannerVisibility = Visibility.Visible;
                ExceptionMessage = "La note a été deja enregistré";
                Evaluations.Clear();
            }
            if(!reportRepository.CheckCoursForClassAndLevel(card.DisplayNameLevel, card.DisplayClassroom, card.DescriptionCours))
            {
                foreach (var item in Evaluations)
                {
                    reportRepository.AddRange(item);
                }
                Evaluations.Clear();
            }

            //foreach (var item in Evaluations)
            //{
            //    reportRepository.AddRange(item);
            //}
            //Evaluations.Clear();
        }
        private void AddCoursInDb(object param)
        {
            Card = param as Card;
            int index = Cards.IndexOf(param as Card);
            if (index > -1 && index < Cards.Count)
            {
                Card = Cards[index];
                Cards.RemoveAt(index);
                var t = Task.Run(() => readXlsx(Card));
                t.Wait();
                t.Dispose();
            }
            ShowNote();
        }
        private void DeleteCoursInList(object param)
        {
            Card = param as Card;
            int index = Cards.IndexOf(param as Card);
            if (index > -1 && index < Cards.Count)
            {
                Cards.RemoveAt(index);
            }
            Evaluations.Clear();
        }
        private string ConduiteConverter(string i_str)
        {
            //string returnValue = "";
            if(i_str == "Conduite")
            {
                return "_"+i_str;
            }
            return i_str;
        }
        private void readStudentXlsx(string path)
        {
            Excel.Application excelApp = new Excel.Application();
            Workbook excelBook = excelApp.Workbooks.Open(path);
            _Worksheet excelSheet = excelBook.Sheets[1];
            Excel.Range excelRange = excelSheet.UsedRange;


			int rows = excelRange.Rows.Count;
            int cols = excelRange.Columns.Count;

            try
            {
                for (int i = 2; i <= rows; i++)
                {
                    if (excelRange.Cells[i, 1] != null && excelRange.Cells[i, 1].Value2 != null)
                    {
                        Student st = new Student()
                        {
                            Register = excelRange.Cells[i, 2].Value2.ToString(),
                            //Register = Convert.ToInt32(excelRange.Cells[i, 1].Value2.ToString()),
                            FullName = excelRange.Cells[i, 3].Value2.ToString(),
                            Gender = excelRange.Cells[i, 4].Value2.ToString(),
                            Increase = excelRange.Cells[i, 7].Value2.ToString(),
                            Niveau = new Niveau() { DisplayName = excelRange.Cells[i, 5].Value2.ToString() },
                            Classroom = new Classroom() { DisplayName = excelRange.Cells[i, 6].Value2.ToString() },
                            
                        };
                        StudentListFromXlsx.Add(st);
                    }
                }
                CheckDoubleData(StudentListFromXlsx);
            }
            catch (RuntimeBinderException e)
            {
                BannerVisibility = Visibility.Visible;
                ExceptionMessage = "Une des cellule du fichier importer est null => " + e.Message;
                StudentListFromXlsx.Clear();
                DoublonStudent.Clear();
            }

            excelApp.Quit();
            Marshal.ReleaseComObject(excelApp);
        }
        ObservableCollection<Student> list = new ObservableCollection<Student>();
        private void CheckDoubleData(ObservableCollection<Student> students)
        {
            var q = from c in students
                    group c by c.Register into g
                    where g.Skip(1).Any()
                    from c in g
                    select c;
            list.Clear();
            foreach (var item in q) { list.Add(item); }
            if (list.Count() > 0)
            {
                DoublonStudent.Clear();
                BannerVisibility = Visibility.Visible;
                ExceptionMessage = "Error doublon, le fichier n'a pas été inserer!";
                DoublonStudent = new ObservableCollection<Student>(list);
            }
            else
            {
                foreach (var item in students)
                {
                    reportRepository.AddRangeStudent(item);
                }
                GetAllStudentFromDb.Clear();
                GetAllStudentFromDb = new ObservableCollection<Student>(reportRepository.GetAllStudent());
                BannerVisibility = Visibility.Visible;
                ExceptionMessage = "Inserer!";
                DoublonStudent.Clear();
            }
            students.Clear();
        }
        private void readTeacherXlsx(string path)
        {
            Excel.Application excelApp = new Excel.Application();
            Workbook excelBook = excelApp.Workbooks.Open(path);
            _Worksheet excelSheet = excelBook.Sheets[1];
            Excel.Range excelRange = excelSheet.UsedRange;

            int rows = excelRange.Rows.Count;
            int cols = excelRange.Columns.Count;
            try
            {
                for (int i = 2; i <= rows; i++)
                {
                    if (excelRange.Cells[i, 1] != null && excelRange.Cells[i, 1].Value2 != null)
                    {
                        Teacher teacher = new Teacher()
                        {
                            FullName = excelRange.Cells[i, 2].Value2.ToString(),
                            Niveau = new Niveau()
                            {
                                DisplayName = excelRange.Cells[i, 3].Value2.ToString(),
                                Classroom = new Classroom()
                                {
                                    DisplayName = excelRange.Cells[i, 4].Value2.ToString(),
                                },
                            }
                        };
                        TeacherListFromXlsx.Add(teacher);
                    }
                }
            }
            catch (Exception)
            {
                BannerVisibility = Visibility.Visible;
                ExceptionMessage = "Une des cellule du fichier importer est null";
                TeacherListFromXlsx.Clear();
            }
            excelApp.Quit();
            Marshal.ReleaseComObject(excelApp);
            foreach (var item in TeacherListFromXlsx)
            {
                //reportRepository.DeleteTeacher();
                reportRepository.AddRangeTeacher(item);
            }

            GetAllTeacherFromDb.Clear();
            GetAllTeacherFromDb = new ObservableCollection<Teacher>(reportRepository.GetAllTeacher());
            TeacherListFromXlsx.Clear();
        }

        private void ShowNote()
        {
            Evaluations.Clear();
            EvaluationEdition.Clear();
            EvaluationEdition = new ObservableCollection<Evaluation>(reportRepository.GettEditionEvaluation(NiveauxSelectedValue, ClassroomSelectedValue));
        }
        public NoteViewModel()
        {
            reportRepository = new ReportRepository();
            BannerVisibility = Visibility.Collapsed;
            LoadData();
        }
        private void LoadData()
        {
            Cards = new ObservableCollection<Card>();
            Disciplines = new ObservableCollection<Discipline>(reportRepository.GetDiscipline());
            Classrooms = new ObservableCollection<Classroom>(reportRepository.GetClassroom());
            Niveaux = new ObservableCollection<Niveau>(reportRepository.GetNiveau());           
            GetAllStudentFromDb = new ObservableCollection<Student>(reportRepository.GetAllStudent());
            GetAllTeacherFromDb = new ObservableCollection<Teacher>(reportRepository.GetAllTeacher());
            
            GetAllEvaluationFromDb = new ObservableCollection<Evaluation>(reportRepository.GettAllEvaluationAndStudent());
        }
    }
}