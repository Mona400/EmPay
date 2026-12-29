using EmPay.Employees.Domain;

namespace EmPay.Employees.Infrastructure;

public static class EmployeeSeed
{
    public static IReadOnlyList<Employee> Build(DateOnly today)
    {
        var samples = new (Guid Id, EmployeeData Data)[]
        {
            (Guid.Parse("11111111-1111-1111-1111-111111111111"),
                new EmployeeData("Sara Ahmed", "sara.ahmed@empay.local", "HR Manager", "Human Resources",
                    new DateOnly(2021, 3, 15), 25000m, 3000m)),
            (Guid.Parse("22222222-2222-2222-2222-222222222222"),
                new EmployeeData("Omar Hassan", "omar.hassan@empay.local", "Software Engineer", "Engineering",
                    new DateOnly(2023, 1, 2), 18000m, 1500m)),
            (Guid.Parse("33333333-3333-3333-3333-333333333333"),
                new EmployeeData("Lina Youssef", "lina.youssef@empay.local", "Accountant", "Finance",
                    new DateOnly(2020, 5, 10), 9000m, 0m, EmployeeStatus.Inactive))
        };

        return samples
            .Select(sample => Employee.Create(sample.Id, sample.Data, today).Value)
            .ToList();
    }
}
