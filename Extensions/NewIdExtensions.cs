namespace IvyDemo.Extensions
{
    public static class NewIdExtensions
    {
        /// <summary>
        /// Generate a batch of NewIds for bulk operations
        /// </summary>
        public static List<Guid> GenerateBatch(int count)
        {
            var ids = new List<Guid>();
            for (int i = 0; i < count; i++)
            {
                //ids.Add(NewId.NextGuid());
            }
            return ids;
        }

        /// <summary>
        /// Convert NewId to different string formats
        /// </summary>
        public static Dictionary<string, string> GetFormattedId(Guid id)
        {
            return new Dictionary<string, string>
            {
                ["Default"] = id.ToString(),
                ["No Hyphens"] = id.ToString("N"),
                ["Uppercase"] = id.ToString().ToUpper(),
                ["Braces"] = id.ToString("B"),
                ["Parentheses"] = id.ToString("P")
            };
        }
    }
}
