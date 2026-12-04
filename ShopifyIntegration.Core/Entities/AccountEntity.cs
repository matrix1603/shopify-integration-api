using System.ComponentModel.DataAnnotations.Schema;

namespace ShopifyIntegration.Core;

[Table("accountentity")]
public class AccountEntity
{
    [Column("id")]
    public int ID { get; set; }
    
    [Column("tenantid")]
    public string TenantID { get; set; }
    
    [Column("locationid")]
    public string LocationID { get; set; }
    // add here other fields required

    // used for example payment events (quickbooks, pos systems)
    [Column("eventcreatdateutc")]
    public DateTime? EventCreatDateUtc { get; set; }

    // used for events that have a start and end datetime
    [Column("eventstartdateutc")]
    public DateTime? EventStartDateUtc { get; set; }

    [Column("eventenddateutc")]
    public DateTime? EventEndDateUtc { get; set; }

    [Column("authcode")]
    public string? AuthCode { get; set; }

    [Column("subdomain")]
    public string? SubDomain { get; set; }

    [Column("refreshtoken")]
    public string? RefreshToken { get; set; }

    [Column("tokenexpiredate")]
    public string? TokenExpireDate { get; set; }

    [Column("webhookuri")]
    public string? WebHookUri { get; set; }
}