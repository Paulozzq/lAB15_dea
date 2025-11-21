namespace lAB15.Models
{
    public class StudentResponse
    {
        public int StudentId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }

        public int GradeId { get; set; }

        public bool Active { get; set; }
    }
}
