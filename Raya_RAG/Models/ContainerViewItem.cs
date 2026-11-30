using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Raya_RAG.Models;


[Table("Containers")]
public class ContainerViewItem
{
    [Key]
    public string ContainerSerial { get; set; } = string.Empty;
    public string? Agent { get; set; }
    public string? ShippingLine { get; set; }
    public string? ContainerStatus { get; set; }
    public string? Location { get; set; }
    public bool InStock { get; set; }
    public DateTime? ConfirmationDate { get; set; }
}
