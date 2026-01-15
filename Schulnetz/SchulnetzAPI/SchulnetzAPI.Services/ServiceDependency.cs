using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchulnetzAPI.DataAccess;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services;

/// <summary>
/// public: Registriert alle Services (Business Layer) und bindet den DataAccess-Layer ein.
/// Wird in WebAPI Program.cs über AddServiceLayer(...) aufgerufen.
/// </summary>
public static class ServiceDependency
{
    /// <summary>
    /// public: Dependency Injection für die komplette Service-Schicht.
    /// - Registriert zuerst den DataAccess-Layer (DBContext + Repositories)
    /// - Registriert danach alle Business-Services (CRUD + Prozesslogik)
    /// </summary>
    public static void AddServiceLayer(this IServiceCollection services, IConfiguration config)
    {
        // =========================
        // DataAccess-Layer (DBContext + Repositories)
        // =========================
        services.AddDataAccessLayer(config);

        // =========================
        // CRUD Services (bestehend)
        // =========================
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

        // =========================
        //  NEU: Auth / Security Services
        // =========================

        /// <summary>
        /// public: Service zum Erstellen von JWT Tokens (sub/email/role).
        /// AuthService nutzt diesen Service bei erfolgreichem Login.
        /// </summary>
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        /// <summary>
        /// public: Auth Service für:
        /// - Login (VerifyCredentials)
        /// - Teacher Registrierung (RegisterTeacher)
        /// - Invite-Code Erstellung (CreateTeacherInvite)
        /// </summary>
        services.AddScoped<IAuthService, AuthService>();
    }
}
