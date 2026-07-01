namespace PhotoGalleryApp.Services.Hashtags
{
    public static class HashtagParser
    {
        public static List<string> Parse(string? hashtags)
        {
            if (string.IsNullOrWhiteSpace(hashtags))
            {
                return new List<string>();
            }

            return hashtags
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(h => h.Trim())
                .Select(h => h.TrimStart('#'))
                .Select(h => h.ToLower())
                .Where(h => !string.IsNullOrWhiteSpace(h))
                .Distinct()
                .ToList();
        }
    }
}