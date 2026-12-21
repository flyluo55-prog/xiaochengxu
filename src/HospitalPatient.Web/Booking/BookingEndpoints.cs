using HospitalPatient.Application.Booking;
using HospitalPatient.Infrastructure.Booking;
namespace HospitalPatient.Web.Booking;
public static class BookingEndpoints {
 public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder endpoints){
  var g=endpoints.MapGroup("/api/v1/booking").WithTags("预约挂号");
  g.MapGet("/departments",async(BookingService s,CancellationToken ct)=>Results.Ok(new{success=true,data=await s.GetDepartmentsAsync(ct)}));
  g.MapGet("/doctors",async(string? departmentId,BookingService s,CancellationToken ct)=>Results.Ok(new{success=true,data=await s.GetDoctorsAsync(departmentId,ct)}));
  g.MapGet("/schedules",async(string doctorId,DateOnly? date,BookingService s,CancellationToken ct)=>Results.Ok(new{success=true,data=await s.GetSchedulesAsync(doctorId,date,ct)}));
  g.MapPost("/appointments",async(CreateAppointmentRequest r,BookingService s,CancellationToken ct)=>{var x=await s.CreateAsync(r,ct);return x.Success?Results.Created($"/api/v1/booking/appointments/{x.Data!.Id}",new{success=true,code=x.Code,message=x.Message,data=x.Data}):Results.Conflict(new{success=false,code=x.Code,message=x.Message});});
  g.MapGet("/appointments",async(string patientId,BookingService s,CancellationToken ct)=>string.IsNullOrWhiteSpace(patientId)?Results.BadRequest(new{success=false,code="VALIDATION_ERROR",message="patientId 不能为空。"}):Results.Ok(new{success=true,data=await s.GetAppointmentsAsync(patientId,ct)}));
  g.MapDelete("/appointments/{id}",async(string id,string patientId,BookingService s,CancellationToken ct)=>{var x=await s.CancelAsync(id,patientId,ct);return x.Success?Results.Ok(new{success=true,code=x.Code,message=x.Message}):Results.Conflict(new{success=false,code=x.Code,message=x.Message});});
  return endpoints;
 }
}
