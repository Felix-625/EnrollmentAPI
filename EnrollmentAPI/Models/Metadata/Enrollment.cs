namespace EnrollmentAPI.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int SubjectId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; }// e.g., "Enrolled", "Completed", "Dropped"

        public Student Student { get; set; }
        public Subject Subject { get; set; }
        public Course Course { get; set; }  
    }
}
