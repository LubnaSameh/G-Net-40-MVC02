using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Mapping;

public static class DtoMapper
{
    public static DashboardViewModel ToViewModel(this DashboardDto dto) => new()
    {
        MembersCount = dto.MembersCount,
        TrainersCount = dto.TrainersCount,
        ActivePlansCount = dto.ActivePlansCount,
        UpcomingSessionsCount = dto.UpcomingSessionsCount,
        ActiveMembershipsCount = dto.ActiveMembershipsCount,
        BookingsCount = dto.BookingsCount
    };

    public static MemberFormDto ToDto(this MemberFormViewModel vm) => new()
    {
        Id = vm.Id,
        Name = vm.Name,
        Email = vm.Email,
        Phone = vm.Phone,
        DateOfBirth = vm.DateOfBirth,
        Gender = vm.Gender,
        BuildingNumber = vm.BuildingNumber,
        Street = vm.Street,
        City = vm.City,
        Photo = vm.Photo,
        Height = vm.Height,
        Weight = vm.Weight,
        BloodType = vm.BloodType,
        Note = vm.Note
    };

    public static MemberFormViewModel ToViewModel(this MemberFormDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Email = dto.Email,
        Phone = dto.Phone,
        DateOfBirth = dto.DateOfBirth,
        Gender = dto.Gender,
        BuildingNumber = dto.BuildingNumber,
        Street = dto.Street,
        City = dto.City,
        Photo = dto.Photo,
        Height = dto.Height,
        Weight = dto.Weight,
        BloodType = dto.BloodType,
        Note = dto.Note
    };

    public static TrainerFormDto ToDto(this TrainerFormViewModel vm) => new()
    {
        Id = vm.Id,
        Name = vm.Name,
        Email = vm.Email,
        Phone = vm.Phone,
        DateOfBirth = vm.DateOfBirth,
        Gender = vm.Gender,
        BuildingNumber = vm.BuildingNumber,
        Street = vm.Street,
        City = vm.City,
        Specialties = vm.Specialties
    };

    public static TrainerFormViewModel ToViewModel(this TrainerFormDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Email = dto.Email,
        Phone = dto.Phone,
        DateOfBirth = dto.DateOfBirth,
        Gender = dto.Gender,
        BuildingNumber = dto.BuildingNumber,
        Street = dto.Street,
        City = dto.City,
        Specialties = dto.Specialties
    };

    public static PlanEditDto ToDto(this PlanEditViewModel vm) => new()
    {
        Id = vm.Id,
        Name = vm.Name,
        Description = vm.Description,
        DurationDays = vm.DurationDays,
        Price = vm.Price
    };

    public static PlanEditViewModel ToViewModel(this PlanEditDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Description = dto.Description,
        DurationDays = dto.DurationDays,
        Price = dto.Price
    };

    public static SessionFormDto ToDto(this SessionFormViewModel vm) => new()
    {
        Id = vm.Id,
        Description = vm.Description,
        Capacity = vm.Capacity,
        StartDate = vm.StartDate,
        EndDate = vm.EndDate,
        TrainerId = vm.TrainerId,
        CategoryId = vm.CategoryId
    };

    public static SessionFormViewModel ToViewModel(this SessionFormDto dto) => new()
    {
        Id = dto.Id,
        Description = dto.Description,
        Capacity = dto.Capacity,
        StartDate = dto.StartDate,
        EndDate = dto.EndDate,
        TrainerId = dto.TrainerId,
        CategoryId = dto.CategoryId
    };

    public static MembershipCreateDto ToDto(this MembershipCreateViewModel vm) => new()
    {
        MemberId = vm.MemberId,
        PlanId = vm.PlanId
    };

    public static BookingCreateDto ToDto(this BookingCreateViewModel vm) => new()
    {
        MemberId = vm.MemberId,
        SessionId = vm.SessionId
    };

    public static IEnumerable<SelectListItem> ToSelectList(this IEnumerable<SelectItemDto> items) =>
        items.Select(x => new SelectListItem(x.Text, x.Value));
}
