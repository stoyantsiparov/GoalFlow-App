using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using GoalFlowApp.Models;

namespace GoalFlowApp.Services
{
    public class DataService
    {
        private readonly string _filePath;

        public ObservableCollection<Goal> Goals { get; private set; }

        /// <summary>
        /// Initializes a new instance of the DataService.
        /// Sets up the file path and loads existing data from storage.
        /// </summary>
        public DataService()
        {
            string folder = FileSystem.AppDataDirectory;
            _filePath = Path.Combine(folder, "goalflow_data.json");

            Goals = new ObservableCollection<Goal>();

            LoadGoals();
        }

        // --- READ/WRITE METHODS ---

        /// <summary>
        /// Serializes the goals collection to JSON and writes it to the local file.
        /// </summary>
        private void SaveGoals()
        {
            try
            {
                // Using ReferenceHandler.IgnoreCycles to prevent errors due to circular references 
                // between Goal (which has Achievements) and Achievement (which links back to Goal).
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                string json = JsonSerializer.Serialize(Goals, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        /// <summary>
        /// Reads the JSON file from local storage and deserializes data into the Goals collection.
        /// </summary>
        private void LoadGoals()
        {
            if (!File.Exists(_filePath)) return;

            try
            {
                string json = File.ReadAllText(_filePath);

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                var loadedData = JsonSerializer.Deserialize<ObservableCollection<Goal>>(json, options);

                if (loadedData != null)
                {
                    foreach (var goal in loadedData)
                    {
                        Goals.Add(goal);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading data: {ex.Message}");
            }
        }

        // --- CRUD METHODS ---

        /// <summary>
        /// Adds a new goal or updates an existing one in the collection, then saves changes to the file.
        /// </summary>
        public void SaveOrUpdateGoal(Goal goal)
        {
            var existing = Goals.FirstOrDefault(g => g.Id == goal.Id);

            if (existing == null)
            {
                Goals.Add(goal);
            }
            else
            {
                int index = Goals.IndexOf(existing);
                Goals[index] = goal;
            }

            SaveGoals();
        }

        /// <summary>
        /// Removes a specific goal from the collection and saves changes to the file.
        /// </summary>
        public void Remove(Goal goal)
        {
            if (Goals.Contains(goal))
            {
                Goals.Remove(goal);
                SaveGoals();
            }
        }
    }
}