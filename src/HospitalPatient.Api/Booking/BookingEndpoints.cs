namespace HospitalPatient.Api.Booking;

public static class BookingEndpoints
{
    public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/booking").WithTags("预约挂号");
        group.MapGet("/departments", (BookingService service) =>
            Results.Ok(new { success = true, data = service.GetDepartments() }));
        // Retained for compatibility with old app builds; the new patient flow does not request doctors.
        group.MapGet("/doctors", (string? departmentId, BookingService service) =>
            Results.Ok(new { success = true, data = service.GetDoctors(departmentId) }));
        group.MapGet("/schedules", (string departmentId, DateTime? date, BookingService service) =>
        {
            if (string.IsNullOrWhiteSpace(departmentId))
                return Results.BadRequest(new { success = false, message = "departmentId 不能为空。" });
            return Results.Ok(new { success = true, data = service.GetSchedules(departmentId, date) });
        });
        group.MapPost("/appointments", (CreateAppointmentRequest request, BookingService service) =>
        {
            var result = service.Create(request);
            return result.Success
                ? Results.Created($"/api/v1/booking/appointments/{result.Data!.Id}",
                    new { success = true, code = result.Code, message = result.Message, data = result.Data })
                : Results.Conflict(new { success = false, code = result.Code, message = result.Message });
        });
        group.MapGet("/appointments", (string patientId, BookingService service) =>
            string.IsNullOrWhiteSpace(patientId)
                ? Results.BadRequest(new { success = false, code = "VALIDATION_ERROR", message = "patientId 不能为空。" })
                : Results.Ok(new { success = true, data = service.GetAppointments(patientId) }));
        group.MapDelete("/appointments/{id}", (string id, string patientId, BookingService service) =>
        {
            var result = service.Cancel(id, patientId);
            return result.Success
                ? Results.Ok(new { success = true, code = result.Code, message = result.Message })
                : Results.Conflict(new { success = false, code = result.Code, message = result.Message });
        });
        return app;
    }
}
