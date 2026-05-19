using System;
using System.Collections.Generic;
using System.Text;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;

public  class CategoryGetDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
