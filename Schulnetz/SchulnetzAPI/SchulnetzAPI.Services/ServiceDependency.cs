using SchulnetzAPI.DataAccess;
using SchulnetzAPI.Services.Service;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services;

public static class ServiceDependency
{
    /// <summary>
    /// The Depencdency Injection for the Service layer.
    /// </summary>
    public static void AddServiceLayer(this IServiceCollection services, IConfiguration config)
    {
        services.AddDataAccessLayer(config);

    services.AddScoped<IDepartmentService, DepartmentService>();
    services.AddScoped<IVicePrincipalService, VicePrincipalService>();
    services.AddScoped<ISchoolClassService, SchoolClassService>();
    services.AddScoped<IStudentService, StudentService>();
    services.AddScoped<ISpecialisationService, SpecialisationService>();
    services.AddScoped<ITeacherService, TeacherService>();
    services.AddScoped<ISubjectService, SubjectService>();
    services.AddScoped<ISubjectExecutionService, SubjectExecutionService>();
    services.AddScoped<IExamService, ExamService>();
    services.AddScoped<ISubjectAttendanceService, SubjectAttendanceService>();
    services.AddScoped<IGradeService, GradeService>();
    services.AddScoped<IStatusService, StatusService>();
    services.AddScoped<IAverageAdjustRequestService, AverageAdjustRequestService>();
    services.AddScoped<IGradeAdjustRequestService, GradeAdjustRequestService>();

    }
}
