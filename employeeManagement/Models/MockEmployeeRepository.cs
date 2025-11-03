namespace employeeManagement.Models
{
    public class MockEmployeeRepository : IEmployeeRepository
    {

        private List<Employee> _employeeList;
        public MockEmployeeRepository()
        {
            _employeeList = new List<Employee>()
            {
                new Employee() { Id = 1, Name = "Hanzala", Department = "CEO", Email = "hanzala.connect@gmail.com"},
                new Employee() { Id = 2, Name = "Hanzala", Department = "CEO", Email = "hanzala.connect@gmail.com"},
                new Employee() { Id = 3, Name = "Hanzala", Department = "CEO", Email = "hanzala.connect@gmail.com" },
            };
        }
        public Employee GetEmployee(int Id)
        {
            return _employeeList.FirstOrDefault(e => e.Id == Id);
        }
    }
}
