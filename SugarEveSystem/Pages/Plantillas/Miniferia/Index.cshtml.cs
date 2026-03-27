using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Miniferia
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Miniferia";
        public override string Titulo => "Miniferia Kiosco";
        public override string Descripcion => "Puestos de juegos tipo feria con premios y animacion.";
        public override string Icono => "fas fa-gamepad";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
