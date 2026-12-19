
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using EmployeeManagementAPI.Controllers;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Tests.Helpers;

using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace EmployeeManagementAPI.Tests
{
    public class EmployeesControllerTests
    {
        // 1. Create Employee
        [Fact]
        public async Task CreateEmployee_ShouldReturnCreatedEmployee()
        {
            using var factory = new TestDbContextFactory();
            using var context = factory.CreateContext();

            var controller = new EmployeesController(context);

            var employee = new Employee
            {
                FirstName = "John",
                LastName = "David",
                Email = "john@example.com",
                Department = "IT",
                Salary = 50000,
                JoiningDate = new DateTime(2026, 1, 1)
            };

            var result = await controller.CreateEmployee(employee);

            var createdResult = Assert.IsType<CreatedAtActionResult>(
                result.Result
            );

            var returnedEmployee = Assert.IsType<Employee>(
                createdResult.Value
            );

            Assert.Equal(1, returnedEmployee.EmployeeId);
            Assert.Equal("John", returnedEmployee.FirstName);
            Assert.Equal("john@example.com", returnedEmployee.Email);

            Assert.Single(context.Employees);
        }

        // 2. Get All Employees
        [Fact]
        public async Task GetEmployees_ShouldReturnAllEmployees()
        {
            using var factory = new TestDbContextFactory();
            using var context = factory.CreateContext();

            context.Employees.AddRange(
                new Employee
                {
                    FirstName = "John",
                    LastName = "David",
                    Email = "john@example.com",
                    Department = "IT",
                    Salary = 50000,
                    JoiningDate = new DateTime(2026, 1, 1)
                },
                new Employee
                {
                    FirstName = "Peter",
                    LastName = "Smith",
                    Email = "peter@example.com",
                    Department = "HR",
                    Salary = 40000,
                    JoiningDate = new DateTime(2026, 2, 1)
                }
            );

            await context.SaveChangesAsync();

            var controller = new EmployeesController(context);

            var result = await controller.GetEmployees();

            var okResult = Assert.IsType<OkObjectResult>(
                result.Result
            );

            var employees = Assert.IsAssignableFrom<IEnumerable<Employee>>(
                okResult.Value
            );

            Assert.Equal(2, employees.Count());
        }

        // 3. Get Employee By ID
        [Fact]
        public async Task GetEmployee_WhenEmployeeExists_ShouldReturnEmployee()
        {
            using var factory = new TestDbContextFactory();
            using var context = factory.CreateContext();

            var employee = new Employee
            {
                FirstName = "David",
                LastName = "John",
                Email = "david@example.com",
                Department = "IT",
                Salary = 45000,
                JoiningDate = new DateTime(2026, 1, 1)
            };

            context.Employees.Add(employee);
            await context.SaveChangesAsync();

            var controller = new EmployeesController(context);

            var result = await controller.GetEmployee(employee.EmployeeId);

            var okResult = Assert.IsType<OkObjectResult>(
                result.Result
            );

            var returnedEmployee = Assert.IsType<Employee>(
                okResult.Value
            );

            Assert.Equal(employee.EmployeeId, returnedEmployee.EmployeeId);
            Assert.Equal("David", returnedEmployee.FirstName);
            Assert.Equal("david@example.com", returnedEmployee.Email);
        }

        // 4. Get Employee By ID - Not Found
        [Fact]
        public async Task GetEmployee_WhenEmployeeDoesNotExist_ShouldReturnNotFound()
        {
            using var factory = new TestDbContextFactory();
            using var context = factory.CreateContext();

            var controller = new EmployeesController(context);

            var result = await controller.GetEmployee(999);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        // 5. Update Employee
        [Fact]
        public async Task UpdateEmployee_WhenEmployeeExists_ShouldReturnNoContent()
        {
            using var factory = new TestDbContextFactory();
            using var context = factory.CreateContext();

            var employee = new Employee
            {
                FirstName = "John",
                LastName = "David",
                Email = "john@example.com",
                Department = "IT",
                Salary = 50000,
                JoiningDate = new DateTime(2026, 1, 1)
            };

            context.Employees.Add(employee);
            await context.SaveChangesAsync();

            var updatedEmployee = new Employee
            {
                EmployeeId = employee.EmployeeId,
                FirstName = "John Updated",
                LastName = "David",
                Email = "john.updated@example.com",
                Department = "HR",
                Salary = 60000,
                JoiningDate = new DateTime(2026, 1, 1)
            };

            var controller = new EmployeesController(context);

            var result = await controller.UpdateEmployee(
                employee.EmployeeId,
                updatedEmployee
            );

            Assert.IsType<NoContentResult>(result);

            var employeeFromDatabase = await context.Employees.FindAsync(
                employee.EmployeeId
            );

            Assert.NotNull(employeeFromDatabase);
            Assert.Equal("John Updated", employeeFromDatabase.FirstName);
            Assert.Equal("john.updated@example.com", employeeFromDatabase.Email);
            Assert.Equal("HR", employeeFromDatabase.Department);
            Assert.Equal(60000, employeeFromDatabase.Salary);
        }

        // 6. Delete Employee
        [Fact]
        public async Task DeleteEmployee_WhenEmployeeExists_ShouldReturnNoContent()
        {
            using var factory = new TestDbContextFactory();
            using var context = factory.CreateContext();

            var employee = new Employee
            {
                FirstName = "Peter",
                LastName = "Smith",
                Email = "peter@example.com",
                Department = "Finance",
                Salary = 40000,
                JoiningDate = new DateTime(2026, 1, 1)
            };

            context.Employees.Add(employee);
            await context.SaveChangesAsync();

            var controller = new EmployeesController(context);

            var result = await controller.DeleteEmployee(
                employee.EmployeeId
            );

            Assert.IsType<NoContentResult>(result);

            Assert.Empty(context.Employees);
        }

        // 7. Delete Employee - Not Found
        [Fact]
        public async Task DeleteEmployee_WhenEmployeeDoesNotExist_ShouldReturnNotFound()
        {
            using var factory = new TestDbContextFactory();
            using var context = factory.CreateContext();

            var controller = new EmployeesController(context);

            var result = await controller.DeleteEmployee(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
