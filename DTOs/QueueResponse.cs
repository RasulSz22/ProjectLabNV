using ProjectLabNV.Enums;

namespace ProjectLabNV.DTOs
{
    public class QueueResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public QueueStatus Status { get; set; }

        public int? Position { get; set; }
    }
}
