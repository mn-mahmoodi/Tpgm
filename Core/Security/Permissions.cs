namespace Core.Security;

/// <summary>کد مجوزها؛ هم‌کد با SystemClaims در BasicDataSeeder. مجوز جدید = ثابت جدید + seed.</summary>
public static class Permissions
{
    public const int ViewAll = 1001;
    public const int ManageUsers = 1002;
    public const int ManageAssets = 1003;
    public const int ManageWarehouse = 1004;
    public const int ManageMaintenance = 1005;
    public const int ManageHSE = 1006;
    public const int ApproveReports = 1007;
    public const int ManageSystemEnums = 1008;
}
