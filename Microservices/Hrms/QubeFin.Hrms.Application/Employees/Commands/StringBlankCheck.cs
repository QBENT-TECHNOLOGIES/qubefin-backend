namespace QubeFin.Hrms.Application.Employees.Commands;

public static class StringBlankCheck
{
    public static string? NullIfBlank(this string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}