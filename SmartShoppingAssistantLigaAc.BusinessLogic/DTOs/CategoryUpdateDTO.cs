using System;
using System.Collections.Generic;
using System.Text;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;

public class CategoryUpdateDTO
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
