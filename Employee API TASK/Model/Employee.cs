using System.ComponentModel.DataAnnotations;

namespace Employee_API_TASK.Model
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Department { get; set; }

        public string? Position { get; set; }

    }
}
