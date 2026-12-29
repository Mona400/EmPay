using EmPay.Employees.Domain;

namespace EmPay.Employees.Infrastructure;

public static class EmployeeSeed
{
    /// <summary>The demo "Employee" account is linked to this record.</summary>
    public static readonly Guid DemoEmployeeId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static IReadOnlyList<Employee> Build(DateOnly today)
    {
        var samples = new (Guid Id, EmployeeData Data)[]
        {
            (Guid.Parse("11111111-1111-1111-1111-111111111111"),
                new("Sara Ahmed", "sara.ahmed@empay.local", "HR Manager", "Human Resources", new(2021, 3, 15), 25000m, 3000m)),
            (DemoEmployeeId,
                new("Omar Hassan", "omar.hassan@empay.local", "Software Engineer", "Engineering", new(2023, 1, 2), 18000m, 1500m, OtherDeductions: 250m)),
            (Guid.Parse("33333333-3333-3333-3333-333333333333"),
                new("Lina Youssef", "lina.youssef@empay.local", "Accountant", "Finance", new(2020, 5, 10), 9000m, 0m, EmployeeStatus.Inactive)),
            (Guid.Parse("44444444-4444-4444-4444-444444444444"),
                new("Karim Adel", "karim.adel@empay.local", "Engineering Lead", "Engineering", new(2020, 9, 1), 32000m, 4000m, OtherDeductions: 500m)),
            (Guid.Parse("55555555-5555-5555-5555-555555555555"),
                new("Nour Samir", "nour.samir@empay.local", "Finance Manager", "Finance", new(2021, 11, 7), 24000m, 2500m)),
            (Guid.Parse("66666666-6666-6666-6666-666666666666"),
                new("Youssef Tarek", "youssef.tarek@empay.local", "Sales Executive", "Sales", new(2024, 2, 18), 11000m, 2000m, OtherDeductions: 300m)),
            (Guid.Parse("77777777-7777-7777-7777-777777777777"),
                new("Mariam Khaled", "mariam.khaled@empay.local", "QA Engineer", "Engineering", new(2024, 8, 4), 14000m, 1000m)),
            (Guid.Parse("88888888-8888-8888-8888-888888888888"),
                new("Hana Mostafa", "hana.mostafa@empay.local", "Recruiter", "Human Resources", new(2025, 4, 13), 5000m, 0m)),
            (Guid.Parse("99999999-9999-9999-9999-999999999999"),
                new("Ali Fathy", "ali.fathy@empay.local", "Sales Manager", "Sales", new(2022, 6, 19), 21000m, 3500m)),
            (Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                new("Dina Magdy", "dina.magdy@empay.local", "Support Specialist", "Operations", new(2025, 10, 1), 7500m, 750m))
        };

        return samples
            .Select(sample => Employee.Create(sample.Id, sample.Data, today).Value)
            .ToList();
    }
}
