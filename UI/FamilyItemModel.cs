using System;
using System.ComponentModel;

namespace RevitProjectFamilyRenamer_R24.UI
{
    public class FamilyItemModel : INotifyPropertyChanged
    {
        public static event EventHandler SelectionChanged;

        private bool _isSelected = true;
        public bool IsSelected
        {
            get { return _isSelected; }
            set 
            { 
                if (_isSelected != value) 
                {
                    _isSelected = value; 
                    OnPropertyChanged(nameof(IsSelected)); 
                    SelectionChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        private string _originalName;
        public string OriginalName
        {
            get { return _originalName; }
            set
            {
                _originalName = value;
                OnPropertyChanged(nameof(OriginalName));
                OnPropertyChanged(nameof(IsNameChanged));
            }
        }

        public string CategoryName { get; set; }

        private string _newName;
        public string NewName
        {
            get { return _newName; }
            set 
            { 
                _newName = value; 
                OnPropertyChanged(nameof(NewName)); 
                OnPropertyChanged(nameof(IsNameChanged));
            }
        }

        public bool IsNameChanged => OriginalName != NewName && OriginalName != null && NewName != null;

        private string _status = "Pending";
        public string Status
        {
            get { return _status; }
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public Autodesk.Revit.DB.Family RevitFamily { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
