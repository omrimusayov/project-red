using System.ComponentModel.DataAnnotations;

namespace Project_RED.Models
{
    public enum SubmissionStatus
    {
        Pending,
        Submitted,
        Graded
    }

    public class Assignment
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Range(0, 100)]
        [Display(Name = "Score")]
        public int Score { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; }

        [Display(Name = "Status")]
        public SubmissionStatus Status { get; set; }

        [Display(Name = "Student")]
        public int StudentId { get; set; }

        public Student? Student { get; set; }
    }
}