using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rinha_backend_2025.Repositories.Models;

public class Payment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required string CorrelationId { get; init; }

    [Required]
    [Column(TypeName = "decimal(18, 2)")]
    public required decimal Amount { get; init; }

    [Required]
    public required DateTime RequestedAt { get; init; }

    [Required]
    public required ProcessorType ProcessorType { get; init; }
}
