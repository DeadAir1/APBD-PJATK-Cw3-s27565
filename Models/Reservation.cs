using System.ComponentModel.DataAnnotations;

namespace APBD_PJATK_Cw3_s27565.Models;

public class Reservation
{
    public static readonly HashSet<string> AllowedStatuses = new()
    {
        "planned",
        "confirmed",
        "cancelled"
    };
    [Required]
    public int Id { get; set; }
    [Required]
    public int RoomId  { get; set; }
    [Required]
    public string OrganizerName { get; set; }
    [Required]
    public string Topic { get; set; }
    public DateOnly Date { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
    [Required]
    public string Status { get; set; }
    
}