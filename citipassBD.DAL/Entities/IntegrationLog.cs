using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("IntegrationLogs", Schema = "Integration")]
    public class IntegrationLog
    {
        [Key]
        public long Id { get; set; }

        public long? OrganizationId { get; set; }

        [MaxLength(100)]
        public string? CorrelationId { get; set; }

        public IntegrationType IntegrationType { get; set; }

        [MaxLength(1000)]
        public string? Endpoint { get; set; }

        [MaxLength(10)]
        public string? HttpMethod { get; set; }

        public DateTime RequestTimestamp { get; set; }

        public DateTime? ResponseTimestamp { get; set; }

        public int? HttpStatusCode { get; set; }

        public bool IsSuccessful { get; set; }

        [MaxLength(100)]
        public string? ErrorCode { get; set; }

        [MaxLength(2000)]
        public string? ErrorMessage { get; set; }

        public long? DurationMs { get; set; }

        [ForeignKey(nameof(OrganizationId))]
        public Organization? Organization { get; set; }
    }
}

