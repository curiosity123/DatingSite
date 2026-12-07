using System;

namespace DatingSite_API.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Guid FamilyId { get; set; }
        public string TokenHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string ReplacedByTokenHash { get; set; }

        public User User { get; set; }
    }
}
