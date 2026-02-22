namespace TravelManagementApp.Constants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Customer = "Customer";
    }

    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";
        public const string CustomerOrAdmin = "CustomerOrAdmin";
    }

    public static class AdminCredentials
    {
        public const string AdminEmail = "admin@system.com";
    }
}
