using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GoalFlowApp.Models
{
    public class CategoryStats : INotifyPropertyChanged
    {
        private int _points;
        private int _count;

        public GoalType Type { get; set; }
        public string Title { get; set; }
        public string ImageSource { get; set; }

        /// <summary>
        /// Total points accumulated in this category.
        /// Updates the DisplayText property when changed.
        /// </summary>
        public int Points
        {
            get => _points;
            set
            {
                if (_points == value) return;
                _points = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        /// <summary>
        /// Total number of achievements completed in this category.
        /// Updates the DisplayText property when changed.
        /// </summary>
        public int Count
        {
            get => _count;
            set
            {
                if (_count == value) return;
                _count = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
            }
        }
        public string DisplayText => $"Точки: {Points} / Изпълнени: {Count}";

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the PropertyChanged event to notify the UI or other subscribers that a property value has changed.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}