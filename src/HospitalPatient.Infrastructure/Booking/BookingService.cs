using System.Data;
using HospitalPatient.Application.Booking;
using Microsoft.EntityFrameworkCore;
namespace HospitalPatient.Infrastructure.Booking;
public sealed class BookingService(BookingDbContext db) {
 public async Task<IReadOnlyList<DepartmentListItem>> GetDepartmentsAsync(CancellationToken ct)=>await db.Departments.AsNoTracking().Where(x=>x.IsActive).OrderBy(x=>x.Name).Select(x=>new DepartmentListItem(x.Id,x.Name,x.Location,x.Summary)).ToListAsync(ct);
 public async Task<IReadOnlyList<DoctorListItem>> GetDoctorsAsync(string? departmentId,CancellationToken ct)=>await db.Doctors.AsNoTracking().Where(x=>x.IsActive&&(departmentId==null||x.DepartmentId==departmentId)).OrderBy(x=>x.Name).Select(x=>new DoctorListItem(x.Id,x.DepartmentId,x.Name,x.Title,x.Specialty,x.AvatarUrl)).ToListAsync(ct);
 public async Task<IReadOnlyList<ScheduleListItem>> GetSchedulesAsync(string doctorId,DateOnly? date,CancellationToken ct)=>await db.Schedules.AsNoTracking().Where(x=>x.DoctorId==doctorId&&x.Status=="Available"&&x.VisitDate>=DateOnly.FromDateTime(DateTime.Today)&&(date==null||x.VisitDate==date)).OrderBy(x=>x.VisitDate).ThenBy(x=>x.StartTime).Select(x=>new ScheduleListItem(x.Id,x.DoctorId,x.VisitDate.ToString("yyyy-MM-dd"),x.Period,x.StartTime.ToString("HH:mm"),x.Fee,x.TotalSlots-x.BookedCount,x.Status)).ToListAsync(ct);
 public async Task<(bool Success,string Code,string Message,AppointmentListItem? Data)> CreateAsync(CreateAppointmentRequest r,CancellationToken ct) {
  if(string.IsNullOrWhiteSpace(r.PatientId)||string.IsNullOrWhiteSpace(r.ScheduleId))return(false,"VALIDATION_ERROR","就诊人和号源不能为空。",null);
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);
  if(await db.Appointments.AnyAsync(x=>x.PatientId==r.PatientId&&x.ScheduleId==r.ScheduleId&&x.ActiveKey=="ACTIVE",ct))return(false,"DUPLICATE_BOOKING","您已预约该时段，请勿重复提交。",null);
  var changed=await db.Schedules.Where(x=>x.Id==r.ScheduleId&&x.Status=="Available"&&x.VisitDate>=DateOnly.FromDateTime(DateTime.Today)&&x.BookedCount<x.TotalSlots).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.BookedCount,x=>x.BookedCount+1),ct);
  if(changed==0){await tx.RollbackAsync(ct);return(false,"SLOT_UNAVAILABLE","该号源已约满、停诊或不可预约，请重新选择。",null);}
  var schedule=await db.Schedules.AsNoTracking().Include(x=>x.Doctor).ThenInclude(x=>x!.Department).SingleAsync(x=>x.Id==r.ScheduleId,ct);
  var a=new AppointmentEntity{AppointmentNo=$"AP{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(1000,9999)}",PatientId=r.PatientId.Trim(),ScheduleId=schedule.Id};
  db.Appointments.Add(a);
  try{await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}catch(DbUpdateException){await tx.RollbackAsync(ct);return(false,"DUPLICATE_BOOKING","预约未完成，可能已存在相同预约，请刷新预约记录。",null);}
  return(true,"OK","预约成功。",ToItem(a,schedule));
 }
 public async Task<IReadOnlyList<AppointmentListItem>> GetAppointmentsAsync(string patientId,CancellationToken ct)=>await db.Appointments.AsNoTracking().Where(x=>x.PatientId==patientId).Include(x=>x.Schedule).ThenInclude(x=>x!.Doctor).ThenInclude(x=>x!.Department).OrderByDescending(x=>x.CreatedAtUtc).Select(x=>new AppointmentListItem(x.Id,x.AppointmentNo,x.PatientId,x.Schedule!.Doctor!.Department!.Name,x.Schedule.Doctor.Name,x.Schedule.VisitDate.ToString("yyyy-MM-dd"),x.Schedule.StartTime.ToString("HH:mm"),x.Schedule.Doctor.Department.Location??"",x.Schedule.Fee,x.Status,x.CreatedAtUtc)).ToListAsync(ct);
 public async Task<(bool Success,string Code,string Message)> CancelAsync(string id,string patientId,CancellationToken ct){
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);
  var a=await db.Appointments.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id&&x.PatientId==patientId&&x.Status=="Confirmed",ct);
  if(a is null)return(false,"NOT_FOUND","预约不存在或当前状态不可取消。");
  var changed=await db.Appointments.Where(x=>x.Id==id&&x.PatientId==patientId&&x.Status=="Confirmed").ExecuteUpdateAsync(s=>s.SetProperty(x=>x.Status,"Cancelled").SetProperty(x=>x.ActiveKey,(string?)null).SetProperty(x=>x.CancelledAtUtc,DateTime.UtcNow),ct);
  if(changed==0){await tx.RollbackAsync(ct);return(false,"ALREADY_PROCESSED","预约状态已变化，请刷新后重试。");}
  await db.Schedules.Where(x=>x.Id==a.ScheduleId&&x.BookedCount>0).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.BookedCount,x=>x.BookedCount-1),ct);
  await tx.CommitAsync(ct);return(true,"OK","预约已取消。");
 }
 private static AppointmentListItem ToItem(AppointmentEntity a,ScheduleEntity s)=>new(a.Id,a.AppointmentNo,a.PatientId,s.Doctor!.Department!.Name,s.Doctor.Name,s.VisitDate.ToString("yyyy-MM-dd"),s.StartTime.ToString("HH:mm"),s.Doctor.Department.Location??"",s.Fee,a.Status,a.CreatedAtUtc);
}
