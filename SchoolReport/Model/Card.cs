using SchoolReport.Helpers;

namespace SchoolReport.Model
{
    public class Card : ObservableObject
    {
        private string _displayClassroom;
        private string _displayNameLevel;
        private string _descriptionCours;
        private string _filePath;

        public string DisplayClassroom 
        {
            get { return _displayClassroom; }
            set
            {
                if(_displayClassroom == value) return;
                _displayClassroom = value;
                OnPropertyChanged();
            }
        }
        public string DisplayNameLevel 
        {
            get { return _displayNameLevel; }
            set
            {
                if (_displayNameLevel == value) return;
                _displayNameLevel = value;
                OnPropertyChanged();
            }
        }
        public string DescriptionCours 
        {
            get { return _descriptionCours; }
            set
            {
                if (_descriptionCours == value) return;
                _descriptionCours = value;
                OnPropertyChanged();
            }
        }
        public string FilePath 
        {
            get { return _filePath; }
            set
            {
                if (_filePath == value) return;
                _filePath = value;
                OnPropertyChanged();
            }
        }
    }
}
