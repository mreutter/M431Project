using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess;

public class DBContext : DbContext
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="    ">    </param>
    /// <returns>     </returns>
    public DBContext(DbContextOptions<DBContext> options) :
        base(options)
    { }
    public DbSet<Department> Departments { get; set; }
    public DbSet<VicePrincipal> VicePrincipals { get; set; }
    public DbSet<Class> Classs { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Specialisation> Specialisations { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<SubjectExecution> SubjectExecutions { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<SubjectAttendance> SubjectAttendances { get; set; }
    public DbSet<Grade> Grades { get; set; }

}
