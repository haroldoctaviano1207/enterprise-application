using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Infrastructure.Projections
{
    public sealed class ApplicationSummary
    {
        public Guid Id { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string ApplicationType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime LastModifiedAt { get; set; }
    }
}
