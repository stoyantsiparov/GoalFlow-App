namespace GoalFlowApp.Models
{
    public class Achievement
    {
        public int Id { get; set; }
        public Guid GoalId { get; set; }
        public DateTime Date { get; set; }
        public int Points { get; set; }

        public Goal Goal { get; set; }
    }
}
