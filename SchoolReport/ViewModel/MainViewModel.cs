using Microsoft.Win32;
using SchoolReport.DataAccess;
using SchoolReport.Helpers;
using SchoolReport.Lookup;
using SchoolReport.Model;
using SchoolReport.Properties;
using SchoolReport.Views;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace SchoolReport.ViewModel
{
    public class MainViewModel : ObservableObject
    {
        private ReportRepository repository;
        private FrameworkElement _container;
        private ICommand _uploadLogo;
		private CommandViewModel _settingAppControl;
        private ObservableCollection<CommandViewModel> _sideBarMenuNavigation;
        private ICommand _closePanlConfigure;
        private ICommand _addSchoolInformation;
        private Visibility _configurePanelState;
        private School _school;
        private BitmapImage _schoolLogo;
        private string _imagePath;

        //   CONST >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
        protected virtual string HomeIconString => IconLookup.HomeIcon;
        protected virtual string ReportIconString => IconLookup.ReportIcon;

        //  PUBLIC >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
        public FrameworkElement Container
        {
            get { return _container; }
            set 
            { 
                if (value == _container) return;
                _container = value; 
                OnPropertyChanged();
            }
        }
        public CommandViewModel SettingAppControl
        {
            get 
            {
                if (_settingAppControl == null)
                {
                    _settingAppControl = new CommandViewModel
                    {
                        DisplayName = "Parametre",
                        Command = new RelayCommand(param => ShowSettingPanelControl(), param => true)
                    };
                }
                return _settingAppControl; 
            }
        }
        public ICommand UploadLogo
        {
            get
            {
                if(_uploadLogo == null)
                {
                    _uploadLogo = new RelayCommand(param => ShowUploadLogo(), param => true);
                }
                return _uploadLogo;
            }
        }
		public ObservableCollection<CommandViewModel> SideBarMenuNavigation
        {
            get
            {
                if(_sideBarMenuNavigation == null)
                {
                    SideBarMenuNavigation = new ObservableCollection<CommandViewModel>() {
						new CommandViewModel
				        {
					        IconData = System.Windows.Media.Geometry.Parse(IconLookup.HomeIcon),
					        DisplayName = "Accueil",
					        Command = new RelayCommand(param => ShowNoteControl(), param => true),
					        IsCheck = true,
				        },
					    new CommandViewModel
					    {
						    IconData = System.Windows.Media.Geometry.Parse(IconLookup.ReportIcon),
						    DisplayName = "Bulletin",
						    Command = new RelayCommand(param => ShowReportControl(), param => true),
						    IsCheck = false,
					    },
				    };
                }
                return _sideBarMenuNavigation;
            }
           set { _sideBarMenuNavigation = value; }
        }
		public ICommand ClosePanlConfigure
        {
            get
            {
                if(_closePanlConfigure== null)
                {
                    _closePanlConfigure = new RelayCommand(param => HideSettingPanelControl(), param => true);
                }
                return _closePanlConfigure;
            }
        }
        public ICommand AddSchoolInformation
        {
            get
            {
                if(_addSchoolInformation== null)
                {
                    _addSchoolInformation = new RelayCommand(param => AddSchool(), param => CanAddSchool());
                }
                return _addSchoolInformation;
            }
        }
        public Visibility ConfigurePanelState
        {
            get { return _configurePanelState; }
            set
            {
                if (value == _configurePanelState) return;
                _configurePanelState = value;
                OnPropertyChanged();
            }
        }
        public School School
        {
            get { return _school; }
            set
            {
                if(_school == value) 
                    return;
                _school = value; 
                OnPropertyChanged();
            }
        }
        public BitmapImage SchoolLogo
        {
            get { return _schoolLogo; }
            set
            {
                if(value == _schoolLogo) return;
                _schoolLogo = value;
                OnPropertyChanged();
            }
        }
        public string ImagePath
        {
            get { return _imagePath; }
            set
            {
                if(value == _imagePath) return;
				_imagePath = value;
                OnPropertyChanged();
            }
        }

        // CONSTRUCTOR >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
        public MainViewModel() 
        {
            repository = new ReportRepository();
            School = new School();
			ConfigurePanelState = Visibility.Collapsed;
            ShowNoteControl();
        }



        // METHODE >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
        private bool CanAddSchool()
        {
            return true;
        }
        private void AddSchool()
        {
            if(School != null) 
            {
                School sch = new School()
                {
                    Status = School.Status,
                    DisplayName = School.DisplayName,
                    Phone1 = School.Phone1,
                    Email = School.Email,
                    Director = School.Director,
                    Direction = School.Direction,
                    Inspection = School.Inspection,
                    //IsReplaced = 1,
                    ImagePathUrl = ImagePath,
                };
                //MessageBox.Show(sch.ImagePathUrl);
                repository.AddSchoolInformation(sch);
            };
            School = null;
            SchoolLogo= null;
        }
        private void ShowSettingPanelControl()
        {
            ConfigurePanelState = Visibility.Visible;
			School = repository.GetSchoolInformation();
		}
        private void HideSettingPanelControl()
        {
            ConfigurePanelState = Visibility.Collapsed;
        }
        private void ShowNoteControl()
        {
            SwitchView("NoteView");
        }
        private void ShowReportControl()
        {
            SwitchView("ReportView");
        }
        private void ShowUploadLogo()
        {
            //string destinationPath  = @"..\..\Img\";
			OpenFileDialog op = new OpenFileDialog();
			op.Title = "Select a picture";
			op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
				"JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
				"Portable Network Graphic (*.png)|*.png";
			if (op.ShowDialog() == true)
			{
				FileInfo fi = new FileInfo(op.FileName);
				string sourcePath = op.FileName;
				string filname = DateTime.Now.ToString("mmssfffffff") + fi.Name;
				//MessageBox.Show(filname + "____" + sourcePath + "---" + destinationPath+"\\"+filname);
				//---MessageBox.Show(filname);
				SchoolLogo = new BitmapImage(new Uri(op.FileName));
                //string[] files = Directory.GetFiles(destinationPath);
                //foreach (string file in files)
                //{
                //    File.Delete(file);
                //}
                //File.Copy(sourcePath, destinationPath + filname);
                File.Copy(sourcePath, Path.GetDirectoryName(Environment.CurrentDirectory) + @"\Img\" + filname);
                //ImagePath = destinationPath + filname;
                //ImagePath = Path.GetFullPath(filname);

                ImagePath = Path.GetDirectoryName(Environment.CurrentDirectory) + @"\Img\" + filname;

				//MessageBox.Show(ImagePath);
				//MessageBox.Show(DateTime.Now.ToString()+filname);
            }
			//MessageBox.Show("OK");
		}
        
		public void SwitchView(string viewName)
        {
            switch (viewName)
            {
                case "NoteView":
                    NoteViewModel Nvm = new NoteViewModel();
                    Container = new NoteView { DataContext = Nvm };
                    break;
                case "ReportView":
                    ReportViewModel Rvm = new ReportViewModel();
                    Container = new ReportView { DataContext = Rvm };
                    break;
                default:
                    break;
            }
        }
    }
}
