using Microsoft.AspNetCore.Mvc;
using TurnuvaOtomasyon.Services;

namespace TurnuvaOtomasyon.ViewComponents;

public class IdealKadroViewComponent : ViewComponent
{
    private readonly AiAnalizService _aiService;

    public IdealKadroViewComponent(AiAnalizService aiService)
    {
        _aiService = aiService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var kadro = await _aiService.IdealKadroOlusturAsync();
        return View(kadro);
    }
}
