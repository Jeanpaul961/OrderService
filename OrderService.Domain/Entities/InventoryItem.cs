using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Entities;

    public class InventoryItem
    { 
    public long Id { get; set; }

    public string Sku { get; set; } = default!;
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public string CreatedBy { get; set; } = default!;

    public DateTime CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;


}

