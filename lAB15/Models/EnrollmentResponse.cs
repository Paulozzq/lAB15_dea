namespace lAB15.Models
{
    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }

        public DateTime Date { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public bool Active { get; set; }
    }
}
