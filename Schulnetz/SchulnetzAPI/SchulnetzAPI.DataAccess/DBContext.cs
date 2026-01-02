using Microsoft.EntityFrameworkCore;
using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess;

/// <summary>
/// public: Zentrale EF Core Datenbank-Verbindung.
/// Enthält alle DbSets (= Tabellen) für das Schulnetz-Projekt.
/// </summary>
public class DBContext : DbContext
{
    /// <summary>
    /// public: Konstruktor wird durch Dependency Injection aufgerufen.
    /// DbContextOptions enthält ConnectionString und Provider-Konfiguration (MySQL).
    /// </summary>
    public DBContext(DbContextOptions<DBContext> options) : base(options)
    {
    }

    // =========================
    // Bestehende Tabellen
    // =========================
    public DbSet<Department> Departments { get; set; } = null!;
    public DbSet<VicePrincipal> VicePrincipals { get; set; } = null!;
    public DbSet<SchoolClass> SchoolClasses { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Specialisation> Specialisations { get; set; } = null!;
    public DbSet<Teacher> Teachers { get; set; } = null!;
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<SubjectExecution> SubjectExecutions { get; set; } = null!;
    public DbSet<Exam> Exams { get; set; } = null!;
    public DbSet<SubjectAttendance> SubjectAttendances { get; set; } = null!;
    public DbSet<Grade> Grades { get; set; } = null!;
    public DbSet<Status> Statuses { get; set; } = null!;
    public DbSet<AverageAdjustRequest> AverageAdjustRequests { get; set; } = null!;
    public DbSet<GradeAdjustRequest> GradeAdjustRequests { get; set; } = null!;


    // =========================
    //  NEU: Auth Tabellen
    // =========================

    /// <summary>
    /// public: Login-Tabelle für Authentifizierung.
    /// Enthält Email, PasswordHash, Role, TeacherId/VicePrincipalId.
    /// </summary>
    public DbSet<UserAccount> UserAccounts { get; set; } = null!;

    /// <summary>
    /// public: Invite-Codes für sichere Teacher-Registrierung.
    /// Enthält Email, CodeHash, ExpiresAt, UsedAt.
    /// </summary>
    public DbSet<TeacherInvite> TeacherInvites { get; set; } = null!;

    /// <summary>
    /// protected: Modellkonfiguration (Tabellennamen, Indizes, Constraints).
    /// Besonders wichtig bei MySQL (Case-Sensitivity, Naming).
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // (Optional) Tabellen-Mapping
        // =========================
        
        modelBuilder.Entity<Department>().ToTable("department");
        modelBuilder.Entity<VicePrincipal>().ToTable("viceprincipal");
        modelBuilder.Entity<SchoolClass>().ToTable("class");
        modelBuilder.Entity<Student>().ToTable("student");
        modelBuilder.Entity<Specialisation>().ToTable("specialisation");
        modelBuilder.Entity<Teacher>().ToTable("teacher");
        modelBuilder.Entity<Subject>().ToTable("subject");
        modelBuilder.Entity<SubjectExecution>().ToTable("subjectexecution");
        modelBuilder.Entity<Exam>().ToTable("exam");
        modelBuilder.Entity<SubjectAttendance>().ToTable("subjectattendance");
        modelBuilder.Entity<Grade>().ToTable("grade");
        modelBuilder.Entity<Status>().ToTable("status");
        modelBuilder.Entity<AverageAdjustRequest>().ToTable("averageadjustrequest");
        modelBuilder.Entity<GradeAdjustRequest>().ToTable("gradeadjustrequest");

        // =========================
        // NEU: Auth Tabellen-Mapping
        // =========================
        modelBuilder.Entity<UserAccount>().ToTable("useraccount");
        modelBuilder.Entity<TeacherInvite>().ToTable("teacher_invite");

        // =========================
        // NEU: Constraints/Indizes
        // =========================

        // UserAccount.Email UNIQUE
        modelBuilder.Entity<UserAccount>()
            .HasIndex(x => x.Email)
            .IsUnique();

        // TeacherInvite.Email UNIQUE
        modelBuilder.Entity<TeacherInvite>()
            .HasIndex(x => x.Email)
            .IsUnique();
    }
}
