namespace PetCareManagement.MVC.ViewModels
{
    public class TimeSlotListVM
    {
        public long Id { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string DisplayName { get; set; }
    }
}
