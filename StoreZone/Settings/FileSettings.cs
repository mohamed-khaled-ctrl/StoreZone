namespace StoreZone.Settings
{
    public static class FileSettings
    {
        public const string ImagesPath = "assets/images/stores/";
        public const string AllowedExtensions = ".jpg,.jpeg,.png";
        public const int MaxFileSizeInMB = 1; // 1 MB
        public const int MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024; // 1 MB
    }
}
