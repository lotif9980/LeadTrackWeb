namespace LeadTrackWeb.Models
{
    public class Menu
    {
        public int Id { get; set; }
        public string? MenuName { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public int? ParentMenuId { get; set; }
        public int? MenuOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
