namespace AgroManagerERP.Helpers
{
    /// <summary>
    /// Користувач, який увійшов у програму.
    /// </summary>
    public static class CurrentUser
    {
        public const string Administrator = "Адміністратор";
        public const string Agronomist = "Агроном";

        public static int AccountId { get; private set; }
        public static string DisplayName { get; private set; }
        public static string Role { get; private set; }

        public static bool IsAdministrator
        {
            get { return Role == Administrator; }
        }

        public static void SignIn(int accountId, string displayName, string role)
        {
            AccountId = accountId;
            DisplayName = displayName;
            Role = role;
        }

        public static void SignOut()
        {
            AccountId = 0;
            DisplayName = "";
            Role = "";
        }
    }
}
