namespace MyRoadToMaster.Shared.Constants;

public static class AppConstants
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;
    public const int MasterVoteThreshold = 10;
    public const long MaxImageSizeBytes = 5 * 1024 * 1024; // 5 MB
    public static readonly string[] AllowedImageTypes = ["image/jpeg", "image/png", "image/gif", "image/webp"];

    public static class Roles
    {
        public const string Novice = "Novice";
        public const string Junior = "Junior";
        public const string Mid = "Mid-Level";
        public const string Senior = "Senior";
        public const string Master = "Master";
    }

    public static class RoleIcons
    {
        public const string Novice = "🐚";
        public const string Junior = "🐟";
        public const string Mid = "🐬";
        public const string Senior = "🦈";
        public const string Master = "🐋";
    }
}
