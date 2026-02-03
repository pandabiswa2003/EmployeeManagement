namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }   // Primary Key
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
    }
}