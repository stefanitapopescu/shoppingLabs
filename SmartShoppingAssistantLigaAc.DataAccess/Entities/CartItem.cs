using System;
using System.Collections.Generic;
using System.Text;

namespace SmartShoppingAssistantLigaAc.DataAccess.Entities;

public class CartItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
}
