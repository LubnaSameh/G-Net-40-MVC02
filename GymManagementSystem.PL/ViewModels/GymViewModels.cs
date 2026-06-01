using System.ComponentModel.DataAnnotations;
using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.ViewModels;

public class DashboardViewModel
{
    public int MembersCount { get; set; }
    public int TrainersCount { get; set; }
    public int ActivePlansCount { get; set; }
    public int UpcomingSessionsCount { get; set; }
    public int ActiveMembershipsCount { get; set; }
    public int BookingsCount { get; set; }
}

public abstract class GymUserFormViewModel
{
    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Use a valid Egyptian phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);

    [Required]
    public Gender Gender { get; set; }

    [Required, StringLength(10)]
    public string BuildingNumber { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string City { get; set; } = string.Empty;
}

public class MemberFormViewModel : GymUserFormViewModel
{
    public int Id { get; set; }

    [StringLength(250)]
    public string? Photo { get; set; }

    [Range(1, 300)]
    public decimal Height { get; set; }

    [Range(1, 500)]
    public decimal Weight { get; set; }

    [Required, StringLength(3)]
    public string BloodType { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Note { get; set; }
}

public class TrainerFormViewModel : GymUserFormViewModel
{
    public int Id { get; set; }

    [Required]
    public TrainerSpecialty Specialties { get; set; }
}

public class PlanEditViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Range(1, 99999999)]
    public decimal Price { get; set; }
}

public class SessionFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 25)]
    public int Capacity { get; set; } = 10;

    [Required]
    public DateTime StartDate { get; set; } = DateTime.Now.AddDays(1);

    [Required]
    public DateTime EndDate { get; set; } = DateTime.Now.AddDays(1).AddHours(1);

    [Required]
    public int TrainerId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}

public class MembershipCreateViewModel
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int PlanId { get; set; }
}

public class BookingCreateViewModel
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int SessionId { get; set; }
}

public class MemberSessionIndexViewModel
{
    public IEnumerable<Session> UpcomingSessions { get; set; } = Array.Empty<Session>();
    public IEnumerable<Session> OngoingSessions { get; set; } = Array.Empty<Session>();
    public IEnumerable<Booking> Bookings { get; set; } = Array.Empty<Booking>();
}

public class SessionMembersViewModel
{
    public Session Session { get; set; } = new();
    public IEnumerable<Booking> Bookings { get; set; } = Array.Empty<Booking>();
    public bool CanMarkAttendance { get; set; }
}

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class SelectListData
{
    public IEnumerable<SelectListItem> Members { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Plans { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Sessions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Trainers { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Categories { get; set; } = Array.Empty<SelectListItem>();
}
