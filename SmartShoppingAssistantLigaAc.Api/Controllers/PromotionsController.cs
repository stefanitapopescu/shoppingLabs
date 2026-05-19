using Microsoft.AspNetCore.Mvc;
using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;

namespace SmartShoppingAssistantLigaAc.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PromotionsController(IPromotionService promotionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PromotionGetDTO>>> GetAll([FromQuery] bool activeOnly = false)
    {
        try
        {
            var promotions = await promotionService.GetAllAsync(activeOnly);
            return Ok(promotions);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PromotionGetDTO>> GetById(int id)
    {
        try
        {
            var promotion = await promotionService.GetByIdAsync(id);
            return Ok(promotion);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<PromotionGetDTO>> Create(PromotionCreateDTO promotion)
    {
        try
        {
            var createdPromotion = await promotionService.CreateAsync(promotion);
            return CreatedAtAction(nameof(GetById), new { id = createdPromotion.Id }, createdPromotion);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PromotionGetDTO>> Update(int id, PromotionUpdateDTO promotion)
    {
        try
        {
            var updatedPromotion = await promotionService.UpdateAsync(id, promotion);
            return Ok(updatedPromotion);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await promotionService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}
