using System.ComponentModel.DataAnnotations;

namespace MyModelDBFirst.Models
{
    
    public class Department
    {
        [Key]
        public string DeptID { get; set; }= null!;
        public string DeptName { get; set; } = null!;


        public List<tStudent>? tStudents { get; set; }

    }
}
