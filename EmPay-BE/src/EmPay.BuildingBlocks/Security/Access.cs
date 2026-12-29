using System.Security.Claims;

namespace EmPay.BuildingBlocks.Security;

public static class Roles
{
    public const string Hr = "HR";
    public const string Employee = "Employee";
}

public static class Policies
{
    public const string HrOnly = "HrOnly";
}

public static class EmPayClaims
{
    public const string EmployeeId = "employee_id";
}

public static class ClaimsPrincipalExtensions
{
    public static bool CanViewEmployee(this ClaimsPrincipal user, Guid employeeId) =>
        user.IsInRole(Roles.Hr) || user.FindFirstValue(EmPayClaims.EmployeeId) == employeeId.ToString();
}
