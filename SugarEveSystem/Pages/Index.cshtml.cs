using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Models;
using SugarEveSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace SugarEveSystem.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly SugarEveContext _context;

    public List<Cotizacion> AlertasProximas { get; set; } = new();
    public List<Cotizacion> TodasCotizaciones { get; set; } = new();
    public int TotalEventesMes { get; set; }
    public int TotalConfirmadas { get; set; }
    public int TotalPendientes { get; set; }
    public decimal GananciasMes { get; set; }
    public string FraseMotivacional { get; set; } = "";

    private readonly string[] _frases = new[]
    {
        "La excelencia está en los detalles que marcan la diferencia.",
        "Diseñando experiencias que perduran en la memoria.",
        "Cada evento es una oportunidad para crear algo extraordinario.",
        "Pasión por los detalles, compromiso con la perfección.",
        "Transformando visiones en realidades inolvidables.",
        "La creatividad es la inteligencia divirtiéndose.",
        "Enfócate en la calidad y el éxito vendrá por añadidura.",
        "Haciendo de cada celebración un momento único.",
        "Dedicación, estilo y elegancia en cada proyecto.",
        "Tu visión guía nuestro trabajo hacia la excelencia."
    };

    public IndexModel(ILogger<IndexModel> logger, SugarEveContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task OnGetAsync()
    {
        TodasCotizaciones = await _context.Cotizaciones.ToListAsync();
        
        var hoy = DateTime.Today;
        FraseMotivacional = _frases[new Random().Next(_frases.Length)];

        AlertasProximas = TodasCotizaciones
            .Where(c => c.Estado == "Confirmado" && c.EsProximo)
            .OrderBy(c => c.DiasRestantes)
            .ToList();

        TotalEventesMes = TodasCotizaciones
            .Count(c => c.FechaEvento.HasValue && 
                        c.FechaEvento.Value.Year == hoy.Year &&
                        c.FechaEvento.Value.Month == hoy.Month);

        TotalConfirmadas = TodasCotizaciones.Count(c => c.Estado == "Confirmado");
        TotalPendientes = TodasCotizaciones.Count(c => c.Estado == "Pendiente");

        GananciasMes = TodasCotizaciones
            .Where(c => c.Estado == "Confirmado" && 
                        c.FechaEvento.HasValue && 
                        c.FechaEvento.Value.Year == hoy.Year &&
                        c.FechaEvento.Value.Month == hoy.Month)
            .Sum(c => c.Monto ?? 0);
    }

    public async Task<IActionResult> OnPostMarkNotificationSeenAsync(int cotizacionId)
    {
        if (!_context.NotificacionesLeidas.Any(n => n.CotizacionId == cotizacionId))
        {
            _context.NotificacionesLeidas.Add(new NotificacionLeida
            {
                CotizacionId = cotizacionId,
                FechaVisto = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }
        return new JsonResult(new { success = true });
    }
}
