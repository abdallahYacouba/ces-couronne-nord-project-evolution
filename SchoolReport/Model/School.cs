using SchoolReport.Helpers;
using System.Windows.Media;

namespace SchoolReport.Model
{
    public class School : ObservableObject
    {
        private string _status;
        private string _displayName;
        private string _phone1;
        private string _email;
        private string _direction;
        private string _inspection;
        private string _director;
        //private int _isReplaced;
        private string _imagePathUrl;

        public string Status
        {
            get { return _status; }
            set
            {
                if (_status == value) return;
                _status = value;
                OnPropertyChanged();
            }
        }
        public string DisplayName
        {
            get { return _displayName; }
            set
            {
                if (_displayName == value) return;
                _displayName = value;
                OnPropertyChanged();
            }
        }
        public string Phone1
        {
            get { return _phone1; }
            set
            {
                if (_phone1 == value)
                    return;
                _phone1 = value;
                OnPropertyChanged();
            }
        }
        public string Email
        {
            get { return _email; }
            set
            {
                if (_email == value)
                    return;
                _email = value;
                OnPropertyChanged();
            }
        }
        public string Director
        {
            get { return _director; }
            set
            {
                if(_director == value) return;
                _director = value;
                OnPropertyChanged();
            }
        }
        public string Direction
        {
            get { return _direction; }
            set
            {
                if(_direction == value) return; 
                _direction = value;
                OnPropertyChanged();
            }
        }
        public string Inspection
        {
            get { return _inspection; }
            set
            {
                if (_inspection == value) return;
                _inspection = value;
                OnPropertyChanged();
            }
        }
        //public int IsReplaced
        //{
        //    get { return _isReplaced; }
        //    set
        //    {
        //        if(_isReplaced == value) return;    
        //        _isReplaced = value;
        //        OnPropertyChanged();
        //    }
        //}
        public string ImagePathUrl
        {
            get { return _imagePathUrl; }
            set
            {
                if (_imagePathUrl == value) return;
                _imagePathUrl = value;
                OnPropertyChanged();
            }
        }
    }
}
