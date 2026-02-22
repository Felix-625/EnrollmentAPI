using Microsoft.EntityFrameworkCore;

namespace EnrollmentAPI.Models
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public DbSet<Student> Student { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<Subject> Subject { get; set; }
        public DbSet<Enrollment> Enrollment { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Configure the STUDENT entity
            builder.Entity<Student>()
                .Property(s => s.StudentId).ValueGeneratedOnAdd();

            builder.Entity<Student>().ToTable("Students");

            builder.Entity<Student>()
                .HasOne(s => s.Course)
                .WithMany(p => p.Students) //Course has many Students
                .HasForeignKey(s => s.CourseId);

            // Configure the COURSE entity
            builder.Entity<Course>()
                .Property(c => c.CourseId).ValueGeneratedOnAdd();

            builder.Entity<Course>().ToTable("Courses")
                .Property(c => c.CourseCode)
                .IsRequired();

            builder.Entity<Course>()
                .HasMany(c => c.Subjects)
                .WithOne(s => s.Course)
                .HasForeignKey(s => s.CourseId);

            // Configure the SUBJECT entity
            builder.Entity<Subject>()
                .Property(s => s.SubjectId).ValueGeneratedOnAdd();

            builder.Entity<Subject>().ToTable("Subjects");

            builder.Entity<Subject>()
                .Property(s => s.SubjectName)
                .IsRequired();

            builder.Entity<Subject>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Subjects)
                .HasForeignKey(s => s.CourseId);

            // Configure the ENROLLMENT entity
            builder.Entity<Enrollment>()
                .Property(e => e.EnrollmentId).ValueGeneratedOnAdd();

            builder.Entity<Enrollment>().ToTable("Enrollments");

            builder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);



            builder.Entity<Enrollment>()
                .HasOne(e => e.Subject)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId})
                .IsUnique();
        }


    }
}
