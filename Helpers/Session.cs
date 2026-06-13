namespace Бухгалтерия.Helpers
{
    public static class Session
    {
        public static int UserId { get; set; }
        public static string Login { get; set; }
        public static string Role { get; set; }

        public static void Clear()
        {
            UserId = 0;
            Login = null;
            Role = null;
        }
    }
}
