using System.ComponentModel.DataAnnotations;

namespace beven.wedding.functions.Domain.Definitions;

public enum WeddingEvent
{
    Unknown = 0,

    [Display(Name = "Engagement Party")]
    EngagementParty,
    Wedding
}