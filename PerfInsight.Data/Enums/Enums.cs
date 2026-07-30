namespace PerfInsight.Data.Enums;

public enum UserRole
{
    Employee = 0,
    Admin = 1,
    Organization = 2,
    Department = 3,
    Developer = 4
}

public static class StatusConstants
{
    public const int Pending = 2;
    public const int Active = 3;
    public const int Cancelled = 4;
    public const int Completed = 5;
}

public enum LogActionType
{
    Insert,
    Update,
    Delete
}
