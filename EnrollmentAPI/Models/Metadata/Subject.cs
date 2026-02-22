namespace EnrollmentAPI.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        public string Description { get; set; }
        public int Unit { get; set; }

        public int YearLevel { get; set; }
        public int Semester { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
