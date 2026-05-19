using Microsoft.AspNetCore.Mvc;
using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Models;
using SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;

namespace SmartShoppingAssistantLigaAc.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartController(ICartService cartService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CartGetDTO>> GetCurrentCart()
    {
        try
        {
            var cart = await cartService.GetCurrentCartAsync();
            return Ok(cart);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartGetDTO>> AddItem(CartItemCreateDTO cartItem)
    {
        try
        {
            var cart = await cartService.AddItemAsync(cartItem);
            return Ok(cart);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("items/{itemId}")]
    public async Task<ActionResult<CartGetDTO>> UpdateItem(int itemId, CartItemUpdateDTO cartItem)
    {
        try
        {
            var cart = await cartService.UpdateItemAsync(itemId, cartItem);
            return Ok(cart);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("items/{itemId}")]
    public async Task<ActionResult<CartGetDTO>> DeleteItem(int itemId)
    {
        try
        {
            var cart = await cartService.DeleteItemAsync(itemId);
            return Ok(cart);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        try
        {
            await cartService.ClearCartAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("analyze")]
    public async Task<AnalysisResponse> AnalyzeCart()
    {
        try
        {
            var result = await cartService.AnalyzeCartAsync();
            return result;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error analyzing cart: {ex.Message}", ex);
        }
    }   
}
