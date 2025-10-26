using System;
using System.ComponentModel.DataAnnotations;

namespace FirstWebApplication
{
    public enum ObstacleStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public class Obstacle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string ObstacleName { get; set; }

        [Required]
        [Range(0, 200)]
        public double ObstacleHeight { get; set; }

        [Required]
        [MaxLength(1000)]
        public string ObstacleDescription { get; set; }

        public string GeometryGeoJson { get; set; }

        [Required]
        public string PilotUserId { get; set; }

        public string? ReviewerUserId { get; set; }

        public string? ReviewerFeedback { get; set; }

        [Required]
        public ObstacleStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ApprovedAt { get; set; }

        // In case of editing an already approved obstacle, store the parent approved obstacle id here (to be implemented later if needed).
        public int? ParentObstacleId { get; set; }
    }
}
