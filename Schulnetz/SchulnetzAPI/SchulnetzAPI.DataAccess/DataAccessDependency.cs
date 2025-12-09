using SchulnetzAPI.DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SchulnetzAPI.DataAccess.Repository.Abstract;

namespace SchulnetzAPI.DataAccess;

public static class DataAccessDependency
{
    /// <summary>
    /// The Dependency Injection for the data access layer.
    /// </summary>
    public static void AddDataAccessLayer(this IServiceCollection services, IConfiguration config)
    {
        string connectionString = config.GetConnectionString("DefaultConnection"); //Conflicting with other option (store connectionstring depends on setting this here does not)

        services.AddDbContext<DBContext>(options =>
            options.UseMySql(connectionString,
                             ServerVersion.AutoDetect(connectionString)));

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
        services.AddScoped<IAverageAdjustRequestRepository, AverageAdjustRequestRepository>();
        services.AddScoped<IGradeAdjustRequestRepository, GradeAdjustRequestRepository>();
    }
}
