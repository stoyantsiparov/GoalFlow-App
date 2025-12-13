namespace GoalFlowApp.Helpers
{
    public static class DateHelper
    {
        /// <summary>
        /// Determines whether the specified date falls within the current week.
        /// </summary>
        public static bool IsDateInCurrentWeek(DateTime date, DayOfWeek startOfWeek = DayOfWeek.Monday)
        {
            DateTime today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - startOfWeek)) % 7;
            DateTime weekStart = today.AddDays(-diff).Date;
            DateTime weekEnd = weekStart.AddDays(6).Date;

            return date.Date >= weekStart && date.Date <= weekEnd;
        }

        /// <summary>
        /// Determines whether the specified date falls within the current month and year.
        /// </summary>
        public static bool IsDateInCurrentMonth(DateTime date)
        {
            var today = DateTime.Today;
            return date.Year == today.Year && date.Month == today.Month;
        }
    }
}