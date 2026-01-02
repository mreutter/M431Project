using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchulnetzAPI.DataAccess.Repository;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess;

/// <summary>
/// public: Zentrale Dependency-Injection-Konfiguration
/// für den gesamten DataAccess-Layer (Repositories + DBContext).
/// </summary>
public static class DataAccessDependency
{
    /// <summary>
    /// public: Registriert DBContext und alle Repositories
    /// für Dependency Injection.
    /// </summary>
    public static void AddDataAccessLayer(this IServiceCollection services, IConfiguration config)
    {
        // =========================
        // Datenbank / DBContext
        // =========================

        string connectionString =
            config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<DBContext>(options =>
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            )
        );

        // =========================
        // Stammdaten-Repositories
        // =========================

        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IVicePrincipalRepository, VicePrincipalRepository>();
        services.AddScoped<ISchoolClassRepository, SchoolClassRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ISpecialisationRepository, SpecialisationRepository>();
        services.AddScoped<ITeacherRepository, TeacherRepository>();
        services.AddScoped<ISubjectRepository, SubjectRepository>();
        services.AddScoped<ISubjectExecutionRepository, SubjectExecutionRepository>();
        services.AddScoped<IExamRepository, ExamRepository>();
        services.AddScoped<ISubjectAttendanceRepository, SubjectAttendanceRepository>();
        services.AddScoped<IGradeRepository, GradeRepository>();
        services.AddScoped<IStatusRepository, StatusRepository>();

        // =========================
        // Adjust-Request Repositories
        // =========================

        services.AddScoped<IAverageAdjustRequestRepository, AverageAdjustRequestRepository>();
        services.AddScoped<IGradeAdjustRequestRepository, GradeAdjustRequestRepository>();

        // =========================
        // NEU: Auth / Security Repositories
        // =========================

        /// <summary>
        /// UserAccountRepository:
        /// - Login
        /// - Passwort-Hash
        /// - Rollen (Teacher / VicePrincipal)
        /// </summary>
        services.AddScoped<IUserAccountRepository, UserAccountRepository>();

        /// <summary>
        /// TeacherInviteRepository:
        /// - Invite-Code für sichere Registrierung
        /// - verhindert Fake-Lehrer-Accounts
        /// </summary>
        services.AddScoped<ITeacherInviteRepository, TeacherInviteRepository>();

        /// <summary>
        /// AuthRepository (falls noch genutzt, z.B. Legacy / Hilfsmethoden).
        /// Kann später entfernt werden, wenn AuthService alles übernimmt.
        /// </summary>
        services.AddScoped<IAuthRepository, AuthRepository>();
    }
}
