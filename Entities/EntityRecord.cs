namespace IvyDemo.Entities
{
    public class EntityRecord
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public Guid Sequential { get; set; }
    }
}
