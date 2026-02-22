namespace EnrollmentAPI.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
        public Course Course { get; set; }
        public int CourseId { get; set; }
    }
}
