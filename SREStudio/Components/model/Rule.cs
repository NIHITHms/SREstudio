using System.ComponentModel.DataAnnotations;

namespace SREStudio.Components.model
{
    public class Rule
    {

        [Key]
        public int WorkflowGeneratorRuleId { get; set; }

        public string? GenevaMonitoringAccount { get; set; }
        public string? MonitorOwningTeam { get; set; }

        public string? MonitorId { get; set; }
        public string? EnrichmentKustoFunction { get; set; }
        public string? AutoRouteKustoFunction { get; set; }
        public string? OwnerAlias { get; set; }
        public bool Cplatautoroutingenabled { get; set; } = true;
        public bool ShieldEnabled { get; set; } = false;
        public bool AutoTriage { get; set; } = true;
        public bool AIinsightsEnabled { get; set; } = true;
        public bool isActive { get; set; } = true;
        public DateTime IngestionTime { get; set; } = DateTime.UtcNow;
    }
}
