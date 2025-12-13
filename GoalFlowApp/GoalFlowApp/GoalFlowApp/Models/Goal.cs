using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GoalFlowApp.Models
{
    /// <summary>
    /// Defines the frequency at which a goal should be repeated.
    /// </summary>
    public enum GoalFrequency
    {
        None,
        Daily,
        Weekly,
        Monthly
    }

    /// <summary>
    /// Defines the category or domain of the goal.
    /// </summary>
    public enum GoalType
    {
        Finance,
        Sport,
        Learning,
        Personal
    }

    /// <summary>
    /// Represents a user-defined goal. 
    /// Implements INotifyPropertyChanged to support real-time UI updates via data binding.
    /// </summary>
    public class Goal : INotifyPropertyChanged
    {
        private Guid _id = Guid.NewGuid();
        private GoalType _type;
        private string _description;
        private string _measure;
        private double _quantity;
        private GoalFrequency _frequency = GoalFrequency.None;
        private DateTime? _dueDate;
        private List<Achievement> _achievements = new();

        /// <summary>
        /// Gets a formatted string combining the quantity and the unit of measure (e.g., "10 km").
        /// Useful for display purposes in the UI.
        /// </summary>
        public string QuantityAndMeasure => $"{Quantity:0.##} {Measure}";

        /// <summary>
        /// Gets the fixed number of reward points (10) awarded for completing this goal.
        /// </summary>
        public int RewardPoints => 10;

        /// <summary>
        /// Gets or sets the unique identifier for the goal.
        /// </summary>
        public Guid Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        /// <summary>
        /// Gets or sets the category of the goal (e.g., Sport, Finance).
        /// </summary>
        public GoalType Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }

        /// <summary>
        /// Gets or sets the textual description or title of the goal.
        /// </summary>
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        /// <summary>
        /// Gets or sets the unit of measurement (e.g., "km", "pages", "BGN").
        /// </summary>
        public string Measure
        {
            get => _measure;
            set => SetProperty(ref _measure, value);
        }

        /// <summary>
        /// Gets or sets the target numeric quantity to achieve.
        /// </summary>
        public double Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        /// <summary>
        /// Gets or sets how often the goal repeats (Daily, Weekly, Monthly, or None).
        /// </summary>
        public GoalFrequency Frequency
        {
            get => _frequency;
            set => SetProperty(ref _frequency, value);
        }

        /// <summary>
        /// Gets or sets the specific deadline for the goal, if applicable.
        /// </summary>
        public DateTime? DueDate
        {
            get => _dueDate;
            set => SetProperty(ref _dueDate, value);
        }

        /// <summary>
        /// Gets or sets the list of completion records (achievements) associated with this goal.
        /// </summary>
        public List<Achievement> Achievements
        {
            get => _achievements;
            set => SetProperty(ref _achievements, value);
        }

        /// <summary>
        /// Gets the image filename string corresponding to the goal type.
        /// Used for binding image sources in the UI.
        /// </summary>
        public string CurrentImage => Type switch
        {
            GoalType.Finance => "fingoal.png",
            GoalType.Sport => "healthgoal.png",
            GoalType.Learning => "edugoal.png",
            GoalType.Personal => "personalgoal.png",
            _ => "personalgoal.png"
        };

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Helper method to set a property value and raise the PropertyChanged event if the value has changed.
        /// </summary>
        protected bool SetProperty<T>(ref T backingField, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingField, value)) return false;
            backingField = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Raises the PropertyChanged event to notify the UI of updates.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}